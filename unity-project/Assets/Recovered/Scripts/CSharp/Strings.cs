using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using UnityEngine;

public class Strings : MonoBehaviour
{
	private static List<string> _strs;

	public static void LoadFromFile(string filename)
	{
		FileStream fileStream = File.Open(filename, FileMode.Open);
		_strs = BuildStringTable(fileStream);
		fileStream.Close();
	}

	public static void LoadFromStream(byte[] xmlData)
	{
		MemoryStream memoryStream = new MemoryStream(xmlData);
		_strs = BuildStringTable(memoryStream);
		memoryStream.Close();
	}

	private static List<string> BuildStringTable(Stream stream)
	{
		XmlTextReader xmlTextReader = new XmlTextReader(stream);
		List<string> list = new List<string>();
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
				if ((object)text == "strings" || (object)text != "string")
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
				list.Add(hashtable["value"].ToString().Replace("\\n", "\n"));
				break;
			}
			}
		}
		xmlTextReader.Close();
		return list;
	}

	public static string Get(StringConsts stringId)
	{
		if (_strs == null)
		{
			Debug.Log("Warning. Strings not loaded yet. (trying to get one)");
			return "";
		}
		try
		{
			return _strs[(int)stringId];
		}
		catch
		{
			return string.Empty;
		}
	}

	public static bool IsLoaded()
	{
		return _strs != null;
	}
}
