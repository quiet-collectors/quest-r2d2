using System;
using System.Collections.Generic;
using System.IO;
using QuestR2D2.Persistence;
using UnityEngine;

// The original menus poll BackEnd and register completion delegates. Dispatch
// on a subsequent Update so that a caller can finish opening its waiting popup.
public class LegoBackEnd
{
    public const string GAME_NAME = "StarwarsQuest";
    public const int GAME_ID = 39;
    public static string URI = "";
    public static string username = "Local";
    static readonly Queue<System.Action> pending = new Queue<System.Action>();
    static readonly GridLevelPoints[] cells = new GridLevelPoints[15];
    static readonly PlayerHighScore[] scores = new PlayerHighScore[50];

    public static void SetURI(string unused) { }
    public static void Update() { if (pending.Count > 0) pending.Dequeue()(); }
    public static void Cancel() { pending.Clear(); }
    internal static string CampaignDirectory
    {
        get
        {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            return Path.Combine(Path.GetDirectoryName(Application.dataPath), "Saves");
#else
            return Application.persistentDataPath;
#endif
        }
    }
    static CampaignProfileStore Store { get { return new CampaignProfileStore(CampaignDirectory); } }

    static void Dispatch(LegoBackEndCallbackStr callback, Func<string> operation)
    {
        pending.Enqueue(delegate {
            string message;
            CommResult result;
            try { message = operation(); result = CommResult.DONE_OK; }
            catch (Exception ex) when (ex is IOException || ex is InvalidDataException || ex is UnauthorizedAccessException || ex is NotSupportedException)
            {
                message = ex.Message;
                Debug.LogError(message);
                result = CommResult.DONE_ERROR;
            }
            if (callback != null) callback(result, message);
        });
    }

    public static void GetTokenAndGetState(LegoBackEndCallbackStr callback)
    {
        Dispatch(callback, delegate {
            bool backup;
            string profile = Store.Load(out backup);
            if (backup) Debug.LogWarning("Loaded the backup campaign from " + Store.BackupPath);
            return profile ?? PlayerSession.GetXMLState();
        });
    }

    public static void GetTokenAndSaveState(string xml, LegoBackEndCallbackStr callback)
    {
        Dispatch(callback, delegate { Store.Save(xml); return ""; });
    }

    public static void GetURLs(LegoBackEndCallbackStr callback) { Dispatch(callback, () => ""); }

    static void RebuildGrid()
    {
        double lightTotal = 0, darkTotal = 0;
        for (int level = 0; level < cells.Length; level++)
        {
            var cell = cells[level] ?? (cells[level] = new GridLevelPoints());
            cell.lightSide = 0;
            cell.darkSide = 0;
            for (int character = 0; character < PlayerSession.characterPrg.Length; character++)
            {
                var progress = PlayerSession.characterPrg[character].levelProgress[level];
                if (!progress.won) continue;
                if (character < 2) cell.lightSide += progress.levelScore;
                else cell.darkSide += progress.levelScore;
            }
            double all = cell.lightSide + cell.darkSide;
            cell.lightSidePerc = all == 0 ? 0 : Convert.ToInt32(cell.lightSide * 100.0 / all);
            cell.darkSidePerc = all == 0 ? 0 : 100 - cell.lightSidePerc;
            lightTotal += cell.lightSide;
            darkTotal += cell.darkSide;
        }
        Grid.SetTotalLightSide(lightTotal);
        Grid.SetTotalDarkSide(darkTotal);
    }

    public static void GetGridStatus(LegoBackEndCallbackStr callback)
    {
        Dispatch(callback, delegate { RebuildGrid(); return ""; });
    }

    public static GridLevelPoints[] GetGridLevelPoints() { return cells; }

    public static void GetTokenAndSetGrid(int level, Team team, int score, LegoBackEndCallbackStr callback)
    {
        // The win screen has already saved the campaign. Derive the map from
        // that state so a repeated callback cannot count a win a second time.
        GetGridStatus(callback);
    }

    public static void GetTokenAndSaveScore(int character, int level, int score, LegoBackEndCallbackStr callback)
    {
        // The per-level best is already in the preceding profile transaction.
        Dispatch(callback, () => "");
    }

    public static void GetHighScoreWithCharacterAndLevel(int charFilter, int levelFilter, LegoBackEndCallbackStr callback)
    {
        Dispatch(callback, delegate {
            int total = 0;
            for (int c = 0; c < PlayerSession.characterPrg.Length; c++)
            {
                if (charFilter >= 0 && c != charFilter) continue;
                var levels = PlayerSession.characterPrg[c].levelProgress;
                for (int l = 0; l < levels.Length; l++)
                    if (levelFilter < 0 || l == levelFilter) total += levels[l].levelScore;
            }
            // GuiLeaderboardManager reads fifty non-null slots, ten per page.
            for (int i = 0; i < scores.Length; i++)
                scores[i] = new PlayerHighScore(i + 1, i == 0 ? username : "", i == 0 ? total : 0);
            return "";
        });
    }
    public static void GetHighScoreWithCharacter(int id, LegoBackEndCallbackStr cb) { GetHighScoreWithCharacterAndLevel(id, -1, cb); }
    public static void GetHighScoreWithLevel(int id, LegoBackEndCallbackStr cb) { GetHighScoreWithCharacterAndLevel(-1, id, cb); }
    public static void GetHighScore(LegoBackEndCallbackStr cb) { GetHighScoreWithCharacterAndLevel(-1, -1, cb); }
    public static PlayerHighScore[] GetHighscore() { return scores; }
}
