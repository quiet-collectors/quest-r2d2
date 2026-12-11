using System;
using System.Collections;
using System.IO;
using System.Xml;

public class ConfigParams
{
	public static int release = 3;

	public static string starWarsTextPath = "";

	public static string trivia = "";

	public static bool canGoFullScreen = true;

	public static bool godMode;

	public static string LegoWebSite = "http://account.3rd.corp.lego.com/Signin.aspx";

	public static string returnURL;

	public static float masterVolume = 1f;

	public static float backgroundVolume = 1f;

	public static float fxVolume = 1f;

	public static float musicVolume = 1f;

	public static string ObiWanDataPage;

	public static string AnakinDataPage;

	public static string AsajjDataPage;

	public static string DookuDataPage;

	public static string GameVersion = "1.7.3c";

	public static string XmlVersion = "?";

	public static void LoadFromStream(byte[] xmlData)
	{
		MemoryStream memoryStream = new MemoryStream(xmlData);
		parse(memoryStream);
		memoryStream.Close();
	}

	private static bool parse(Stream stream)
	{
		XmlTextReader xmlTextReader = new XmlTextReader(stream);
		Hashtable hashtable = new Hashtable();
		while (xmlTextReader.Read())
		{
			string name = xmlTextReader.Name;
			switch (xmlTextReader.NodeType)
			{
			case XmlNodeType.Element:
			{
				string text = name;
				if (text == null)
				{
					break;
				}
				text = string.IsInterned(text);
				if ((object)text != "configvar")
				{
					break;
				}
				if (xmlTextReader.HasAttributes)
				{
					hashtable.Clear();
					for (int i = 0; i < xmlTextReader.AttributeCount; i++)
					{
						xmlTextReader.MoveToAttribute(i);
						hashtable.Add(xmlTextReader.Name, xmlTextReader.Value);
					}
				}
				setConfigVariable(hashtable["id"].ToString(), hashtable["value"].ToString());
				break;
			}
			}
		}
		xmlTextReader.Close();
		return true;
	}

	private static void setConfigVariable(string id, string val)
	{
		if (string.Compare(id, "STAR_WARS_TEXT", ignoreCase: true) == 0)
		{
			starWarsTextPath = val;
		}
		else if (string.Compare(id, "CAN_GO_FULLSCREEN", ignoreCase: true) == 0)
		{
			canGoFullScreen = ((string.Compare(val, "0") != 0) ? true : false);
		}
		else if (string.Compare(id, "RELEASE", ignoreCase: true) == 0)
		{
			release = Convert.ToInt32(val);
		}
		else if (string.Compare(id, "VERSION", ignoreCase: true) == 0)
		{
			XmlVersion = val;
		}
	}
}
