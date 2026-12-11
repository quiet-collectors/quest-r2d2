using System;
using System.IO;
using System.Xml;
using UnityEngine;

public class Test : MonoBehaviour
{
	private enum Status
	{
		IDLE,
		CHECK_LOG_IN,
		SAVING_DATA,
		GETTING_DATA
	}

	private Status _status;

	private string isLoggedIn = "Unknown";

	private string msg = "";

	private void Start()
	{
		string text = "1299617.095625";
		string[] array = text.Split('.');
		int num = ((array == null || array.Length < 0) ? ((int)Convert.ToSingle(text)) : Convert.ToInt32(array[0]));
		Debug.Log(num);
	}

	public void OnInternal(object sender, int param)
	{
		Debug.Log(param);
	}

	private void OnGUI()
	{
		bool flag = false;
		Rect position = new Rect(10f, 240f, 600f, 200f);
		GUI.Label(position, $"Msg: {msg}");
		switch (_status)
		{
		case Status.IDLE:
		{
			Rect position5 = new Rect(10f, 60f, 160f, 32f);
			if (GUI.Button(position5, "Check Log In"))
			{
				LegoBackEnd.GetURLs(OnGetURLsDone);
				_status = Status.CHECK_LOG_IN;
			}
			Rect position6 = new Rect(180f, 60f, 160f, 32f);
			GUI.Label(position6, $"Logged In: {isLoggedIn}");
			Rect position7 = new Rect(10f, 92f, 160f, 32f);
			if (GUI.Button(position7, "Get Grid"))
			{
				LegoBackEnd.GetGridStatus(OnGetGridStatusDone);
				_status = Status.CHECK_LOG_IN;
			}
			Rect position8 = new Rect(10f, 124f, 160f, 32f);
			if (GUI.Button(position8, "Set Player Session"))
			{
				_status = Status.SAVING_DATA;
			}
			break;
		}
		case Status.CHECK_LOG_IN:
		{
			Rect position3 = new Rect(10f, 60f, Screen.width, 32f);
			GUI.Label(position3, "Wait");
			if (flag)
			{
				isLoggedIn = "Timeout";
				_status = Status.IDLE;
			}
			break;
		}
		case Status.SAVING_DATA:
		{
			Rect position4 = new Rect(10f, 60f, Screen.width, 32f);
			GUI.Label(position4, "Wait");
			if (flag)
			{
				isLoggedIn = "Timeout";
				_status = Status.IDLE;
			}
			break;
		}
		case Status.GETTING_DATA:
		{
			Rect position2 = new Rect(10f, 60f, Screen.width, 32f);
			GUI.Label(position2, "Wait");
			if (flag)
			{
				isLoggedIn = "Timeout";
				_status = Status.IDLE;
			}
			break;
		}
		}
	}

	private void Update()
	{
	}

	private static void OnGetGridStatusDone(CommResult cr, string msg)
	{
	}

	private static void OnGetURLsDone(CommResult cr, string msg)
	{
		Debug.Log("OnGetURLsDone");
	}

	private static void OnSaveScoreDone(CommResult cr)
	{
		Debug.Log($"OnSaveScoreDone: {cr}");
	}

	private static void OnLoadScoreDone(CommResult cr)
	{
		Debug.Log($"OnLoadScoreDone: {cr}");
	}

	private static void OnSetGridDone(CommResult cr)
	{
		Debug.Log($"OnSetGridDone: {cr}");
	}

	private static void onResetGridDone(CommResult cr, string msg)
	{
		Debug.Log($"onResetGridDone: {cr}");
	}

	private void ParseGridStatus(string response)
	{
		GridLevelPoints[] array = new GridLevelPoints[15];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new GridLevelPoints();
		}
		TextReader textReader = new StringReader(response);
		XmlTextReader xmlTextReader = new XmlTextReader(textReader);
		int num = 0;
		int num2 = 0;
		while (xmlTextReader.Read())
		{
			XmlNodeType nodeType = xmlTextReader.NodeType;
			if (nodeType != XmlNodeType.Element)
			{
				continue;
			}
			string text = xmlTextReader.Name;
			if (text == null)
			{
				continue;
			}
			text = string.IsInterned(text);
			if ((object)text == "Team_Id")
			{
				num2 = ((!(xmlTextReader.ReadString() == "1")) ? 1 : 0);
			}
			else if ((object)text == "Stage_Id")
			{
				num = Convert.ToInt32(xmlTextReader.ReadString());
			}
			else if ((object)text == "Score")
			{
				if (num2 == 0)
				{
					int num3 = Convert.ToInt32(xmlTextReader.ReadString());
					array[num].lightSide = num3;
				}
				else
				{
					int num3 = Convert.ToInt32(xmlTextReader.ReadString());
					array[num].darkSide = num3;
				}
			}
		}
		xmlTextReader.Close();
		textReader.Close();
	}
}
