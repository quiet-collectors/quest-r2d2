using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using QuestR2D2.Persistence;

// The Python driver owns a fresh working directory for every scenario.
static class PortableSessions
{
    static FileStream Hold(string directory, string file = "campaign.session.lock")
    {
        Directory.CreateDirectory(directory);
        return File.Open(Path.Combine(directory, file),
            FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
    }

    static int Main(string[] args)
    {
        string saves = Path.Combine("Game", "Saves");
        using (args[0] == "legacy-lock" ? Hold("Legacy") :
               args[0] == "legacy-write" ? Hold("Legacy", "campaign.xml.lock") :
               args[0] == "busy" ? Hold(saves) : null)
        {
            FileStream handle;
            try
            {
                handle = CampaignProfileStore.OpenSession(saves, "Legacy");
            }
            catch (Exception e)
            {
                if (!(e is IOException || e is InvalidDataException ||
                      e is UnauthorizedAccessException || e is NotSupportedException)) throw;
                Console.WriteLine("blocked " + e.GetType().Name);
                return 19;
            }
            using (handle)
            {
                if (handle == null || !handle.CanWrite) throw new Exception("Missing session handle");
                var store = new CampaignProfileStore(saves);
                bool backup;
                string xml = store.Load(out backup);
                if (xml == null)
                {
                    Console.WriteLine("empty");
                    return 0;
                }
                var root = XElement.Parse(xml);
                var hero = root.Elements("charPrg").Single(c => (int)c.Attribute("id") == 1);
                var mission = hero.Elements("lvl").Single(l => (int)l.Attribute("id") == 0);
                if ((int)mission.Attribute("won") != 1) throw new Exception("Expected a win");
                Console.WriteLine((backup ? "backup " : "primary ") + mission.Attribute("scr").Value);
                if (args[0] == "advance")
                {
                    mission.SetAttributeValue("scr", 7800);
                    store.Save(root.ToString(SaveOptions.DisableFormatting));
                }
                return 0;
            }
        }
    }
}
