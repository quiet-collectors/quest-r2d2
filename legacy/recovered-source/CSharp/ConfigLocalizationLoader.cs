using System;
using UnityEngine;

public class ConfigLocalizationLoader
{
	private static WWW _strWWW;

	private static string _strError;

	private static string _strConfigFile;

	public static void StartLoadFromWeb(string configFile)
	{
		_strConfigFile = configFile;
		if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.WindowsEditor)
		{
			_strWWW = new WWW("file://" + Application.dataPath + "/../Deploy/" + FileUtil.GetFileName(configFile));
		}
		else if (Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.WindowsPlayer)
		{
			_strWWW = new WWW("file://" + Application.dataPath + "/../../" + FileUtil.GetFileName(configFile));
		}
		else
		{
			_strWWW = new WWW(configFile);
		}
	}

	public static void RetryLoadFromWeb()
	{
		if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.WindowsEditor)
		{
			_strWWW = new WWW("file://" + Application.dataPath + "/../Deploy/" + FileUtil.GetFileName(_strConfigFile));
		}
		else if (Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.WindowsPlayer)
		{
			_strWWW = new WWW("file://" + Application.dataPath + "/../../" + FileUtil.GetFileName(_strConfigFile));
		}
		else
		{
			_strWWW = new WWW(_strConfigFile);
		}
	}

	public static float GetLoadFromWebProgress()
	{
		if (_strWWW != null)
		{
			return _strWWW.progress;
		}
		return 0f;
	}

	public static bool IsDone()
	{
		if (_strWWW != null)
		{
			return _strWWW.isDone;
		}
		return false;
	}

	public static bool ParseLoadFromWeb()
	{
		try
		{
			Strings.LoadFromStream(_strWWW.bytes);
		}
		catch (Exception ex)
		{
			_strError = "Strings Parsing (" + _strWWW.bytes.Length + "). " + ex.Message;
			return false;
		}
		try
		{
			ConfigParams.LoadFromStream(_strWWW.bytes);
		}
		catch (Exception ex2)
		{
			_strError = "Config Parsing (" + _strWWW.bytes.Length + "). " + ex2.Message;
			return false;
		}
		return true;
	}

	public static string GetErrorMsg()
	{
		return _strError;
	}

	public static string GetConfigFileName()
	{
		return _strConfigFile;
	}
}
