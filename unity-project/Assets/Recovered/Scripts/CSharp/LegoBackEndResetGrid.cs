using System;
using UnityEngine;

public class LegoBackEndResetGrid : LegoBackEndCommand
{
	public LegoBackEndResetGrid()
	{
		_cmdNiceName = "resetGrid";
	}

	public void ResetGrid(LegoBackEndCallbackStr cbFn)
	{
		_onCommandDone = (LegoBackEndCallbackStr)Delegate.Combine(_onCommandDone, cbFn);
		_status = CommResult.IN_PROGRESS;
		ResetGridStart();
	}

	private void ResetGridStart()
	{
		string text = $"<root method=\"resetgrid\"></root>";
		string input = LegoEncryptionSystem.Encrypt(text);
		_sendStartTime = Time.realtimeSinceStartup;
		Debug.Log($"<resetgrid send> {text}");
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
		if (text.IndexOf("method=\"resetgrid\"") != -1)
		{
			return true;
		}
		msg = text;
		return false;
	}
}
