using System.Collections.Generic;
using UnityEngine;

public class CheatMaster : MonoBehaviour
{
	public const string REDSABER = "REDSABER";

	public const string DUALSABER = "DUALSABER";

	public const string GREENSABER = "GREENSABER";

	public const string DARKFORCE = "DARKFORCE";

	public const string BIGHEADS = "BIGHEADS";

	public const string MEGAFORCE = "MEGAFORCE";

	public const string BERSERKER = "BERSERKER";

	public const string TRIPLEJUMP = "TRIPLEJUMP";

	public const string WINGS = "WINGS";

	public const string REHEAL = "REHEAL";

	public const string HELMET1 = "CLONEHELMET";

	public const string HELMET2 = "REDCLONEHELMET";

	public const string NEXT = "NEXTNOW";

	public const string WIN = "WINNOW";

	public const string LOSE = "LOSENOW";

	public const string GOD = "MASTERNOW";

	private const int MAX_BERSERKER_COUNT = 10;

	public static CheatMaster instance;

	private List<string> brightCheats;

	private List<string> darkCheats;

	private static List<string> enabledCheats = new List<string>();

	private Team team;

	private int berserkerCounter;

	public static event CheatHandler CheatUnlocked;

	public void Start()
	{
		instance = this;
		brightCheats = new List<string>();
		darkCheats = new List<string>();
		brightCheats.Add("REDSABER");
		brightCheats.Add("DUALSABER");
		brightCheats.Add("MEGAFORCE");
		brightCheats.Add("BIGHEADS");
		brightCheats.Add("TRIPLEJUMP");
		brightCheats.Add("WINGS");
		brightCheats.Add("REHEAL");
		brightCheats.Add("CLONEHELMET");
		brightCheats.Add("REDCLONEHELMET");
		darkCheats.Add("GREENSABER");
		darkCheats.Add("DARKFORCE");
		darkCheats.Add("BERSERKER");
		darkCheats.Add("BIGHEADS");
		darkCheats.Add("TRIPLEJUMP");
		darkCheats.Add("WINGS");
		darkCheats.Add("REHEAL");
		darkCheats.Add("CLONEHELMET");
		darkCheats.Add("REDCLONEHELMET");
		brightCheats.Add("NEXTNOW");
		brightCheats.Add("WINNOW");
		brightCheats.Add("LOSENOW");
		brightCheats.Add("MASTERNOW");
		darkCheats.Add("NEXTNOW");
		darkCheats.Add("WINNOW");
		darkCheats.Add("LOSENOW");
		darkCheats.Add("MASTERNOW");
	}

	public bool CheckCheat(string cheat)
	{
		return CheckCheat(cheat, out _);
	}

	public bool CheckCheat(string cheat, out bool healLimitReached)
	{
		healLimitReached = false;
		Debug.Log("CHEAT : " + cheat);
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		if (gameObject != null)
		{
			PlayerStateMaster playerStateMaster = gameObject.GetComponent(typeof(PlayerStateMaster)) as PlayerStateMaster;
			if (playerStateMaster != null)
			{
				if (cheat == REHEAL && !playerStateMaster.CanReHeal)
				{
					healLimitReached = true;
					return false;
				}
				if (playerStateMaster.team == Team.REPUBLIC)
				{
					if (brightCheats.Contains(cheat))
					{
						playerStateMaster.UnlockCheat(cheat);
						SceneMasterFG.UnlockCheat(cheat);
						if (enabledCheats.Contains(cheat))
						{
							enabledCheats.Remove(cheat);
						}
						else
						{
							enabledCheats.Add(cheat);
						}
						return true;
					}
				}
				else if (darkCheats.Contains(cheat))
				{
					playerStateMaster.UnlockCheat(cheat);
					SceneMasterFG.UnlockCheat(cheat);
					if (enabledCheats.Contains(cheat))
					{
						enabledCheats.Remove(cheat);
					}
					else
					{
						enabledCheats.Add(cheat);
					}
					return true;
				}
			}
		}
		return false;
	}

	public bool HasCheatEnabled(string cheat)
	{
		return enabledCheats.Contains(cheat);
	}

	public bool CanUseBerserkerCheat()
	{
		return berserkerCounter < 10;
	}

	public void UseBerserkerCheat()
	{
		berserkerCounter++;
	}

	public static void ClearAllCheats()
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		if (gameObject != null)
		{
			PlayerStateMaster playerStateMaster = gameObject.GetComponent(typeof(PlayerStateMaster)) as PlayerStateMaster;
			if (playerStateMaster != null)
			{
				if (playerStateMaster.team == Team.REPUBLIC)
				{
					playerStateMaster.UndoCheat("REDSABER");
					playerStateMaster.UndoCheat("DUALSABER");
					playerStateMaster.UndoCheat("REHEAL");
				}
				else
				{
					playerStateMaster.UndoCheat("GREENSABER");
					playerStateMaster.UndoCheat("DARKFORCE");
					playerStateMaster.UndoCheat("REHEAL");
				}
			}
		}
		enabledCheats.Clear();
	}
}
