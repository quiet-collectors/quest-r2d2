using System;
using UnityEngine;

public class BackEnd : MonoBehaviour
{
	private const int MAX_TIMEOUT_RETRIES = 5;

	private const int MAX_KEEPTRYING_LOGING_RETRIES = 10;

	private string _xmlData;

	private bool _useBackEnd = true;

	private string _msg = "";

	private string _lastShowsMsg = "";

	private float _startShowLabelTime;

	private bool isLoggedIn;

	private int _retries;

	private CommResult commResult;

	private bool persistInformation;

	private bool _tryLogInOnceAgain;

	private float _tryLogInOnceAgainStartTime;

	public bool IsLoggedIn => isLoggedIn;

	private event LegoBackEndCallbackStr _onGetStateDone;

	private event LegoBackEndCallbackStr _onSaveStateDone;

	private void Awake()
	{
		isLoggedIn = !_useBackEnd;
	}

	private void Start()
	{
		PlayerSession.Clear();
		persistInformation = true;
		commResult = CommResult.DONE_OK;
	}

	private void OnGUI()
	{
	}

	private void Update()
	{
		if (_useBackEnd)
		{
			LegoBackEnd.Update();
		}
		if (_tryLogInOnceAgain && Time.realtimeSinceStartup - _tryLogInOnceAgainStartTime > 5f)
		{
			_tryLogInOnceAgain = false;
			Debug.Log($"Call Load from update. retries: {_retries}");
			Load(--_retries);
		}
	}

	public void Load(LegoBackEndCallbackStr cbFn)
	{
		Load(cbFn, 5);
	}

	public void Load(LegoBackEndCallbackStr cbFn, int retries)
	{
		this._onGetStateDone = (LegoBackEndCallbackStr)Delegate.Combine(this._onGetStateDone, cbFn);
		Load(retries);
	}

	public void Load(int retries)
	{
		_retries = retries;
		if (_useBackEnd)
		{
			_msg = "Waiting for BackEnd response...";
			commResult = CommResult.IN_PROGRESS;
			LegoBackEnd.GetTokenAndGetState(OnLoadDone);
			return;
		}
		_msg = "Using PlayerPrefs as progresion storage.";
		string text = PlayerPrefs.GetString("PlayerSession", "");
		Debug.Log($"Reading: {text}");
		if (text != "")
		{
			PlayerSession.ParseXMLData(text);
		}
	}

	private void OnLoadDone(CommResult cr, string xmlData)
	{
		bool flag = true;
		commResult = cr;
		switch (cr)
		{
		case CommResult.DONE_OK:
			isLoggedIn = true;
			PlayerSession.ParseXMLData(xmlData);
			_msg = "BackEnd player progress was read ok. Get Grid Status";
			Debug.Log("Get Grid Status");
			Grid.Load(OnGridLoadedFromLoad);
			return;
		case CommResult.DONE_NOT_LOGGED:
			isLoggedIn = false;
			_msg = "BackEnd player is not logged in.";
			break;
		case CommResult.DONE_ERROR:
			if (_retries > 0)
			{
				_msg = "BackEnd load operation error. Retrying.";
				flag = false;
				_tryLogInOnceAgainStartTime = Time.realtimeSinceStartup;
				_tryLogInOnceAgain = true;
				commResult = CommResult.IN_PROGRESS;
			}
			else
			{
				_msg = "BackEnd load operation error.";
			}
			break;
		case CommResult.DONE_TIMEOUT:
			if (_retries > 0)
			{
				_msg = "BackEnd load operation timeout. Retrying.";
				flag = false;
				_tryLogInOnceAgainStartTime = Time.realtimeSinceStartup;
				_tryLogInOnceAgain = true;
				commResult = CommResult.IN_PROGRESS;
			}
			else
			{
				_msg = "BackEnd load operation timeout.";
			}
			break;
		}
		if (flag)
		{
			this._onGetStateDone(cr, xmlData);
			this._onGetStateDone = null;
		}
	}

	private void OnGridLoadedFromLoad(CommResult cr, string msg)
	{
		this._onGetStateDone(CommResult.DONE_OK, string.Empty);
		this._onGetStateDone = null;
	}

	public void Save(string xmlData, LegoBackEndCallbackStr cbFn)
	{
		Save(xmlData, cbFn, 5);
	}

	private void Save(string xmlData, LegoBackEndCallbackStr cbFn, int retries)
	{
		this._onSaveStateDone = (LegoBackEndCallbackStr)Delegate.Combine(this._onSaveStateDone, cbFn);
		_xmlData = xmlData;
		Save(retries);
	}

	private void Save(int retries)
	{
		if (_useBackEnd)
		{
			if (IsLoggedIn)
			{
				commResult = CommResult.IN_PROGRESS;
				Debug.Log("Saving data to the backend");
				LegoBackEnd.GetTokenAndSaveState(_xmlData, OnSaveDone);
				return;
			}
			Debug.Log("Not saving. Not logged in.");
			commResult = CommResult.DONE_NOT_LOGGED;
			if (this._onSaveStateDone != null)
			{
				this._onSaveStateDone(commResult, "");
				this._onSaveStateDone = null;
			}
		}
		else
		{
			Debug.Log($"Saving: {_xmlData}");
			PlayerPrefs.SetString("PlayerSession", _xmlData);
		}
	}

	public void Cancel()
	{
		_retries = 0;
		LegoBackEnd.Cancel();
	}

	public void ContinueWithoutSaving()
	{
		persistInformation = false;
	}

	public bool IsPersistingData()
	{
		return persistInformation;
	}

	public CommResult GetCommandResult()
	{
		if (_useBackEnd)
		{
			return commResult;
		}
		return CommResult.DONE_OK;
	}

	private void OnSaveDone(CommResult cr, string xmlData)
	{
		bool flag = true;
		commResult = cr;
		switch (cr)
		{
		case CommResult.DONE_OK:
			isLoggedIn = true;
			_msg = "BackEnd player progress was saved ok. Get Grid Status.";
			break;
		case CommResult.DONE_NOT_LOGGED:
			isLoggedIn = false;
			_msg = "BackEnd player is not logged in.";
			break;
		case CommResult.DONE_ERROR:
			if (_retries > 0)
			{
				_msg = "BackEnd save operation error. Retrying.";
				flag = false;
				_tryLogInOnceAgainStartTime = Time.realtimeSinceStartup;
				_tryLogInOnceAgain = true;
				commResult = CommResult.IN_PROGRESS;
			}
			else
			{
				_msg = "BackEnd save operation error.";
			}
			break;
		case CommResult.DONE_TIMEOUT:
			if (_retries > 0)
			{
				_msg = "BackEnd save operation timeout. Retrying.";
				flag = false;
				_tryLogInOnceAgainStartTime = Time.realtimeSinceStartup;
				_tryLogInOnceAgain = true;
				commResult = CommResult.IN_PROGRESS;
			}
			else
			{
				_msg = "BackEnd save operation timeout.";
			}
			break;
		}
		if (flag)
		{
			this._onSaveStateDone(cr, xmlData);
			this._onSaveStateDone = null;
		}
	}

	private void OnGridLoadedFromSave(CommResult cr, string msg)
	{
		this._onSaveStateDone(CommResult.DONE_OK, string.Empty);
		this._onSaveStateDone = null;
	}

	private void OnGridSavedFromSave(CommResult cr, string msg)
	{
		Debug.Log($"Save grid done with result: {cr}");
		this._onSaveStateDone(cr, msg);
		this._onSaveStateDone = null;
	}
}
