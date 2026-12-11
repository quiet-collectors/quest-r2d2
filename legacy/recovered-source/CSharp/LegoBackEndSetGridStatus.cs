using System;
using UnityEngine;

public class LegoBackEndSetGridStatus : LegoBackEndCommand
{
	public LegoBackEndSetGridStatus()
	{
		_cmdNiceName = "setGridStatus";
	}

	public void SetStatus(string token, string username, int levelNum, Team team, int score, LegoBackEndCallbackStr cbFn)
	{
		_onCommandDone = (LegoBackEndCallbackStr)Delegate.Combine(_onCommandDone, cbFn);
		_status = CommResult.IN_PROGRESS;
		SetGridStatusStart(token, username, levelNum, team, score);
	}

	private void SetGridStatusStart(string token, string username, int levelNum, Team team, int score)
	{
		string text = $"<root method=\"addtoteamscores\"><token>{token}</token><username>{username}</username><stage>{levelNum}</stage><data><score teamnumber=\"{((team == Team.REPUBLIC) ? 1 : 2)}\">{score}</score></data></root>";
		string input = LegoEncryptionSystem.Encrypt(text);
		_sendStartTime = Time.realtimeSinceStartup;
		Debug.Log($"<addtoteamscores send>: {text}");
		LegoBackEndHttpUtil.PostMethod(input, 39);
	}

	protected override bool CommandEnd(out string msg)
	{
		string data = LegoBackEndHttpUtil.GetData();
		if (data == string.Empty)
		{
			msg = "";
			return false;
		}
		Debug.Log($"content: {data}");
		string input = LegoBackEndResponseParser.ParseFirstResponse(data);
		string text = LegoEncryptionSystem.Decrypt(input);
		Debug.Log(text);
		msg = text;
		msg = "";
		return true;
	}
}
