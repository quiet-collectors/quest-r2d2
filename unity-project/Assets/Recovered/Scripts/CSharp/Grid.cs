using System;
using UnityEngine;

public class Grid
{
	private static double totalLightSide;

	private static double totalDarkSide;

	private static int leftTimeInSecs;

	private static int percLightSide;

	private static int percDarkSide;

	private static GridLevelPoints[] gridLevels;

	private static LegoBackEndCallbackStr _onGridLoaded;

	private static LegoBackEndCallbackStr _onGridSaved;

	private static int leftTimeInSecsOfLastRefresh;

	private static float timeOfLastRefresh;

	public static bool Load(LegoBackEndCallbackStr cbFn)
	{
		_onGridLoaded = (LegoBackEndCallbackStr)Delegate.Combine(_onGridLoaded, cbFn);
		leftTimeInSecs = 604800;
		totalLightSide = 0.0;
		totalDarkSide = 0.0;
		percLightSide = 50;
		percDarkSide = 50;
		timeOfLastRefresh = 0f;
		LegoBackEnd.GetGridStatus(OnGetGridStatusDone);
		return true;
	}

	private static void OnGetGridStatusDone(CommResult cr, string msg)
	{
		if (cr == CommResult.DONE_OK)
		{
			gridLevels = LegoBackEnd.GetGridLevelPoints();
			for (int i = 0; i < gridLevels.Length; i++)
			{
				double num = gridLevels[i].lightSide + gridLevels[i].darkSide;
				if (num != 0.0)
				{
					gridLevels[i].lightSidePerc = Convert.ToInt32(gridLevels[i].lightSide * 100.0 / num);
					gridLevels[i].darkSidePerc = 100 - gridLevels[i].lightSidePerc;
				}
				else
				{
					gridLevels[i].lightSidePerc = 0;
					gridLevels[i].darkSidePerc = 0;
				}
			}
			calculatePercentages();
		}
		else
		{
			gridLevels = LegoBackEnd.GetGridLevelPoints();
			for (int j = 0; j < gridLevels.Length; j++)
			{
				gridLevels[j].lightSide = 0.0;
				gridLevels[j].darkSide = 0.0;
				gridLevels[j].lightSidePerc = 0;
				gridLevels[j].darkSidePerc = 0;
			}
		}
		if (_onGridLoaded != null)
		{
			_onGridLoaded(cr, msg);
			_onGridLoaded = null;
		}
	}

	public static bool Save(int lvlNum, Team team, int score, LegoBackEndCallbackStr cbFn)
	{
		_onGridSaved = (LegoBackEndCallbackStr)Delegate.Combine(_onGridSaved, cbFn);
		LegoBackEnd.GetTokenAndSetGrid(lvlNum, team, score, OnSaveGridStatusDone);
		return true;
	}

	private static void OnSaveGridStatusDone(CommResult cr, string msg)
	{
		if (_onGridSaved != null)
		{
			_onGridSaved(cr, msg);
			_onGridSaved = null;
		}
	}

	public static double GetTotalLightSideScore()
	{
		return totalLightSide;
	}

	public static double GetTotalDarkSideScore()
	{
		return totalDarkSide;
	}

	public static int GetTotalLightSidePerc()
	{
		return percLightSide;
	}

	public static int GetTotalDarkSidePerc()
	{
		return percDarkSide;
	}

	public static void UpdateTimer()
	{
		if (timeOfLastRefresh != 0f)
		{
			leftTimeInSecs = leftTimeInSecsOfLastRefresh - (int)(Time.realtimeSinceStartup - timeOfLastRefresh);
		}
	}

	public static int GetLightSideScoreForLevel(int idx)
	{
		if (gridLevels != null)
		{
			return gridLevels[idx].lightSidePerc;
		}
		return 0;
	}

	public static LevelConqueror GetConquerorForLevel(int idx)
	{
		if (gridLevels == null)
		{
			return LevelConqueror.TIE;
		}
		if (gridLevels[idx].lightSide > gridLevels[idx].darkSide)
		{
			return LevelConqueror.LIGHT;
		}
		if (gridLevels[idx].lightSide < gridLevels[idx].darkSide)
		{
			return LevelConqueror.DARK;
		}
		return LevelConqueror.TIE;
	}

	public static int GetDarkSideScoreForLevel(int idx)
	{
		if (gridLevels != null)
		{
			return gridLevels[idx].darkSidePerc;
		}
		return 0;
	}

	public static string GetLeftTimeInDays()
	{
		int num = (int)Mathf.Floor(leftTimeInSecs / 86400);
		return $"{num} {Strings.Get(StringConsts.DAYS)}";
	}

	public static string GetLeftTimeHours()
	{
		int num = (int)Mathf.Floor(leftTimeInSecs % 86400);
		return Convert.ToString(Mathf.Floor(num / 3600));
	}

	public static string GetLeftTimeMins()
	{
		int num = (int)Mathf.Floor(leftTimeInSecs % 86400);
		int num2 = (int)Mathf.Floor(num % 3600);
		return Convert.ToString(Mathf.Floor(num2 / 60));
	}

	public static void LightSideWon(int idx)
	{
		if (gridLevels != null)
		{
			gridLevels[idx].lightSide += 1.0;
		}
	}

	public static void DarkSideWon(int idx)
	{
		if (gridLevels != null)
		{
			gridLevels[idx].darkSide += 1.0;
		}
	}

	public static void SetLeftTimeInSecs(int timeLeft)
	{
		timeOfLastRefresh = Time.realtimeSinceStartup;
		leftTimeInSecsOfLastRefresh = timeLeft;
		leftTimeInSecs = timeLeft;
	}

	public static void SetTotalLightSide(double points)
	{
		totalLightSide = points;
	}

	public static void SetTotalDarkSide(double points)
	{
		totalDarkSide = points;
	}

	private static void calculatePercentages()
	{
		if (gridLevels == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < gridLevels.Length; i++)
		{
			if (gridLevels[i].lightSide > gridLevels[i].darkSide)
			{
				num++;
			}
			else if (gridLevels[i].lightSide < gridLevels[i].darkSide)
			{
				num2++;
			}
			else
			{
				num3++;
			}
		}
		if (num3 == gridLevels.Length)
		{
			percLightSide = 50;
			percDarkSide = 50;
			return;
		}
		if (num2 != 0)
		{
			percLightSide = num * 100 / (gridLevels.Length - num3);
		}
		else
		{
			percLightSide = 100;
		}
		percDarkSide = 100 - percLightSide;
	}
}
