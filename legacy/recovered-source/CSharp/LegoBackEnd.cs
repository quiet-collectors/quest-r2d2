using System;
using UnityEngine;

public class LegoBackEnd
{
	private enum ConnStatus
	{
		NONE,
		GET_TOKEN,
		GET_STATE,
		SAVE_STATE,
		GET_GRID_STATUS,
		SET_GRID_STATUS,
		GET_URLS,
		LOAD_SCORE,
		SAVE_SCORE,
		RESET_GRID
	}

	public const string GAME_NAME = "StarwarsQuest";

	public const int GAME_ID = 39;

	public static string URI = "http://services.3rd.corp.lego.com/hiscore/StarwarsQuest.asmx/Info";

	public static string username = "";

	private static ConnStatus status = ConnStatus.NONE;

	private static bool cancel = false;

	private static LegoBackEndGetToken _cmdGetToken = new LegoBackEndGetToken();

	private static LegoBackEndGetState _cmdGetState = new LegoBackEndGetState();

	private static LegoBackEndSaveState _cmdSaveState = new LegoBackEndSaveState();

	private static LegoBackEndGetGridStatus _cmdGetGridStatus = new LegoBackEndGetGridStatus();

	private static LegoBackEndSetGridStatus _cmdSetGridStatus = new LegoBackEndSetGridStatus();

	private static LegoBackEndGetURLs _cmdGetURLs = new LegoBackEndGetURLs();

	private static LegoBackEndSaveHighScore _cmdSaveScore = new LegoBackEndSaveHighScore();

	private static LegoBackEndGetHighScore _cmdLoadScore = new LegoBackEndGetHighScore();

	private static LegoBackEndResetGrid _cmdResetGrid = new LegoBackEndResetGrid();

	private static LegoBackEndCommand _cmdCurCommand;

	private static string _data;

	private static Team _team;

	private static int _charNum;

	private static int _lvlNum;

	private static int _score;

	private static event LegoBackEndCallbackStr _onGetTokenAndGetStateDone;

	private static event LegoBackEndCallbackStr _onGetTokenAndSaveStateDone;

	private static event LegoBackEndCallbackStr _onGetURLsDone;

	private static event LegoBackEndCallbackStr _onResetGridDone;

	private static event LegoBackEndCallbackStr _onGetGridStatusDone;

	private static event LegoBackEndCallbackStr _onGetTokenAndSetGridStatusDone;

	private static event LegoBackEndCallbackStr _onGetTokenAndLoadScoreDone;

	private static event LegoBackEndCallbackStr _onGetTokenAndSaveScoreDone;

	public static void SetURI(string uri)
	{
		URI = uri;
	}

	public static void Update()
	{
		if (_cmdCurCommand != null)
		{
			_cmdCurCommand.Update();
		}
	}

	public static void Cancel()
	{
		cancel = true;
	}

	public static void GetTokenAndGetState(LegoBackEndCallbackStr cbFn)
	{
		cancel = false;
		LegoBackEnd._onGetTokenAndGetStateDone = cbFn;
		status = ConnStatus.GET_TOKEN;
		_cmdCurCommand = _cmdGetToken;
		_cmdGetToken.GetToken(OnGetTokenDoneToGetState);
	}

	private static void OnGetTokenDoneToGetState(CommResult cr, string msg)
	{
		switch (cr)
		{
		case CommResult.DONE_TIMEOUT:
		case CommResult.DONE_ERROR:
			status = ConnStatus.NONE;
			_cmdCurCommand = null;
			if (LegoBackEnd._onGetTokenAndGetStateDone != null)
			{
				LegoBackEnd._onGetTokenAndGetStateDone(cr, string.Empty);
				LegoBackEnd._onGetTokenAndGetStateDone = null;
			}
			break;
		case CommResult.DONE_NOT_LOGGED:
			username = "";
			status = ConnStatus.NONE;
			_cmdCurCommand = null;
			if (LegoBackEnd._onGetTokenAndGetStateDone != null)
			{
				LegoBackEnd._onGetTokenAndGetStateDone(cr, string.Empty);
				LegoBackEnd._onGetTokenAndGetStateDone = null;
			}
			break;
		case CommResult.DONE_OK:
			username = _cmdGetToken.username;
			status = ConnStatus.GET_STATE;
			_cmdCurCommand = _cmdGetState;
			_cmdGetState.GetState(_cmdGetToken.token, _cmdGetToken.username, OnGetStateDone);
			break;
		}
	}

	private static void OnGetStateDone(CommResult cr, string msg)
	{
		status = ConnStatus.NONE;
		_cmdCurCommand = null;
		if (!cancel)
		{
			LegoBackEnd._onGetTokenAndGetStateDone(cr, msg);
		}
	}

	public static void GetTokenAndSaveState(string data, LegoBackEndCallbackStr cbFn)
	{
		cancel = false;
		LegoBackEnd._onGetTokenAndSaveStateDone = cbFn;
		_data = data;
		status = ConnStatus.GET_TOKEN;
		_cmdCurCommand = _cmdGetToken;
		_cmdGetToken.GetToken(OnGetStateDoneToSaveState);
	}

	private static void OnGetStateDoneToSaveState(CommResult cr, string msg)
	{
		switch (cr)
		{
		case CommResult.DONE_TIMEOUT:
		case CommResult.DONE_ERROR:
			status = ConnStatus.NONE;
			_cmdCurCommand = null;
			if (LegoBackEnd._onGetTokenAndSaveStateDone != null)
			{
				LegoBackEnd._onGetTokenAndSaveStateDone(cr, string.Empty);
				LegoBackEnd._onGetTokenAndSaveStateDone = null;
			}
			break;
		case CommResult.DONE_NOT_LOGGED:
			username = "";
			status = ConnStatus.NONE;
			_cmdCurCommand = null;
			if (LegoBackEnd._onGetTokenAndSaveStateDone != null)
			{
				LegoBackEnd._onGetTokenAndSaveStateDone(cr, string.Empty);
				LegoBackEnd._onGetTokenAndSaveStateDone = null;
			}
			break;
		case CommResult.DONE_OK:
			username = _cmdGetToken.username;
			status = ConnStatus.SAVE_STATE;
			_cmdCurCommand = _cmdSaveState;
			_cmdSaveState.SaveState(_cmdGetToken.token, _cmdGetToken.username, _data, OnSaveStateDone);
			break;
		}
	}

	private static void OnSaveStateDone(CommResult cr, string msg)
	{
		status = ConnStatus.NONE;
		_cmdCurCommand = null;
		if (!cancel)
		{
			LegoBackEnd._onGetTokenAndSaveStateDone(cr, msg);
		}
	}

	public static void GetURLs(LegoBackEndCallbackStr cbFn)
	{
		cancel = false;
		LegoBackEnd._onGetURLsDone = cbFn;
		status = ConnStatus.GET_URLS;
		_cmdCurCommand = _cmdGetURLs;
		_cmdGetURLs.GetURLs(string.Empty, OnGetURLsDone);
	}

	private static void OnGetURLsDone(CommResult cr, string url)
	{
		status = ConnStatus.NONE;
		_cmdCurCommand = null;
		if (!cancel)
		{
			LegoBackEnd._onGetURLsDone(cr, url);
		}
	}

	public static void ResetGrid(LegoBackEndCallbackStr cbFn)
	{
		cancel = false;
		LegoBackEnd._onResetGridDone = cbFn;
		status = ConnStatus.RESET_GRID;
		_cmdCurCommand = _cmdResetGrid;
		_cmdResetGrid.ResetGrid(onResetGridDone);
	}

	private static void onResetGridDone(CommResult cr, string msg)
	{
		status = ConnStatus.NONE;
		_cmdCurCommand = null;
		LegoBackEnd._onResetGridDone(cr, msg);
	}

	public static void GetGridStatus(LegoBackEndCallbackStr cbFn)
	{
		cancel = false;
		LegoBackEnd._onGetGridStatusDone = (LegoBackEndCallbackStr)Delegate.Combine(LegoBackEnd._onGetGridStatusDone, cbFn);
		status = ConnStatus.GET_GRID_STATUS;
		_cmdCurCommand = _cmdGetGridStatus;
		_cmdGetGridStatus.GetStatus(OnGetGridStatusDone);
	}

	private static void OnGetGridStatusDone(CommResult cr, string msg)
	{
		status = ConnStatus.NONE;
		_cmdCurCommand = null;
		if (!cancel)
		{
			LegoBackEnd._onGetGridStatusDone(cr, msg);
		}
	}

	public static GridLevelPoints[] GetGridLevelPoints()
	{
		return _cmdGetGridStatus.GetGridLevelPoints();
	}

	public static void GetTokenAndSetGrid(int levelNum, Team team, int score, LegoBackEndCallbackStr cbFn)
	{
		cancel = false;
		LegoBackEnd._onGetTokenAndSetGridStatusDone = cbFn;
		status = ConnStatus.GET_TOKEN;
		_cmdCurCommand = _cmdGetToken;
		_lvlNum = levelNum;
		_team = team;
		_score = score;
		_cmdGetToken.GetToken(OnGetTokenDoneToSetGridStatus);
	}

	private static void OnGetTokenDoneToSetGridStatus(CommResult cr, string msg)
	{
		switch (cr)
		{
		case CommResult.DONE_TIMEOUT:
		case CommResult.DONE_ERROR:
			status = ConnStatus.NONE;
			_cmdCurCommand = null;
			if (LegoBackEnd._onGetTokenAndSetGridStatusDone != null)
			{
				LegoBackEnd._onGetTokenAndSetGridStatusDone(cr, string.Empty);
				LegoBackEnd._onGetTokenAndSetGridStatusDone = null;
			}
			break;
		case CommResult.DONE_NOT_LOGGED:
			username = "";
			status = ConnStatus.NONE;
			_cmdCurCommand = null;
			if (LegoBackEnd._onGetTokenAndSetGridStatusDone != null)
			{
				LegoBackEnd._onGetTokenAndSetGridStatusDone(cr, string.Empty);
				LegoBackEnd._onGetTokenAndSetGridStatusDone = null;
			}
			break;
		case CommResult.DONE_OK:
			username = _cmdGetToken.username;
			status = ConnStatus.SET_GRID_STATUS;
			_cmdCurCommand = _cmdSetGridStatus;
			_cmdSetGridStatus.SetStatus(_cmdGetToken.token, _cmdGetToken.username, _lvlNum, _team, _score, OnSetGridStatusDone);
			break;
		}
	}

	private static void OnSetGridStatusDone(CommResult cr, string msg)
	{
		status = ConnStatus.NONE;
		_cmdCurCommand = null;
		if (!cancel)
		{
			LegoBackEnd._onGetTokenAndSetGridStatusDone(cr, msg);
		}
	}

	public static void GetHighScoreWithCharacterAndLevel(int charNum, int lvlNum, LegoBackEndCallbackStr cbFn)
	{
		cancel = false;
		LegoBackEnd._onGetTokenAndLoadScoreDone = cbFn;
		_charNum = charNum;
		_lvlNum = lvlNum;
		status = ConnStatus.LOAD_SCORE;
		_cmdCurCommand = _cmdLoadScore;
		_cmdLoadScore.LoadScore(_charNum, _lvlNum, OnLoadScoreDone);
	}

	public static void GetHighScoreWithCharacter(int charNum, LegoBackEndCallbackStr cbFn)
	{
		GetHighScoreWithCharacterAndLevel(charNum, -1, cbFn);
	}

	public static void GetHighScoreWithLevel(int lvlNum, LegoBackEndCallbackStr cbFn)
	{
		GetHighScoreWithCharacterAndLevel(-1, lvlNum, cbFn);
	}

	public static void GetHighScore(LegoBackEndCallbackStr cbFn)
	{
		GetHighScoreWithCharacterAndLevel(-1, -1, cbFn);
	}

	private static void OnLoadScoreDone(CommResult cr, string msg)
	{
		status = ConnStatus.NONE;
		_cmdCurCommand = null;
		if (!cancel)
		{
			LegoBackEnd._onGetTokenAndLoadScoreDone(cr, msg);
		}
	}

	public static PlayerHighScore[] GetHighscore()
	{
		return _cmdLoadScore.GetHighscore();
	}

	public static void GetTokenAndSaveScore(int charNum, int lvlNum, int score, LegoBackEndCallbackStr cbFn)
	{
		cancel = false;
		LegoBackEnd._onGetTokenAndSaveScoreDone = cbFn;
		status = ConnStatus.GET_TOKEN;
		_cmdCurCommand = _cmdGetToken;
		_charNum = charNum;
		_lvlNum = lvlNum;
		_score = score;
		_cmdGetToken.GetToken(OnGetTokenDoneToSaveScore);
	}

	private static void OnGetTokenDoneToSaveScore(CommResult cr, string msg)
	{
		switch (cr)
		{
		case CommResult.DONE_TIMEOUT:
		case CommResult.DONE_ERROR:
			status = ConnStatus.NONE;
			_cmdCurCommand = null;
			if (LegoBackEnd._onGetTokenAndSaveScoreDone != null)
			{
				LegoBackEnd._onGetTokenAndSaveScoreDone(cr, string.Empty);
				LegoBackEnd._onGetTokenAndSaveScoreDone = null;
			}
			break;
		case CommResult.DONE_NOT_LOGGED:
			username = "";
			status = ConnStatus.NONE;
			_cmdCurCommand = null;
			if (LegoBackEnd._onGetTokenAndSaveScoreDone != null)
			{
				LegoBackEnd._onGetTokenAndSaveScoreDone(cr, string.Empty);
				LegoBackEnd._onGetTokenAndSaveScoreDone = null;
			}
			break;
		case CommResult.DONE_OK:
			username = _cmdGetToken.username;
			Debug.Log($"username: {username}");
			status = ConnStatus.SAVE_SCORE;
			_cmdCurCommand = _cmdSaveScore;
			_cmdSaveScore.SaveScore(_cmdGetToken.token, _cmdGetToken.username, _charNum, _lvlNum, _score, OnSaveScoreDone);
			break;
		}
	}

	private static void OnSaveScoreDone(CommResult cr, string msg)
	{
		status = ConnStatus.NONE;
		_cmdCurCommand = null;
		if (!cancel)
		{
			LegoBackEnd._onGetTokenAndSaveScoreDone(cr, string.Empty);
		}
	}
}
