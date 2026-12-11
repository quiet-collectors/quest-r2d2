using UnityEngine;

public class LegoBackEndCommand
{
	protected string _cmdNiceName;

	protected string msg;

	protected CommResult _status;

	protected bool _timeout;

	protected bool _error;

	protected float _sendStartTime;

	protected LegoBackEndCallbackStr _onCommandDone;

	public CommResult GetStatus()
	{
		return _status;
	}

	public virtual void Update()
	{
		if (_status != CommResult.IN_PROGRESS)
		{
			return;
		}
		bool flag = LegoBackEndHttpUtil.IsDone(out _timeout, out _error);
		if (_error)
		{
			Debug.Log($"[BackEnd][{_cmdNiceName}] Error: {_error}");
			_status = CommResult.DONE_ERROR;
			if (_onCommandDone != null)
			{
				_onCommandDone(_status, string.Empty);
				_onCommandDone = null;
			}
		}
		else if (_timeout)
		{
			Debug.Log($"[BackEnd][{_cmdNiceName}] Timeout: {_timeout}");
			_status = CommResult.DONE_TIMEOUT;
			if (_onCommandDone != null)
			{
				_onCommandDone(_status, string.Empty);
				_onCommandDone = null;
			}
		}
		else if (flag)
		{
			Debug.Log($"[BackEnd][{_cmdNiceName}] Ok");
			if (CommandEnd(out msg))
			{
				_status = CommResult.DONE_OK;
			}
			else if (msg == "NOT_LOGGED_IN")
			{
				_status = CommResult.DONE_NOT_LOGGED;
			}
			else
			{
				_status = CommResult.DONE_ERROR;
			}
			if (_onCommandDone != null)
			{
				_onCommandDone(_status, msg);
				_onCommandDone = null;
			}
		}
	}

	protected virtual bool CommandEnd(out string msg)
	{
		msg = string.Empty;
		return true;
	}
}
