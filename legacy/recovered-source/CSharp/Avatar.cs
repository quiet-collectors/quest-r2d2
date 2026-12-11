using System.Collections.Generic;
using UnityEngine;

public class Avatar : MonoBehaviour, IAvatar
{
	public const int CAP_WALK = 0;

	public const int CAP_RUN = 1;

	public const int CAP_JUMP_UP = 2;

	public const int CAP_JUMP_DOWN = 3;

	public const int CAP_ATTACK_1_1 = 4;

	public const int CAP_ATTACK_1_2 = 5;

	public const int CAP_ATTACK_1_3 = 6;

	public const int CAP_ATTACK_1_1B = 7;

	public const int CAP_ATTACK_1_2B = 8;

	public const int CAP_ATTACK_1_3B = 9;

	public const int CAP_ATTACK_2_1 = 10;

	public const int CAP_ATTACK_2_2 = 11;

	public const int CAP_ATTACK_2_3 = 12;

	public const int CAP_ATTACK_2_1B = 13;

	public const int CAP_ATTACK_2_2B = 14;

	public const int CAP_ATTACK_2_3B = 15;

	public const int CAP_ATTACK_3_1 = 16;

	public const int CAP_ATTACK_3_2 = 17;

	public const int CAP_ATTACK_3_3 = 18;

	public const int CAP_ATTACK_3_1B = 19;

	public const int CAP_ATTACK_3_2B = 20;

	public const int CAP_ATTACK_3_3B = 21;

	public const int CAP_DEATH = 22;

	public const int CAP_GET_UP = 23;

	public const int CAP_JUMP_ATTACK_UP = 24;

	public const int CAP_JUMP_ATTACK_DOWN = 25;

	public const int CAP_DOUBLE_JUMP = 26;

	public const int CAP_COMPLICITY_2 = 27;

	public const int CAP_DASH_START = 28;

	public const int CAP_DASH_DASHING = 29;

	public const int CAP_DASH_ATTACK = 30;

	public const int CAP_DASH_END = 31;

	public const int CAP_FORCE_CHARGE = 32;

	public const int CAP_FORCE_HOLD = 33;

	public const int CAP_FORCE_RELEASE = 34;

	public const int CAP_FORCE_IDLE = 35;

	public const int CAP_ATTACK_1_1_RUN = 36;

	public const int CAP_ATTACK_1_2_RUN = 37;

	public const int CAP_ATTACK_1_1B_RUN = 38;

	public const int CAP_ATTACK_1_2B_RUN = 39;

	public const int CAP_ATTACK_2_1_RUN = 40;

	public const int CAP_ATTACK_2_2_RUN = 41;

	public const int CAP_ATTACK_2_1B_RUN = 42;

	public const int CAP_ATTACK_2_2B_RUN = 43;

	public const int CAP_ATTACK_3_1_RUN = 44;

	public const int CAP_ATTACK_3_2_RUN = 45;

	public const int CAP_ATTACK_3_1B_RUN = 46;

	public const int CAP_ATTACK_3_2B_RUN = 47;

	public const int CAP_DEATH_FUNNY_ROLL = 48;

	public const int CAP_DEATH_FUNNY_DIZZY = 49;

	public const int ANM_IDLE = 0;

	public const int ANM_WALK = 1;

	public const int ANM_RUN = 2;

	public const int ANM_JUMP_UP = 3;

	public const int ANM_JUMP_DOWN = 4;

	public const int ANM_ATTACK_1_1 = 5;

	public const int ANM_ATTACK_1_2 = 6;

	public const int ANM_ATTACK_1_3 = 7;

	public const int ANM_ATTACK_1_1B = 8;

	public const int ANM_ATTACK_1_2B = 9;

	public const int ANM_ATTACK_1_3B = 10;

	public const int ANM_ATTACK_2_1 = 11;

	public const int ANM_ATTACK_2_2 = 12;

	public const int ANM_ATTACK_2_3 = 13;

	public const int ANM_ATTACK_2_1B = 14;

	public const int ANM_ATTACK_2_2B = 15;

	public const int ANM_ATTACK_2_3B = 16;

	public const int ANM_ATTACK_3_1 = 17;

	public const int ANM_ATTACK_3_2 = 18;

	public const int ANM_ATTACK_3_3 = 19;

	public const int ANM_ATTACK_3_1B = 20;

	public const int ANM_ATTACK_3_2B = 21;

	public const int ANM_ATTACK_3_3B = 22;

	public const int ANM_DEATH = 23;

	public const int ANM_GET_UP = 24;

	public const int ANM_JUMP_ATTACK_UP = 25;

	public const int ANM_JUMP_ATTACK_DOWN = 26;

	public const int ANM_DOUBLE_JUMP = 27;

	public const int ANM_COMPLICITY_2 = 28;

	public const int ANM_DASH_START = 29;

	public const int ANM_DASH_DASHING = 30;

	public const int ANM_DASH_ATTACK = 31;

	public const int ANM_DASH_END = 32;

	public const int ANM_FORCE_CHARGE = 33;

	public const int ANM_FORCE_HOLD = 34;

	public const int ANM_FORCE_RELEASE = 35;

	public const int ANM_FORCE_IDLE = 36;

	public const int ANM_ATTACK_1_1_RUN = 37;

	public const int ANM_ATTACK_1_2_RUN = 38;

	public const int ANM_ATTACK_1_1B_RUN = 39;

	public const int ANM_ATTACK_1_2B_RUN = 40;

	public const int ANM_ATTACK_2_1_RUN = 41;

	public const int ANM_ATTACK_2_2_RUN = 42;

	public const int ANM_ATTACK_2_1B_RUN = 43;

	public const int ANM_ATTACK_2_2B_RUN = 44;

	public const int ANM_ATTACK_3_1_RUN = 45;

	public const int ANM_ATTACK_3_2_RUN = 46;

	public const int ANM_ATTACK_3_1B_RUN = 47;

	public const int ANM_ATTACK_3_2B_RUN = 48;

	public const int ANM_DEATH_FUNNY_ROLL = 49;

	public const int ANM_DEATH_FUNNY_DIZZY = 50;

	public string[] animNames = new string[51]
	{
		"idle", "walk", "run", "jumpUp", "jumpDown", "combo01_1a", "combo01_2a", "combo01_3a", "combo01_1b", "combo01_2b",
		"combo01_3b", "combo02_1a", "combo02_2a", "combo02_3a", "combo02_1b", "combo02_2b", "combo02_3b", "combo03_1a", "combo03_2a", "combo03_3a",
		"combo03_1b", "combo03_2b", "combo03_3b", "death", "getUp", "jumpAttackUp", "jumpAttackDown", "DoubleJump", "complicity02", "dashStart",
		"dashDashing", "dashAttack", "dashEnd", "forceCharge", "forceHold", "forceRelease", "forceIdle", "combo01_1aRun", "combo01_2aRun", "combo01_1bRun",
		"combo01_2bRun", "combo02_1aRun", "combo02_2aRun", "combo02_1bRun", "combo02_2bRun", "combo03_1aRun", "combo03_2aRun", "combo03_1bRun", "combo03_2bRun", "deathFunnyRoll",
		"deathFunnyDizzy"
	};

	public List<Action> actionList;

	public Transform shootingOrigin;

	public int GetActionCount()
	{
		return actionList.Count;
	}

	public Action GetAction(int idx)
	{
		return actionList[idx];
	}

	public void Start()
	{
		actionList = new List<Action>();
		Action action = new Action();
		action.name = animNames[0];
		action.animName = animNames[0];
		action.capsOff.Add(new long[48]
		{
			26L, 25L, 24L, 22L, 23L, 7L, 8L, 9L, 4L, 5L,
			6L, 13L, 14L, 15L, 10L, 11L, 12L, 19L, 20L, 21L,
			16L, 17L, 18L, 38L, 39L, 36L, 37L, 42L, 43L, 40L,
			41L, 46L, 47L, 44L, 45L, 2L, 3L, 27L, 28L, 29L,
			30L, 31L, 32L, 33L, 34L, 35L, 49L, 48L
		});
		action.wrapMode = WrapMode.Loop;
		action.speedMin = 0f;
		action.speedMax = 0.01f;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[1];
		action.animName = animNames[1];
		action.capsOff.Add(new long[48]
		{
			26L, 25L, 24L, 22L, 23L, 7L, 8L, 9L, 4L, 5L,
			6L, 13L, 14L, 15L, 10L, 11L, 12L, 19L, 20L, 21L,
			16L, 17L, 18L, 38L, 39L, 36L, 37L, 42L, 43L, 40L,
			41L, 46L, 47L, 44L, 45L, 2L, 3L, 27L, 28L, 29L,
			30L, 31L, 32L, 33L, 34L, 35L, 49L, 48L
		});
		action.wrapMode = WrapMode.Loop;
		action.speedMin = 0.01f;
		action.speedMax = 2f;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[2];
		action.animName = animNames[2];
		action.capsOff.Add(new long[48]
		{
			26L, 25L, 24L, 22L, 23L, 7L, 8L, 9L, 4L, 5L,
			6L, 13L, 14L, 15L, 10L, 11L, 12L, 19L, 20L, 21L,
			16L, 17L, 18L, 38L, 39L, 36L, 37L, 42L, 43L, 40L,
			41L, 46L, 47L, 44L, 45L, 2L, 3L, 27L, 28L, 29L,
			30L, 31L, 32L, 33L, 34L, 35L, 49L, 48L
		});
		action.wrapMode = WrapMode.Loop;
		action.speedMin = 2f;
		action.speedMax = 100f;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[3];
		action.animName = animNames[3];
		action.capsOn.Add(new long[1] { 2L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[4];
		action.animName = animNames[4];
		action.capsOn.Add(new long[1] { 3L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[5];
		action.animName = animNames[5];
		action.capsOn.Add(new long[1] { 4L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[6];
		action.animName = animNames[6];
		action.capsOn.Add(new long[1] { 5L });
		action.wrapMode = WrapMode.ClampForever;
		action.crossFadeT = 0f;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[7];
		action.animName = animNames[7];
		action.capsOn.Add(new long[1] { 6L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[8];
		action.animName = animNames[8];
		action.capsOn.Add(new long[1] { 7L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[9];
		action.animName = animNames[9];
		action.capsOn.Add(new long[1] { 8L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[10];
		action.animName = animNames[10];
		action.capsOn.Add(new long[1] { 9L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[11];
		action.animName = animNames[11];
		action.capsOn.Add(new long[1] { 10L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[12];
		action.animName = animNames[12];
		action.capsOn.Add(new long[1] { 11L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[13];
		action.animName = animNames[13];
		action.capsOn.Add(new long[1] { 12L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[14];
		action.animName = animNames[14];
		action.capsOn.Add(new long[1] { 13L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[15];
		action.animName = animNames[15];
		action.capsOn.Add(new long[1] { 14L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[16];
		action.animName = animNames[16];
		action.capsOn.Add(new long[1] { 15L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[17];
		action.animName = animNames[17];
		action.capsOn.Add(new long[1] { 16L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[18];
		action.animName = animNames[18];
		action.capsOn.Add(new long[1] { 17L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[19];
		action.animName = animNames[19];
		action.capsOn.Add(new long[1] { 18L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[20];
		action.animName = animNames[20];
		action.capsOn.Add(new long[1] { 19L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[21];
		action.animName = animNames[21];
		action.capsOn.Add(new long[1] { 20L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[22];
		action.animName = animNames[22];
		action.capsOn.Add(new long[1] { 21L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[23];
		action.animName = animNames[23];
		action.capsOn.Add(new long[1] { 22L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[24];
		action.animName = animNames[24];
		action.capsOn.Add(new long[1] { 23L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[25];
		action.animName = animNames[25];
		action.capsOn.Add(new long[1] { 24L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[26];
		action.animName = animNames[26];
		action.capsOn.Add(new long[1] { 25L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[27];
		action.animName = animNames[27];
		action.capsOn.Add(new long[1] { 26L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[28];
		action.animName = animNames[28];
		action.capsOn.Add(new long[1] { 27L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[29];
		action.animName = animNames[29];
		action.capsOn.Add(new long[1] { 28L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[30];
		action.animName = animNames[30];
		action.capsOn.Add(new long[1] { 29L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[31];
		action.animName = animNames[31];
		action.capsOn.Add(new long[1] { 30L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[32];
		action.animName = animNames[32];
		action.capsOn.Add(new long[1] { 31L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[33];
		action.animName = animNames[33];
		action.capsOn.Add(new long[1] { 32L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[34];
		action.animName = animNames[34];
		action.capsOn.Add(new long[1] { 33L });
		action.wrapMode = WrapMode.Loop;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[35];
		action.animName = animNames[35];
		action.capsOn.Add(new long[1] { 34L });
		action.wrapMode = WrapMode.PingPong;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[36];
		action.animName = animNames[36];
		action.capsOn.Add(new long[1] { 35L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[37];
		action.animName = animNames[37];
		action.capsOn.Add(new long[1] { 36L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[39];
		action.animName = animNames[39];
		action.capsOn.Add(new long[1] { 38L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[38];
		action.animName = animNames[38];
		action.capsOn.Add(new long[1] { 37L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[40];
		action.animName = animNames[40];
		action.capsOn.Add(new long[1] { 39L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[41];
		action.animName = animNames[41];
		action.capsOn.Add(new long[1] { 40L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[43];
		action.animName = animNames[43];
		action.capsOn.Add(new long[1] { 42L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[42];
		action.animName = animNames[42];
		action.capsOn.Add(new long[1] { 41L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[44];
		action.animName = animNames[44];
		action.capsOn.Add(new long[1] { 43L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[45];
		action.animName = animNames[45];
		action.capsOn.Add(new long[1] { 44L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[47];
		action.animName = animNames[47];
		action.capsOn.Add(new long[1] { 46L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[46];
		action.animName = animNames[46];
		action.capsOn.Add(new long[1] { 45L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[48];
		action.animName = animNames[48];
		action.capsOn.Add(new long[1] { 47L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[50];
		action.animName = animNames[50];
		action.capsOn.Add(new long[1] { 49L });
		action.wrapMode = WrapMode.Loop;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[49];
		action.animName = animNames[49];
		action.capsOn.Add(new long[1] { 48L });
		action.wrapMode = WrapMode.ClampForever;
		actionList.Add(action);
	}
}
