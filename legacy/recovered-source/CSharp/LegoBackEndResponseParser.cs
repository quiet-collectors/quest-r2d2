using System.IO;
using System.Xml;

public class LegoBackEndResponseParser
{
	private enum CmdTokenStatus
	{
		None,
		Root,
		Token,
		Username
	}

	public static string ParseFirstResponse(string response)
	{
		TextReader textReader = new StringReader(response);
		XmlTextReader xmlTextReader = new XmlTextReader(textReader);
		string result = string.Empty;
		while (xmlTextReader.Read())
		{
			switch (xmlTextReader.NodeType)
			{
			case XmlNodeType.Text:
				result = xmlTextReader.Value;
				break;
			}
		}
		xmlTextReader.Close();
		textReader.Close();
		return result;
	}

	public static bool ParseGetTokenResponse(string responseCmd, out string token, out string username)
	{
		token = string.Empty;
		username = string.Empty;
		CmdTokenStatus cmdTokenStatus = CmdTokenStatus.None;
		TextReader textReader = new StringReader(responseCmd);
		XmlTextReader xmlTextReader = new XmlTextReader(textReader);
		while (xmlTextReader.Read())
		{
			switch (xmlTextReader.NodeType)
			{
			case XmlNodeType.Element:
			{
				string name = xmlTextReader.Name;
				if (name != null)
				{
					name = string.IsInterned(name);
					if ((object)name == "root")
					{
						cmdTokenStatus = CmdTokenStatus.Root;
					}
					else if ((object)name == "token")
					{
						cmdTokenStatus = CmdTokenStatus.Token;
					}
					else if ((object)name == "username")
					{
						cmdTokenStatus = CmdTokenStatus.Username;
					}
				}
				break;
			}
			case XmlNodeType.Text:
				switch (cmdTokenStatus)
				{
				case CmdTokenStatus.Token:
					token = xmlTextReader.Value;
					break;
				case CmdTokenStatus.Username:
					username = xmlTextReader.Value;
					break;
				}
				break;
			}
		}
		xmlTextReader.Close();
		textReader.Close();
		return true;
	}
}
