using System;
using System.IO;
using System.Xml;
using UnityEngine;

public class LegoBackEndGetGridStatus : LegoBackEndCommand
{
	private GridLevelPoints[] _gridLevels;

	public LegoBackEndGetGridStatus()
	{
		_cmdNiceName = "getGridStatus";
	}

	public void GetStatus(LegoBackEndCallbackStr cbFn)
	{
		_onCommandDone = (LegoBackEndCallbackStr)Delegate.Combine(_onCommandDone, cbFn);
		_status = CommResult.IN_PROGRESS;
		GetGridStatusStart();
	}

	private void GetGridStatusStart()
	{
		string input = $"<root method=\"getbalancesheet\"></root>";
		string input2 = LegoEncryptionSystem.Encrypt(input);
		_sendStartTime = Time.realtimeSinceStartup;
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
		string text = LegoEncryptionSystem.Decrypt(input);
		Debug.Log(text);
		msg = text;
		if (text.IndexOf("method=\"getbalancesheet\"") != -1)
		{
			ParseGridStatus(text);
			return true;
		}
		msg = text;
		return false;
	}

	public GridLevelPoints[] GetGridLevelPoints()
	{
		return _gridLevels;
	}

	private void ParseGridStatus(string response)
	{
		_gridLevels = new GridLevelPoints[15];
		for (int i = 0; i < _gridLevels.Length; i++)
		{
			_gridLevels[i] = new GridLevelPoints();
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
			string name = xmlTextReader.Name;
			if (name == null)
			{
				continue;
			}
			name = string.IsInterned(name);
			if ((object)name == "Team_Id")
			{
				switch (xmlTextReader.ReadString())
				{
				case "1":
					num2 = 0;
					break;
				case "2":
					num2 = 1;
					break;
				case "3":
					num2 = 2;
					break;
				case "4":
					num2 = 3;
					break;
				}
			}
			else if ((object)name == "Stage_Id")
			{
				num = Convert.ToInt32(xmlTextReader.ReadString());
			}
			else if ((object)name == "Score")
			{
				switch (num2)
				{
				case 0:
				{
					double darkSide = Convert.ToDouble(xmlTextReader.ReadString());
					if (num >= 0 && num <= 14)
					{
						_gridLevels[num].lightSide = darkSide;
					}
					break;
				}
				case 1:
				{
					double darkSide = Convert.ToDouble(xmlTextReader.ReadString());
					if (num >= 0 && num <= 14)
					{
						_gridLevels[num].darkSide = darkSide;
					}
					break;
				}
				case 2:
					Grid.SetTotalLightSide(Convert.ToDouble(xmlTextReader.ReadString()));
					break;
				case 3:
					Grid.SetTotalDarkSide(Convert.ToDouble(xmlTextReader.ReadString()));
					break;
				}
			}
			else
			{
				if ((object)name != "timeleft" || !xmlTextReader.HasAttributes)
				{
					continue;
				}
				for (int j = 0; j < xmlTextReader.AttributeCount; j++)
				{
					xmlTextReader.MoveToAttribute(j);
					if (string.Compare(xmlTextReader.Name, "totalseconds", ignoreCase: true) == 0)
					{
						string[] array = xmlTextReader.Value.Split('.');
						if (array != null && array.Length >= 0)
						{
							Grid.SetLeftTimeInSecs(Convert.ToInt32(array[0]));
						}
						else
						{
							Grid.SetLeftTimeInSecs((int)Convert.ToSingle(xmlTextReader.Value));
						}
					}
				}
			}
		}
		xmlTextReader.Close();
		textReader.Close();
	}
}
