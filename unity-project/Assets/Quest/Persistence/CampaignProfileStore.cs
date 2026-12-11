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
            damaged = null;
            try
            {
                using (var stream = File.OpenRead(path))
                {
                    if (stream.Length > MaxCharacters * 4L) throw new InvalidDataException("Campaign file is too large.");
                    using (var reader = new StreamReader(stream, Encoding.UTF8, true))
                    {
                        XElement root = Parse(reader.ReadToEnd());
                        root.SetAttributeValue("schemaVersion", null);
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
