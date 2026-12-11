using System;
using UnityEngine;

public class LegoBackEndGetURLs : LegoBackEndCommand
{
	public LegoBackEndGetURLs()
	{
		_cmdNiceName = "getURLs";
	}

	public void GetURLs(string username, LegoBackEndCallbackStr cbFn)
	{
		_onCommandDone = (LegoBackEndCallbackStr)Delegate.Combine(_onCommandDone, cbFn);
		_status = CommResult.IN_PROGRESS;
		GetURLsStart(username);
	}

	private void GetURLsStart(string token)
	{
		string text = string.Format("<root method=\"getloginurl\"></root>", token);
		string input = LegoEncryptionSystem.Encrypt(text);
		_sendStartTime = Time.realtimeSinceStartup;
		Debug.Log($"<getloginurl send> {text}");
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
		string input = LegoBackEndResponseParser.ParseFirstResponse(data);
		string text = (msg = LegoEncryptionSystem.Decrypt(input));
		if (text.IndexOf("method=\"getloginurl\"") != -1)
		{
			msg = parseGetURLs(text);
			return true;
		}
		msg = text;
		return false;
	}

	private string parseGetURLs(string response)
	{
		string text = "<loginurl>";
		string text2 = "</loginurl>";
		string[] array = response.Split(new string[2] { text, text2 }, StringSplitOptions.None);
		if (array.Length > 1)
		{
			return array[1];
		}
		return null;
	}
}
