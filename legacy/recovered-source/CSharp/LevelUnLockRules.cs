public class LevelUnLockRules
{
	private static bool[] _debugLevelUnLock = new bool[15];

	public static void Init()
	{
		for (int i = 0; i < _debugLevelUnLock.Length; i++)
		{
			_debugLevelUnLock[i] = false;
		}
	}

	public static LevelStatus GetLevelStatus(int levelNum)
	{
		if (PlayerSession.selectedCharacter == -1)
		{
			return LevelStatus.LOCKED;
		}
		if (_debugLevelUnLock[levelNum - 1])
		{
			return LevelStatus.AVAILABLE;
		}
		switch (levelNum)
		{
		case 1:
			return LevelStatus.AVAILABLE;
		case 2:
			return LevelStatus.AVAILABLE;
		case 3:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(1) && PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(2))
			{
				return LevelStatus.AVAILABLE;
			}
			return LevelStatus.LOCKED;
		case 4:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(1) && PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(2))
			{
				return LevelStatus.AVAILABLE;
			}
			return LevelStatus.LOCKED;
		case 5:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(3) && PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(4))
			{
				return LevelStatus.AVAILABLE;
			}
			return LevelStatus.LOCKED;
		case 6:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(3) && PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(4))
			{
				return LevelStatus.AVAILABLE;
			}
			return LevelStatus.LOCKED;
		case 7:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(5) && PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(6))
			{
				return LevelStatus.AVAILABLE;
			}
			return LevelStatus.LOCKED;
		case 8:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(5) && PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(6))
			{
				return LevelStatus.AVAILABLE;
			}
			return LevelStatus.LOCKED;
		case 9:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(7) && PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(8))
			{
				return LevelStatus.AVAILABLE;
			}
			return LevelStatus.LOCKED;
		case 10:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(7) && PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(8))
			{
				return LevelStatus.AVAILABLE;
			}
			return LevelStatus.LOCKED;
		case 11:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(9) && PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(10))
			{
				return LevelStatus.AVAILABLE;
			}
			return LevelStatus.LOCKED;
		case 12:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(9) && PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(10))
			{
				return LevelStatus.AVAILABLE;
			}
			return LevelStatus.LOCKED;
		case 13:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(11) && PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(12))
			{
				return LevelStatus.AVAILABLE;
			}
			return LevelStatus.LOCKED;
		case 14:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(11) && PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(12))
			{
				return LevelStatus.AVAILABLE;
			}
			return LevelStatus.LOCKED;
		case 15:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(13) && PlayerSession.characterPrg[PlayerSession.selectedCharacter].WonLevel(14))
			{
				return LevelStatus.AVAILABLE;
			}
			return LevelStatus.LOCKED;
		default:
			return LevelStatus.LOCKED;
		}
	}

	public static void LockLevel(int levelNum)
	{
		_debugLevelUnLock[levelNum - 1] = false;
	}

	public static void UnlockLevel(int levelNum)
	{
		_debugLevelUnLock[levelNum - 1] = true;
	}
}
