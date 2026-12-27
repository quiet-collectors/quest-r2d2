using System;
using System.Collections;
using UnityEngine;

public class LevelProgress
{
	public const int GOLD_MULTIPLIER = 3;

	public const int SILVER_MULTIPLIER = 2;

	public const int BRONZE_MULTIPLIER = 1;

	private Team team;

	private int levelIdx;

	public bool won;

	public int levelScore;

	public bool brickTaken;

	public int itemsCollected;

	public int enemiesKilled;

	private bool wonForFirstTime;

	public LevelProgress(Team t, int lvlIdx)
	{
		team = t;
		levelIdx = lvlIdx;
		wonForFirstTime = false;
	}

	public AchievementType GetAchievementType()
	{
		if (!won)
		{
			return AchievementType.NONE;
		}
		float accuracy = GetAccuracy();
		if (accuracy >= 0.95f)
		{
			return AchievementType.GOLD;
		}
		if (accuracy >= 0.7f)
		{
			return AchievementType.SILVER;
		}
		return AchievementType.BRONZE;
	}

	public AchievementType GetAchievementType(float acc)
	{
		if (!won)
		{
			return AchievementType.NONE;
		}
		if (acc >= 0.95f)
		{
			return AchievementType.GOLD;
		}
		if (acc >= 0.7f)
		{
			return AchievementType.SILVER;
		}
		return AchievementType.BRONZE;
	}

	public float GetItemsAccuracy()
	{
		if (team == Team.REPUBLIC)
		{
			int num = 0;
			for (int i = 0; i < Levels.RoomsRep[levelIdx].Length; i++)
			{
				num += Levels.RoomsRep[levelIdx][i].totalNumberOfItems;
			}
			return (float)itemsCollected / (float)num;
		}
		int num2 = 0;
		for (int j = 0; j < Levels.RoomsSep[levelIdx].Length; j++)
		{
			num2 += Levels.RoomsSep[levelIdx][j].totalNumberOfItems;
		}
		return (float)itemsCollected / (float)num2;
	}

	public float GetItemsAccuracy(int itemsC)
	{
		if (team == Team.REPUBLIC)
		{
			int num = 0;
			for (int i = 0; i < Levels.RoomsRep[levelIdx].Length; i++)
			{
				num += Levels.RoomsRep[levelIdx][i].totalNumberOfItems;
			}
			return (float)itemsC / (float)num;
		}
		int num2 = 0;
		for (int j = 0; j < Levels.RoomsSep[levelIdx].Length; j++)
		{
			num2 += Levels.RoomsSep[levelIdx][j].totalNumberOfItems;
		}
		return (float)itemsC / (float)num2;
	}

	public float GetEnemiesAccuracy()
	{
		if (team == Team.REPUBLIC)
		{
			int num = 0;
			for (int i = 0; i < Levels.RoomsRep[levelIdx].Length; i++)
			{
				num += Levels.RoomsRep[levelIdx][i].totalNumberOfEnemies;
			}
			return (float)enemiesKilled / (float)num;
		}
		int num2 = 0;
		for (int j = 0; j < Levels.RoomsSep[levelIdx].Length; j++)
		{
			num2 += Levels.RoomsSep[levelIdx][j].totalNumberOfEnemies;
		}
		return (float)enemiesKilled / (float)num2;
	}

	public float GetEnemiesAccuracy(int enemiesK)
	{
		if (team == Team.REPUBLIC)
		{
			int num = 0;
			for (int i = 0; i < Levels.RoomsRep[levelIdx].Length; i++)
			{
				num += Levels.RoomsRep[levelIdx][i].totalNumberOfEnemies;
			}
			return (float)enemiesK / (float)num;
		}
		int num2 = 0;
		for (int j = 0; j < Levels.RoomsSep[levelIdx].Length; j++)
		{
			num2 += Levels.RoomsSep[levelIdx][j].totalNumberOfEnemies;
		}
		return (float)enemiesK / (float)num2;
	}

	public float GetAccuracy(int itemsC, int enemiesK)
	{
		return (GetItemsAccuracy(itemsC) + GetEnemiesAccuracy(enemiesK)) / 2f;
	}

	public float GetAccuracy()
	{
		return (GetItemsAccuracy() + GetEnemiesAccuracy()) / 2f;
	}

	// Count whole percentage points exactly. Rounding up can advertise an
	// unearned medal, while flooring a float can drop a whole point at 23%.
	public int GetAccuracyPercent(int items, int enemies)
	{
		var rooms = team == Team.REPUBLIC ? Levels.RoomsRep[levelIdx] : Levels.RoomsSep[levelIdx];
		long itemTotal = 0, enemyTotal = 0;
		foreach (var room in rooms)
		{
			itemTotal += room.totalNumberOfItems;
			enemyTotal += room.totalNumberOfEnemies;
		}
		if (itemTotal == 0 || enemyTotal == 0) return 0;
		long percent = 50 * (items * enemyTotal + enemies * itemTotal) / (itemTotal * enemyTotal);
		return (int)Math.Min(100, percent);
	}

	public float GetMultiplier()
	{
		switch (GetAchievementType())
		{
		case AchievementType.GOLD:
			return 3f;
		case AchievementType.SILVER:
			return 2f;
		case AchievementType.BRONZE:
			return 1f;
		default:
			return 1f;
		}
	}

	public float GetMultiplier(AchievementType at)
	{
		switch (at)
		{
		case AchievementType.GOLD:
			return 3f;
		case AchievementType.SILVER:
			return 2f;
		case AchievementType.BRONZE:
			return 1f;
		default:
			return 1f;
		}
	}

	public float GetSideScorePoints()
	{
		switch (GetAchievementType())
		{
		case AchievementType.GOLD:
			return 3 * Levels.LevelMultiplier[levelIdx];
		case AchievementType.SILVER:
			return 2 * Levels.LevelMultiplier[levelIdx];
		case AchievementType.BRONZE:
			return Levels.LevelMultiplier[levelIdx];
		default:
			return 0f;
		}
	}

	public void CommitScore()
	{
		Debug.Log("[Lvl Progress] Commit Score");
		int levelTotalScore = ScoreManager.GetLevelTotalScore();
		Debug.Log($"Score - Saved: {levelScore} Recent: {levelTotalScore}");
		if (levelTotalScore > levelScore)
		{
			PlayerSession.SetUnlockFlag(0);
			levelScore = levelTotalScore;
			Debug.Log("[Lvl Progress] New highscore!");
		}
		else
		{
			PlayerSession.ClearUnlockFlag(0);
		}
		if (!ScoreManager.WasLevelWon())
		{
			return;
		}
		if (ScoreManager.GetBrickTaken() && !brickTaken)
		{
			brickTaken = true;
			PlayerSession.characterPrg[PlayerSession.selectedCharacter].bricksToAssign++;
			PlayerSession.SetUnlockFlag(1);
			Debug.Log("Platinum Brick Taken");
		}
		if (team == Team.REPUBLIC)
		{
			Grid.LightSideWon(levelIdx);
		}
		else
		{
			Grid.DarkSideWon(levelIdx);
		}
		if (!won)
		{
			wonForFirstTime = true;
			Debug.Log($"[Lvl Progress] The level was won for the first time! {levelIdx + 1}");
		}
		else
		{
			wonForFirstTime = false;
		}
		bool[] array = new bool[15];
		for (int i = 0; i < 15; i++)
		{
			array[i] = LevelUnLockRules.GetLevelStatus(i + 1) == LevelStatus.AVAILABLE;
		}
		string rankName = PlayerSession.characterPrg[PlayerSession.selectedCharacter].GetRankName();
		string rankPrefix = PlayerSession.characterPrg[PlayerSession.selectedCharacter].GetRankPrefix();
		bool[] array2 = new bool[4];
		for (int j = 0; j < 4; j++)
		{
			array2[j] = PlayerSession.IsCharacterAvailable(j);
		}
		// Keep the best winning pair apart from the points record. Update it
		// after the rank snapshot so a replay that earns gold can promote us.
		int items = ScoreManager.GetTotalItemsCount();
		int enemies = ScoreManager.GetTotalEnemiesKilledCount();
		if (!won || GetAccuracy(items, enemies) > GetAccuracy())
		{
			itemsCollected = items;
			enemiesKilled = enemies;
		}
		won = true;
		bool[] array3 = new bool[15];
		for (int k = 0; k < 15; k++)
		{
			array3[k] = LevelUnLockRules.GetLevelStatus(k + 1) == LevelStatus.AVAILABLE;
		}
		int num = 0;
		for (int l = 0; l < 15; l++)
		{
			if (array3[l] != array[l])
			{
				if (num == 0)
				{
					PlayerSession.SetLastLevelUnlock(l + 1);
					PlayerSession.SetUnlockFlag(3);
				}
				num++;
			}
		}
		if (num > 0)
		{
			int num2 = 0;
			int[] array4 = new int[num];
			for (int m = 0; m < 15; m++)
			{
				if (array3[m] != array[m])
				{
					array4[num2++] = m + 1;
					Debug.Log($"[Lvl Progress] New level unlock!: {m + 1}");
				}
			}
			PlayerSession.SetLastLevelsUnlock(array4);
		}
		if (rankName != PlayerSession.characterPrg[PlayerSession.selectedCharacter].GetRankName() || rankPrefix != PlayerSession.characterPrg[PlayerSession.selectedCharacter].GetRankPrefix())
		{
			PlayerSession.SetUnlockFlag(4);
			Debug.Log("[Lvl Progress] Rank updated!");
		}
		bool[] array5 = new bool[4];
		for (int n = 0; n < 4; n++)
		{
			array5[n] = PlayerSession.IsCharacterAvailable(n);
		}
		for (int num3 = 0; num3 < 4; num3++)
		{
			if (array5[num3] != array2[num3])
			{
				PlayerSession.SetLastCharacterUnlock(num3);
				PlayerSession.SetUnlockFlag(2);
				Debug.Log("[Lvl Progress] Char unlocked!");
			}
		}
	}

	public string GetXMLState()
	{
		return $"<lvl id=\"{levelIdx}\" won=\"{(won ? 1 : 0)}\" scr=\"{levelScore}\" bt=\"{(brickTaken ? 1 : 0)}\" ic=\"{itemsCollected}\" ek=\"{enemiesKilled}\"/>";
	}

	public void SetAtts(Hashtable atts)
	{
		won = Convert.ToInt32(atts["won"]) != 0;
		levelScore = Convert.ToInt32(atts["scr"]);
		brickTaken = Convert.ToInt32(atts["bt"]) != 0;
		itemsCollected = Convert.ToInt32(atts["ic"]);
		enemiesKilled = Convert.ToInt32(atts["ek"]);
	}

	public bool WonForFirstTime()
	{
		bool result = wonForFirstTime;
		wonForFirstTime = false;
		return result;
	}
}
