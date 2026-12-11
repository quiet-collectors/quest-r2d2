using System;
using System.Reflection;

internal static class CheckDispatch
{
    static void Check(bool value) { if (!value) throw new Exception("Unexpected local callback state."); }
    static void Step(BackEnd backend, string method)
    {
        typeof(BackEnd).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(backend, null);
    }
    static void Main(string[] args)
    {
        var backend = new BackEnd();
        Step(backend, "Awake");
        Step(backend, "Start");
        int calls = 0;
        LegoBackEndCallbackStr complete = (result, message) => { Check(result == CommResult.DONE_OK); calls++; };
        LegoBackEnd.GetURLs((result, message) => { Check(result == CommResult.DONE_OK); backend.Load(complete); });
        for (int i = 0; i < 3; i++) { Check(calls == 0); Step(backend, "Update"); }
        Check(calls == 1 && backend.IsLoggedIn);
        var character = PlayerSession.characterPrg[1];
        if (args[0] == "save")
        {
            character.SetLevelWon(1);
            character.levelProgress[0].levelScore = 12349;
            backend.Save(PlayerSession.GetXMLState(), (result, msg) => {
                Check(result == CommResult.DONE_OK);
                Grid.Save(0, Team.REPUBLIC, 12349, complete);
            });
            Check(calls == 1);
            Step(backend, "Update");
            Check(calls == 1);
            Step(backend, "Update");
            Check(calls == 2);
        }
        Check(character.WonLevel(1) && character.levelProgress[0].levelScore == 12349);
        LegoBackEnd.GetHighScoreWithLevel(0, complete);
        Step(backend, "Update");
        Check(LegoBackEnd.GetHighscore()[0].score == 12349 && LegoBackEnd.GetHighscore()[49] != null);
        Check(Grid.GetTotalLightSideScore() == 12349 && Grid.GetTotalDarkSideScore() == 0);
        int old = calls;
        LegoBackEnd.GetURLs(complete);
        LegoBackEnd.Cancel();
        Step(backend, "Update");
        Check(calls == old);
    }
}
