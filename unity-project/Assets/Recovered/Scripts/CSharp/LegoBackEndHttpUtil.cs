using UnityEngine;

public class LegoBackEndHttpUtil
{
	private const float WAIT_TIMEOUT = 30f;

	private static string content;

	private static bool waitingForResponse;

	private static float sendTime;

	private static WWW www;

	public static void PostMethod(string input, int gameId)
	{
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("Input", input);
		wWWForm.AddField("GameId", gameId);
		www = new WWW(LegoBackEnd.URI, wWWForm);
		sendTime = Time.realtimeSinceStartup;
	}

	public static bool IsDone(out bool timeout, out bool error)
	{
		if (www != null)
		{
			if (www.error != null)
			{
				error = true;
				timeout = false;
				return true;
			}
			if (Time.realtimeSinceStartup - sendTime < 30f)
			{
				error = false;
				timeout = false;
				return www.isDone;
			}
			error = false;
			timeout = true;
			return true;
		}
		error = true;
		timeout = false;
		return true;
	}

	public static string GetData()
	{
		if (www.error != null)
		{
			Debug.Log("LegoBackEndHttpUtil.GetData: www.error is not null.");
			return string.Empty;
		}
		if (www != null)
		{
			return www.text;
		}
		return string.Empty;
	}
}
