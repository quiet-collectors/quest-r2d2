using System;
using UnityEngine;

public class LegoBackEndSaveHighScore : LegoBackEndCommand
{
	public LegoBackEndSaveHighScore()
	{
		_cmdNiceName = "saveHighScore";
	}

	public void SaveScore(string token, string username, int charNum, int lvlNum, int score, LegoBackEndCallbackStr cbFn)
	{
		_onCommandDone = (LegoBackEndCallbackStr)Delegate.Combine(_onCommandDone, cbFn);
		_status = CommResult.IN_PROGRESS;
		SaveScoreStart(token, username, charNum, lvlNum, score);
	}

	private void SaveScoreStart(string token, string username, int charNum, int lvlNum, int score)
	{
		string text = $"<root method=\"savescoretotoplist\"><token>{token}</token><username>{username}</username><stage>{lvlNum}</stage><difficulty>{charNum}</difficulty><data><score>{score}</score></data></root>";
		string input = LegoEncryptionSystem.Encrypt(text);
		Debug.Log(text);
		_sendStartTime = Time.realtimeSinceStartup;
		Debug.Log($"<savescoretotoplist send> {text}");
		LegoBackEndHttpUtil.PostMethod(input, 39);
	}

	protected override bool CommandEnd(out string msg)
	{
		msg = string.Empty;
		string data = LegoBackEndHttpUtil.GetData();
		if (data == string.Empty)
		{
			msg = "";
			return false;
		}
		string input = LegoBackEndResponseParser.ParseFirstResponse(data);
		string text = LegoEncryptionSystem.Decrypt(input);
		Debug.Log($"SaveScore response: {text}");
		if (text.IndexOf("method=\"savescoretotoplist\"") != -1)
		{
			return true;
		}
		return false;
	}
}
