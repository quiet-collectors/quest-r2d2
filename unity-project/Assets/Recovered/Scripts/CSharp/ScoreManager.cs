using UnityEngine;

public class ScoreManager
{
	private const int SECONDS_PER_LEVEL = 1200;

	private static int smallCrystal;

	private static int largeCrystal;

	private static int basicEnemy;

	private static int blueEnemy;

	private static int redEnemy;

	private static int superEnemy;

	private static bool brickTaken;

	private static float secondsPass;

	private static bool stopTimer;

	private static float lastTimeAbs;

	private static bool levelWon;

	public static void Reset()
	{
		Debug.Log("ScoreManager Reset");
		smallCrystal = 0;
		largeCrystal = 0;
		basicEnemy = 0;
		blueEnemy = 0;
		redEnemy = 0;
		superEnemy = 0;
		brickTaken = false;
		secondsPass = 0f;
		levelWon = false;
		stopTimer = true;
	}

	public static void UpdateTimer()
	{
		if (!stopTimer)
		{
			secondsPass += Time.realtimeSinceStartup - lastTimeAbs;
			lastTimeAbs = Time.realtimeSinceStartup;
		}
	}

	public static void PauseTimer(bool val)
	{
		Debug.Log($"Pause timer: {val}");
		stopTimer = val;
		if (!stopTimer)
		{
			lastTimeAbs = Time.realtimeSinceStartup;
		}
	}

	public static string GetTimer()
	{
		return GetTimer(1200);
	}

	public static string GetTimer(int totalSecondsForLevel)
	{
		int num = totalSecondsForLevel - (int)secondsPass;
		if (num < 0)
		{
			num = 0;
		}
		int num2 = num / 60;
		int num3 = num % 60;
		return $"{num2:00}:{num3:00}";
	}

	public static float GetSecondsLeft()
	{
		return 1200f - secondsPass;
	}

	public static int GetTimeScore()
	{
		return System.Math.Max(0, (int)GetSecondsLeft());
	}

	public static int GetTotalItemsCount()
	{
		return smallCrystal + largeCrystal;
	}

	public static int GetTotalItemsHudScore()
	{
		return smallCrystal * 2 + largeCrystal * 5;
	}

	public static int GetLivesScore(int lives)
	{
		return lives * 250;
	}

	public static int GetTotalItemsFinalScore()
	{
		return GetTotalItemsHudScore() * 15;
	}

	public static void AddSmallCrystal()
	{
		smallCrystal++;
	}

	public static void AddLargeCrystal()
	{
		largeCrystal++;
	}

	public static void AddBasicEnemy()
	{
		basicEnemy++;
	}

	public static void AddBlueEnemy()
	{
		blueEnemy++;
	}

	public static void AddRedEnemy()
	{
		redEnemy++;
	}

	public static void AddSuperEnemy()
	{
		superEnemy++;
	}

	public static int GetTotalEnemiesKilledCount()
	{
		return basicEnemy + blueEnemy + redEnemy + superEnemy;
	}

	public static void DumpScore()
	{
		string timer = GetTimer();
		Debug.Log($"Score Small: {smallCrystal} Large: {largeCrystal} Basic: {basicEnemy} Blue: {blueEnemy} Red: {redEnemy} Super: {superEnemy} Timer: {timer}");
	}

	public static void SetLevelWon(bool val)
	{
		levelWon = val;
	}

	public static bool WasLevelWon()
	{
		return levelWon;
	}

	public static int GetLevelTotalScore()
	{
		if (levelWon)
		{
			Debug.Log("GetLevelTotalScore (level won)");
			return GetLivesScore(PlayerStateMaster.instance.lives) + GetTotalItemsFinalScore() + GetTimeScore();
		}
		Debug.Log("GetLevelTotalScore (level not won)");
		return GetTotalItemsFinalScore();
	}

	public static bool GetBrickTaken()
	{
		return brickTaken;
	}

	public static void SetBrickTaken()
	{
		brickTaken = true;
	}
}
