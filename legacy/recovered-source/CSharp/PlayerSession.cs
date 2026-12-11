using System;
using System.Collections;
using System.IO;
using System.Xml;
using UnityEngine;

public class PlayerSession
{
	private enum ParseStatus
	{
		NONE,
		CHAR_PRG,
		LVL_PRG
	}

	public static int selectedCharacter = 1;

	public static CharacterProgress[] characterPrg = new CharacterProgress[4];

	public static int currentPlayingLevel;

	private static bool[] unlockFlags;

	private static int lastCharUnlocked;

	private static int lastLevelUnlocked;

	private static int[] lastLevelsUnlocked;

	private static int _curCharId;

	public static void Clear()
	{
		selectedCharacter = -1;
		lastCharUnlocked = -1;
		lastLevelUnlocked = 0;
		unlockFlags = new bool[5];
		for (int i = 0; i < unlockFlags.Length; i++)
		{
			unlockFlags[i] = false;
		}
		LevelUnLockRules.Init();
		for (int j = 0; j < 4; j++)
		{
			characterPrg[j] = new CharacterProgress(j);
		}
		characterPrg[1].SetDefaultSkills(0, 1, 0, 2);
		characterPrg[0].SetDefaultSkills(2, 1, 0, 0);
		characterPrg[2].SetDefaultSkills(1, 1, 0, 1);
		characterPrg[3].SetDefaultSkills(1, 1, 1, 0);
	}

	public static bool IsLoaded()
	{
		return characterPrg[0] != null;
	}

	public static string GetXMLState()
	{
		string text = "<playerPrg>";
		for (int i = 0; i < characterPrg.Length; i++)
		{
			text += characterPrg[i].GetXMLState();
		}
		return text + "</playerPrg>";
	}

	public static void ParseXMLData(string xmlData)
	{
		_curCharId = -1;
		if (xmlData == null)
		{
			Debug.Log("No info in the player session");
			return;
		}
		TextReader textReader = new StringReader(xmlData);
		XmlTextReader xmlTextReader = new XmlTextReader(textReader);
		Hashtable hashtable = new Hashtable();
		while (xmlTextReader.Read())
		{
			string name = xmlTextReader.Name;
			switch (xmlTextReader.NodeType)
			{
			case XmlNodeType.Element:
			{
				if (xmlTextReader.HasAttributes)
				{
					hashtable.Clear();
					for (int i = 0; i < xmlTextReader.AttributeCount; i++)
					{
						xmlTextReader.MoveToAttribute(i);
						hashtable.Add(xmlTextReader.Name, xmlTextReader.Value);
					}
				}
				string text = name;
				if (text == null)
				{
					break;
				}
				text = string.IsInterned(text);
				if ((object)text == "playerPrg")
				{
					break;
				}
				if ((object)text == "charPrg")
				{
					_curCharId = Convert.ToInt32(hashtable["id"]);
					if (_curCharId >= 0 && _curCharId < characterPrg.Length)
					{
						characterPrg[_curCharId].SetAtts(hashtable);
					}
					else
					{
						Debug.Log($"Error Parsing the PlayerSession XML Data: CharId is not valid ({_curCharId})");
					}
				}
				else if ((object)text == "lvl" && _curCharId >= 0 && _curCharId < characterPrg.Length)
				{
					characterPrg[_curCharId].SetLevelAtts(hashtable);
				}
				break;
			}
			}
		}
		xmlTextReader.Close();
		textReader.Close();
	}

	public static Team GetSelectedCharacterTeam()
	{
		if (selectedCharacter == 1 || selectedCharacter == 0)
		{
			return Team.REPUBLIC;
		}
		return Team.SEPARATIST;
	}

	public static Team GetCharacterTeam(int charNum)
	{
		if (charNum == 1 || charNum == 0)
		{
			return Team.REPUBLIC;
		}
		return Team.SEPARATIST;
	}

	public static bool IsCharacterAvailable(int charNum)
	{
		switch (charNum)
		{
		case 1:
		case 2:
			return true;
		case 0:
		{
			CharacterProgress characterProgress2 = characterPrg[1];
			return characterProgress2.WonLevels(1, 7);
		}
		case 3:
		{
			CharacterProgress characterProgress = characterPrg[2];
			return characterProgress.WonLevels(1, 7);
		}
		default:
			return false;
		}
	}

	public static void SetCurrentPlayingLevel(int levelNum)
	{
		currentPlayingLevel = levelNum;
	}

	public static int GetCurrentPlayingLevel()
	{
		return currentPlayingLevel;
	}

	public static void CommitLevelScore()
	{
		characterPrg[selectedCharacter].levelProgress[currentPlayingLevel].CommitScore();
	}

	public static void SetUnlockFlag(int flag)
	{
		unlockFlags[flag] = true;
	}

	public static void ClearUnlockFlag(int flag)
	{
		unlockFlags[flag] = false;
	}

	public static int[] GetUnlockArray()
	{
		int num = 0;
		for (int i = 1; i < unlockFlags.Length; i++)
		{
			if (unlockFlags[i])
			{
				num++;
			}
		}
		if (num == 0)
		{
			return null;
		}
		int[] array = new int[num];
		int num2 = 0;
		for (int j = 1; j < unlockFlags.Length; j++)
		{
			if (unlockFlags[j])
			{
				array[num2++] = j;
				unlockFlags[j] = false;
			}
		}
		return array;
	}

	public static bool IsThereANewHighscore()
	{
		return unlockFlags[0];
	}

	public static int GetLastCharacterUnlock()
	{
		return lastCharUnlocked;
	}

	public static void SetLastCharacterUnlock(int charNum)
	{
		lastCharUnlocked = charNum;
	}

	public static int GetLastLevelUnlock()
	{
		return lastLevelUnlocked;
	}

	public static int[] GetLastLevelsUnlock()
	{
		return lastLevelsUnlocked;
	}

	public static void SetLastLevelUnlock(int lvlNum)
	{
		lastLevelUnlocked = lvlNum;
	}

	public static void SetLastLevelsUnlock(int[] lvlsNum)
	{
		lastLevelsUnlocked = new int[lvlsNum.Length];
		for (int i = 0; i < lvlsNum.Length; i++)
		{
			lastLevelsUnlocked[i] = lvlsNum[i];
		}
	}

	public static int GetTotalScore()
	{
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			for (int j = 0; j < 15; j++)
			{
				num += characterPrg[i].levelProgress[j].levelScore;
			}
		}
		return num;
	}

	public static float GetTotalProgress()
	{
		float num = 0f;
		for (int i = 0; i < 4; i++)
		{
			num += characterPrg[i].r2d2Progress;
		}
		return num / 4f;
	}

	public static int GetGoldAchievements()
	{
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			for (int j = 0; j < 15; j++)
			{
				if (characterPrg[i].levelProgress[j].GetAchievementType() == AchievementType.GOLD)
				{
					num++;
				}
			}
		}
		return num;
	}

	public static int GetSilverAchievements()
	{
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			for (int j = 0; j < 15; j++)
			{
				if (characterPrg[i].levelProgress[j].GetAchievementType() == AchievementType.SILVER)
				{
					num++;
				}
			}
		}
		return num;
	}

	public static int GetBronzeAchievements()
	{
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			for (int j = 0; j < 15; j++)
			{
				if (characterPrg[i].levelProgress[j].won && characterPrg[i].levelProgress[j].GetAchievementType() == AchievementType.BRONZE)
				{
					num++;
				}
			}
		}
		return num;
	}

	public static int GetCharacterJustWon()
	{
		if (selectedCharacter != -1 && characterPrg[selectedCharacter].JustWonAllTheGame())
		{
			return selectedCharacter;
		}
		return -1;
	}
}
