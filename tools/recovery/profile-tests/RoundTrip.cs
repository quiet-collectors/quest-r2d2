using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using QuestR2D2.Persistence;

internal static class RoundTrip
{
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    private static void Seed(CampaignProfileStore store)
    {
        bool usedBackup;
        Check(store.Load(out usedBackup) == null && !usedBackup, "Expected a new campaign");
        PlayerSession.Clear();
        CharacterProgress anakin = PlayerSession.characterPrg[1];
        anakin.bricksToAssign = 7;
        Check(anakin.LifeEnergyInc() && anakin.JumpInc() && anakin.DamageInc() &&
              anakin.ForceDamageInc() && anakin.ForceHitRadiusInc() && anakin.ForceChargeSpeedInc(),
              "Expected the original game to permit these six upgrades");
        anakin.ConfirmSkills();
        anakin.SetLevelWon(1);
        LevelProgress first = anakin.levelProgress[0];
        first.levelScore = 12349;
        first.brickTaken = true;
        first.itemsCollected = 37;
        first.enemiesKilled = 8;

        CharacterProgress asajj = PlayerSession.characterPrg[2];
        asajj.bricksToAssign = 4;
        Check(asajj.LaserRefHitInc(), "Expected the original laser upgrade to succeed");
        asajj.ConfirmSkills();
        asajj.levelProgress[14].itemsCollected = 5;
        store.Save(PlayerSession.GetXMLState());
    }

    private static void LoadAndVerify(CampaignProfileStore store, bool fallback, bool secondWin)
    {
        bool usedBackup;
        string payload = store.Load(out usedBackup);
        Check(payload != null && usedBackup == fallback, "Unexpected profile source");
        Check(!PlayerSession.IsLoaded(), "Original campaign should start empty in a new process");
        PlayerSession.Clear();
        PlayerSession.ParseXMLData(payload);

        CharacterProgress anakin = PlayerSession.characterPrg[1];
        Check(anakin.bricksToAssign == 1 && anakin.lifeEnergyUpgrades == 1 &&
              anakin.jumpUpgrades == 2 && anakin.damageUpgrades == 1 &&
              anakin.laserRefHitUpgrades == 2 && anakin.forceDamageUpgrades == 1 &&
              anakin.forceHitRadiusUpgrades == 1 && anakin.forceChargeSpeedUpgrades == 1,
              "Committed Anakin upgrade or unspent brick did not survive");
        LevelProgress first = anakin.levelProgress[0];
        Check(anakin.WonLevel(1) && anakin.WonLevel(2) == secondWin &&
              first.brickTaken && first.levelScore == 12349 && first.itemsCollected == 37 &&
              first.enemiesKilled == 8, "Mission 1 progress changed");
        Check(anakin.levelProgress[1].levelScore == (secondWin ? 5310 : 0), "Wrong generation");
        CharacterProgress asajj = PlayerSession.characterPrg[2];
        Check(asajj.bricksToAssign == 3 && asajj.laserRefHitUpgrades == 2 &&
              asajj.levelProgress[14].itemsCollected == 5 && !asajj.WonLevel(1),
              "Separatist campaign state changed");
        PlayerSession.selectedCharacter = 1;
        Check((LevelUnLockRules.GetLevelStatus(3) == LevelStatus.AVAILABLE) == secondWin,
              "Reloaded progress disagrees with original mission unlock rule");
        XElement state = XElement.Parse(PlayerSession.GetXMLState());
        Check(state.Elements("charPrg").Count() == 4 &&
              state.Elements("charPrg").All(c => c.Elements("lvl").Count() == 15),
              "Expected all 60 original level slots");
        Check(XNode.DeepEquals(state, XElement.Parse(payload)),
              "Original parser and serializer disagree after persistence");
    }

    private static void Advance(CampaignProfileStore store)
    {
        CharacterProgress anakin = PlayerSession.characterPrg[1];
        anakin.SetLevelWon(2);
        anakin.levelProgress[1].levelScore = 5310;
        store.Save(PlayerSession.GetXMLState());
    }

    private static void ExpectInvalid(System.Action action)
    {
        try { action(); }
        catch (InvalidDataException) { return; }
        throw new Exception("Expected corrupt campaign rejection");
    }

    public static int Main(string[] args)
    {
        try
        {
            string phase = args[0];
            var store = new CampaignProfileStore(args[1]);
            switch (phase)
            {
                case "seed": Seed(store); break;
                case "advance": LoadAndVerify(store, false, false); Advance(store); break;
                case "verify-primary": LoadAndVerify(store, false, true); break;
                case "recover": LoadAndVerify(store, true, false); Advance(store); break;
                case "verify-repair": LoadAndVerify(store, false, true); break;
                case "refuse-corruption":
                    bool backup;
                    ExpectInvalid(delegate { store.Load(out backup); });
                    PlayerSession.Clear();
                    ExpectInvalid(delegate { store.Save(PlayerSession.GetXMLState()); });
                    break;
                default: throw new ArgumentException("Unknown phase " + phase);
            }
            Console.WriteLine("PASS {0} pid={1}", phase, Process.GetCurrentProcess().Id);
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
