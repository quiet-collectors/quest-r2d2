using System;
using UnityEngine;

public class LegoBackEndGetToken : LegoBackEndCommand
{
	public const string NOT_LOGGED_IN = "NOT_LOGGED_IN";

	public string username;

	public string token;

	public LegoBackEndGetToken()
	{
		_cmdNiceName = "getToken";
	}

	public void GetToken(LegoBackEndCallbackStr callbackFn)
	{
		_onCommandDone = (LegoBackEndCallbackStr)Delegate.Combine(_onCommandDone, callbackFn);
		_status = CommResult.IN_PROGRESS;
		GetTokenStart();
	}

	private void GetTokenStart()
	{
		string input = string.Format("<root gamename=\"{0}\" method=\"gettoken\"/>", "StarwarsQuest");
		string input2 = LegoEncryptionSystem.Encrypt(input);
		_sendStartTime = Time.realtimeSinceStartup;
		Debug.Log($"<getToken send>");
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
		if (data != "" && data.IndexOf("method name is not valid") == -1)
		{
			string input = LegoBackEndResponseParser.ParseFirstResponse(data);
			string text = LegoEncryptionSystem.Decrypt(input);
			if (text != null)
			{
				LegoBackEndResponseParser.ParseGetTokenResponse(text, out token, out username);
			}
			else
			{
				token = "ERR";
				username = "";
				Debug.Log("Invalid data from LegoBackEndHttpUtil.GetData.");
			}
		}
		else
		{
			token = "ERR";
			username = "";
			Debug.Log("Invalid data from LegoBackEndHttpUtil.GetData.");
		}
		if (username == "")
		{
			msg = "NOT_LOGGED_IN";
			return false;
		}
		return true;
	}
}
