using System;
using UnityEngine;

public class LegoBackEndGetState : LegoBackEndCommand
{
	public LegoBackEndGetState()
	{
		_cmdNiceName = "getState";
	}

	public void GetState(string token, string username, LegoBackEndCallbackStr cbFn)
	{
		_onCommandDone = (LegoBackEndCallbackStr)Delegate.Combine(_onCommandDone, cbFn);
		_status = CommResult.IN_PROGRESS;
		GetStateStart(token, username);
	}

	private void GetStateStart(string token, string username)
	{
		string input = $"<root method=\"getstate\"><token>{token}</token><username>{username}</username></root>";
		string input2 = LegoEncryptionSystem.Encrypt(input);
		_sendStartTime = Time.realtimeSinceStartup;
		Debug.Log($"<getstate send>");
		LegoBackEndHttpUtil.PostMethod(input2, 39);
	}

	protected override bool CommandEnd(out string msg)
	{
		string data = LegoBackEndHttpUtil.GetData();
		if (data == string.Empty)
		{
			msg = "";
			return false;
		}
		string input = LegoBackEndResponseParser.ParseFirstResponse(data);
		string text = (msg = LegoEncryptionSystem.Decrypt(input));
		if (text.IndexOf("method=\"getstate\"") != -1)
		{
			msg = parseGetState(text);
			return true;
		}
		msg = text;
		return false;
	}

	private string parseGetState(string response)
	{
		string text = "<data>";
		string text2 = "</data>";
		string[] array = response.Split(new string[2] { text, text2 }, StringSplitOptions.None);
		if (array.Length > 1)
		{
			return array[1];
		}
		return null;
	}
}
