using System;
using System.IO;
using System.Xml;
using UnityEngine;

public class LegoBackEndGetHighScore : LegoBackEndCommand
{
	private const int MAX_ELEMENTS = 3000;

	private const int MAX_ELEMENTS_SUMMARIZED = 50;

	private PlayerHighScore[] _highscore;

	public LegoBackEndGetHighScore()
	{
		_cmdNiceName = "getHighScore";
	}

	public void LoadScore(int charNum, int lvlNum, LegoBackEndCallbackStr cbFn)
	{
		_onCommandDone = (LegoBackEndCallbackStr)Delegate.Combine(_onCommandDone, cbFn);
		_status = CommResult.IN_PROGRESS;
		LoadScoreStart(charNum, lvlNum);
	}

	private void LoadScoreStart(int charNum, int lvlNum)
	{
		string text = string.Empty;
		if (charNum == -1 && lvlNum == -1)
		{
			text = $"<root method=\"questformatsearchtoplist\"></root>";
		}
		else if (charNum == -1)
		{
			text = $"<root method=\"questformatsearchtoplist\"><stage>{lvlNum}</stage></root>";
		}
		else if (lvlNum == -1)
		{
			text = $"<root method=\"questformatsearchtoplist\"><difficulty>{charNum}</difficulty></root>";
		}
		string input = LegoEncryptionSystem.Encrypt(text);
		Debug.Log(text);
		_sendStartTime = Time.realtimeSinceStartup;
		Debug.Log($"<getteamscore send> {text}");
		LegoBackEndHttpUtil.PostMethod(input, 39);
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
		string input = LegoBackEndResponseParser.ParseFirstResponse(data);
		string text = LegoEncryptionSystem.Decrypt(input);
		Debug.Log($"LoadScore response: {text}");
		if (text.IndexOf("method=\"questformatsearchtoplist\"") != -1)
		{
			_highscore = new PlayerHighScore[3000];
			for (int i = 0; i < 3000; i++)
			{
				_highscore[i] = new PlayerHighScore();
				_highscore[i].position = i + 1;
				_highscore[i].username = "";
				_highscore[i].score = 0;
			}
			string text2 = "<data>";
			string text3 = "</data>";
			string[] array = text.Split(new string[2] { text2, text3 }, StringSplitOptions.None);
			if (array.Length > 1)
			{
				ParseHighscore($"{text2}{array[1]}{text3}");
			}
			else
			{
				Debug.Log("Do not parse. gettoplist returns not a valid parsing structure");
			}
			return true;
		}
		return false;
	}

	public PlayerHighScore[] GetHighscore()
	{
		return _highscore;
	}

	private void ParseHighscore(string response)
	{
		int num = 0;
		TextReader textReader = new StringReader(response);
		XmlTextReader xmlTextReader = new XmlTextReader(textReader);
		while (xmlTextReader.Read())
		{
			XmlNodeType nodeType = xmlTextReader.NodeType;
			if (nodeType != XmlNodeType.Element)
			{
				continue;
			}
			string name = xmlTextReader.Name;
			if (name == null)
			{
				continue;
			}
			name = string.IsInterned(name);
			if ((object)name != "scoredata")
			{
				continue;
			}
			_highscore[num].position = num + 1;
			if (xmlTextReader.HasAttributes)
			{
				for (int i = 0; i < xmlTextReader.AttributeCount; i++)
				{
					xmlTextReader.MoveToAttribute(i);
					if (string.Compare(xmlTextReader.Name, "user", ignoreCase: true) == 0)
					{
						_highscore[num].username = xmlTextReader.Value;
					}
					else if (string.Compare(xmlTextReader.Name, "totalscore", ignoreCase: true) == 0)
					{
						_highscore[num].score = Convert.ToInt32(xmlTextReader.Value);
					}
				}
			}
			num++;
		}
		xmlTextReader.Close();
		textReader.Close();
	}

	private void sumInfo()
	{
	}
}
