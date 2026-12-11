using System;
using UnityEngine;

public class LegoBackEndSaveState : LegoBackEndCommand
{
	public LegoBackEndSaveState()
	{
		_cmdNiceName = "saveState";
	}

	public void SaveState(string token, string username, string data, LegoBackEndCallbackStr cbFn)
	{
		_onCommandDone = (LegoBackEndCallbackStr)Delegate.Combine(_onCommandDone, cbFn);
		_status = CommResult.IN_PROGRESS;
		SaveStateStart(token, username, data);
	}

	public void SaveStateStart(string token, string username, string data)
	{
		string input = $"<root method=\"savestate\"><token>{token}</token><username>{username}</username><data>{data}</data></root>";
		string input2 = LegoEncryptionSystem.Encrypt(input);
		_sendStartTime = Time.realtimeSinceStartup;
		Debug.Log($"<savestate send>");
		LegoBackEndHttpUtil.PostMethod(input2, 39);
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
		Debug.Log($"<savestate response> time: {Time.realtimeSinceStartup - _sendStartTime}");
		string input = LegoBackEndResponseParser.ParseFirstResponse(data);
		string text = LegoEncryptionSystem.Decrypt(input);
		Debug.Log(text);
		if (text.IndexOf("method=\"savestate\"") != -1)
		{
			msg = text;
			return true;
		}
		msg = text;
		return false;
	}
}
