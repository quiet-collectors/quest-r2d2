using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace QuestR2D2.Persistence
{
    // The game owns the XML payload. Its original PlayerSession serializes all
    // four characters and all fifteen level slots for each character.
    public sealed class CampaignProfileStore
    {
        const int CharacterCount = 4;
        const int LevelCount = 15;
        const int MaxCharacters = 1024 * 1024;
        const string Schema = "1";
        static readonly string[] UpgradeFields = { "br", "lu", "ju", "du", "lrhu", "fdu", "fhru", "fcsu" };
        readonly string directory;

        public CampaignProfileStore(string directory)
        {
            this.directory = Path.GetFullPath(directory);
        }

        public string ProfilePath { get { return Path.Combine(directory, "campaign.xml"); } }
        public string BackupPath { get { return ProfilePath + ".bak"; } }

        // The caller keeps this handle until process exit. Two installations
        // have independent campaigns, even under the same Windows account.
        public static FileStream OpenSession(string directory, string legacyDirectory)
        {
            var local = new CampaignProfileStore(directory);
            Directory.CreateDirectory(local.directory);
            var handle = new FileStream(Path.Combine(local.directory, "campaign.session.lock"),
                FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            try
            {
                // An existing lock file alone does not prove we can create saves.
                string probe = Path.Combine(local.directory, Guid.NewGuid().ToString("N") + ".tmp");
                using (var test = new FileStream(probe, FileMode.CreateNew, FileAccess.Write,
                    FileShare.None, 4096, FileOptions.DeleteOnClose)) { test.WriteByte(0); }
                bool backup;
                // A corrupt portable campaign must never be silently replaced
                // with an unrelated campaign from the destination PC.
                if (local.Load(out backup) == null && !string.IsNullOrEmpty(legacyDirectory))
                    local.ImportLegacy(new CampaignProfileStore(legacyDirectory));
                foreach (string path in new[] { local.ProfilePath, local.BackupPath })
                    if (File.Exists(path) && (File.GetAttributes(path) & FileAttributes.ReadOnly) != 0)
                        throw new UnauthorizedAccessException("Read-only campaign file.");
                return handle;
            }
            catch
            {
                handle.Dispose();
                throw;
            }
        }

        static FileStream ReadLockIfPresent(string path)
        {
            try { return File.OpenRead(path); }
            catch (FileNotFoundException) { return null; }
            catch (DirectoryNotFoundException) { return null; }
        }

        void ImportLegacy(CampaignProfileStore legacy)
        {
            // Respect older players without creating or modifying any files
            // under LocalLow. Preserve the exact bytes, including XML encoding.
            using (ReadLockIfPresent(Path.Combine(legacy.directory, "campaign.session.lock")))
            using (ReadLockIfPresent(legacy.ProfilePath + ".lock"))
            {
                InvalidDataException primaryError, backupError;
                byte[] primary, backup;
                ReadProfile(legacy.ProfilePath, out primaryError, out primary);
                ReadProfile(legacy.BackupPath, out backupError, out backup);
                if (primary == null && backup == null && (primaryError != null || backupError != null))
                    throw new InvalidDataException("No readable previous campaign.", primaryError ?? backupError);

                // Commit the newest generation first. An interrupted migration
                // must never promote an older backup over a good primary.
                if (primary != null) ImportFile(ProfilePath, primary);
                if (backup != null) ImportFile(BackupPath, backup);
            }
        }

        void ImportFile(string destination, byte[] data)
        {
            string temporary = Path.Combine(directory, "import-" + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    stream.Write(data, 0, data.Length);
                    stream.Flush(true);
                }
                File.Move(temporary, destination);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }

        public string Load(out bool usedBackup)
        {
            usedBackup = false;
            InvalidDataException damaged;
            string primary = ReadProfile(ProfilePath, out damaged);
            if (primary != null) return primary;

            InvalidDataException damagedBackup;
            string backup = ReadProfile(BackupPath, out damagedBackup);
            if (backup != null)
            {
                usedBackup = true;
                return backup;
            }
            if (damaged != null || damagedBackup != null)
                throw new InvalidDataException("Campaign data could not be recovered. The files are available at " + directory, damaged ?? damagedBackup);
            return null;
        }

        public void Save(string gameXml)
        {
            XElement root = Parse(gameXml);
            root.SetAttributeValue("schemaVersion", Schema);
            Directory.CreateDirectory(directory);
            // Separate processes must not rotate each other's backup during a commit.
            using (new FileStream(ProfilePath + ".lock", FileMode.OpenOrCreate, FileAccess.Write, FileShare.None))
            {
                bool usedBackup;
                string previous = Load(out usedBackup);
                string temporary = Path.Combine(directory, "campaign-" + Guid.NewGuid().ToString("N") + ".tmp");
                try
                {
                    byte[] data = Encoding.UTF8.GetBytes(root.ToString(SaveOptions.DisableFormatting));
                    using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    {
                        stream.Write(data, 0, data.Length);
                        stream.Flush(true);
                    }
                    if (previous == null || !File.Exists(ProfilePath))
                        File.Move(temporary, ProfilePath);
                    else
                    {
                        // Keep the valid backup when replacing a corrupt primary.
                        string archived = usedBackup ? ProfilePath + ".damaged-" + Guid.NewGuid().ToString("N") : BackupPath;
                        File.Replace(temporary, ProfilePath, archived);
                    }
                }
                finally { if (File.Exists(temporary)) File.Delete(temporary); }
            }
        }

        static string ReadProfile(string path, out InvalidDataException damaged)
        {
            byte[] ignored;
            return ReadProfile(path, out damaged, out ignored);
        }

        static string ReadProfile(string path, out InvalidDataException damaged, out byte[] validated)
        {
            validated = null;
            damaged = null;
            try
            {
                using (var stream = File.OpenRead(path))
                {
                    if (stream.Length > MaxCharacters * 4L) throw new InvalidDataException("Campaign file is too large.");
                    var data = new byte[(int)stream.Length];
                    int offset = 0;
                    while (offset < data.Length)
                    {
                        int count = stream.Read(data, offset, data.Length - offset);
                        if (count == 0) throw new EndOfStreamException();
                        offset += count;
                    }
                    using (var reader = new StreamReader(new MemoryStream(data), Encoding.UTF8, true))
                    {
                        XElement root = Parse(reader.ReadToEnd());
                        root.SetAttributeValue("schemaVersion", null);
                        validated = data;
                        return root.ToString(SaveOptions.DisableFormatting);
                    }
                }
            }
            catch (FileNotFoundException) { return null; }
            catch (DirectoryNotFoundException) { return null; }
            catch (InvalidDataException ex) { damaged = ex; return null; }
        }

        static XElement Parse(string xml)
        {
            if (string.IsNullOrEmpty(xml) || xml.Length > MaxCharacters)
                throw new InvalidDataException("Campaign XML is empty or too large.");
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = MaxCharacters };
            XElement root;
            try
            {
                using (var input = new StringReader(xml))
                using (var reader = XmlReader.Create(input, settings))
                    root = XDocument.Load(reader).Root;
            }
            catch (XmlException ex) { throw new InvalidDataException("Malformed campaign XML.", ex); }
            if (root == null || root.Name != "playerPrg") throw new InvalidDataException("Expected playerPrg.");
            string version = (string)root.Attribute("schemaVersion");
            if (version != null && version != Schema)
                throw new NotSupportedException("Unsupported campaign schema " + version + ". Preserve the profile with its original game version.");

            foreach (var character in Slots(root, "charPrg", CharacterCount))
            {
                foreach (string field in UpgradeFields) Integer(character, field);
                foreach (var level in Slots(character, "lvl", LevelCount))
                {
                    foreach (string field in new[] { "scr", "ic", "ek" }) Integer(level, field);
                    foreach (string flag in new[] { "won", "bt" })
                    {
                        int value = Integer(level, flag);
                        if (value != 0 && value != 1) throw new InvalidDataException("Invalid level flag " + flag);
                    }
                }
            }
            return root;
        }

        static IEnumerable<XElement> Slots(XElement parent, string name, int count)
        {
            var ids = new HashSet<int>();
            foreach (var child in parent.Elements())
            {
                if (child.Name != name) throw new InvalidDataException("Unexpected campaign element " + child.Name);
                int id = Integer(child, "id");
                if (id < 0 || id >= count || !ids.Add(id))
                    throw new InvalidDataException("Invalid or repeated " + name + " id " + id);
                yield return child;
            }
            if (ids.Count != count) throw new InvalidDataException("Missing " + name + " slots.");
        }

        static int Integer(XElement element, string name)
        {
            int value;
            if (!int.TryParse((string)element.Attribute(name), NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                throw new InvalidDataException("Invalid integer for " + element.Name + "." + name);
            return value;
        }
    }
}
