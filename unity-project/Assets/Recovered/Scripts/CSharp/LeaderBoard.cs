using UnityEngine;

public class LeaderBoard
{
	private const int NUM_ELEMENTS_QUERY = 50;

	private static PlayerHighScore[] _curHighscore;

	private static bool _isReady;

	public static bool QueryGeneralHighScore()
	{
		_isReady = false;
		LegoBackEnd.GetHighScore(OnLoadScoreDone);
		return true;
	}

	private static void OnLoadScoreDone(CommResult cr, string msg)
	{
		if (cr == CommResult.DONE_OK)
		{
			_curHighscore = LegoBackEnd.GetHighscore();
		}
		else
		{
			_curHighscore = null;
		}
		_isReady = true;
	}

	public static bool QueryHighScoreByCharacter(int characterId)
	{
		_isReady = false;
		LegoBackEnd.GetHighScoreWithCharacter(characterId, OnLoadScoreDone);
		return true;
	}

	public static bool QueryHighScoreByLevel(int levelId)
	{
		_isReady = false;
		LegoBackEnd.GetHighScoreWithLevel(levelId - 1, OnLoadScoreDone);
		return true;
	}

	public static bool IsQueryDone()
	{
		return _isReady;
	}

	public static PlayerHighScore GetHighScore(int idx)
	{
		if (_curHighscore != null)
		{
			if (idx < 50)
			{
				return _curHighscore[idx];
			}
			return null;
		}
		Debug.Log("_curHighscore is null");
		return null;
	}
}
