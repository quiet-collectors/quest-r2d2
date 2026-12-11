public class Levels
{
	public struct LevelNameAndLayer
	{
		public string name;

		public int layer;

		public int totalNumberOfItems;

		public int totalNumberOfEnemies;

		public LevelNameAndLayer(string lvlName, int lvlLayer, int lvlItems, int lvlEnemies)
		{
			name = lvlName;
			layer = lvlLayer;
			totalNumberOfItems = lvlItems;
			totalNumberOfEnemies = lvlEnemies;
		}
	}

	public struct LevelObjective
	{
		public ObjectiveTypes type;

		public string title;

		public string brief;

		public LevelObjective(ObjectiveTypes objType, string objTitle, string objBrief)
		{
			type = objType;
			title = objTitle;
			brief = objBrief;
		}
	}

	private const int LVL1_R8_LAYIDX = 0;

	private const int LVL1_R8_REP_IC = 230;

	private const int LVL1_R8_REP_EC = 24;

	private const int LVL1_R8_SEP_IC = 230;

	private const int LVL1_R8_SEP_EC = 24;

	private const int LVL2_R4_LAYIDX = 0;

	private const int LVL2_R4_REP_IC = 122;

	private const int LVL2_R4_REP_EC = 0;

	private const int LVL2_R4_SEP_IC = 122;

	private const int LVL2_R4_SEP_EC = 0;

	private const int LVL2_R6_LAYIDX = 0;

	private const int LVL2_R6_REP_IC = 131;

	private const int LVL2_R6_REP_EC = 19;

	private const int LVL2_R6_SEP_IC = 131;

	private const int LVL2_R6_SEP_EC = 19;

	private const int LVL3_R19_LAYIDX = 0;

	private const int LVL3_R19_REP_IC = 158;

	private const int LVL3_R19_REP_EC = 0;

	private const int LVL3_R19_SEP_IC = 158;

	private const int LVL3_R19_SEP_EC = 0;

	private const int LVL3_R15_LAYIDX = 0;

	private const int LVL3_R15_REP_IC = 131;

	private const int LVL3_R15_REP_EC = 17;

	private const int LVL3_R15_SEP_IC = 131;

	private const int LVL3_R15_SEP_EC = 17;

	private const int LVL4_R1_LAYIDX = 0;

	private const int LVL4_R1_REP_IC = 144;

	private const int LVL4_R1_REP_EC = 13;

	private const int LVL4_R1_SEP_IC = 141;

	private const int LVL4_R1_SEP_EC = 15;

	private const int LVL4_R3_LAYIDX = 0;

	private const int LVL4_R3_REP_IC = 87;

	private const int LVL4_R3_REP_EC = 0;

	private const int LVL4_R3_SEP_IC = 87;

	private const int LVL4_R3_SEP_EC = 0;

	private const int LVL4_R2_LAYIDX = 0;

	private const int LVL4_R2_REP_IC = 109;

	private const int LVL4_R2_REP_EC = 18;

	private const int LVL4_R2_SEP_IC = 107;

	private const int LVL4_R2_SEP_EC = 16;

	private const int LVL5_R12_LAYIDX = 0;

	private const int LVL5_R12_REP_IC = 215;

	private const int LVL5_R12_REP_EC = 20;

	private const int LVL5_R12_SEP_IC = 217;

	private const int LVL5_R12_SEP_EC = 20;

	private const int LVL5_R21_LAYIDX = 0;

	private const int LVL5_R21_REP_IC = 91;

	private const int LVL5_R21_REP_EC = 0;

	private const int LVL5_R21_SEP_IC = 91;

	private const int LVL5_R21_SEP_EC = 0;

	private const int LVL5_R14_LAYIDX = 0;

	private const int LVL5_R14_REP_IC = 162;

	private const int LVL5_R14_REP_EC = 23;

	private const int LVL5_R14_SEP_IC = 160;

	private const int LVL5_R14_SEP_EC = 23;

	private const int LVL6_R9_LAYIDX = 0;

	private const int LVL6_R9_REP_IC = 231;

	private const int LVL6_R9_REP_EC = 29;

	private const int LVL6_R9_SEP_IC = 231;

	private const int LVL6_R9_SEP_EC = 29;

	private const int LVL6_R11_LAYIDX = 0;

	private const int LVL6_R11_REP_IC = 136;

	private const int LVL6_R11_REP_EC = 0;

	private const int LVL6_R11_SEP_IC = 136;

	private const int LVL6_R11_SEP_EC = 0;

	private const int LVL7_R23_LAYIDX = 0;

	private const int LVL7_R23_REP_IC = 126;

	private const int LVL7_R23_REP_EC = 0;

	private const int LVL7_R23_SEP_IC = 126;

	private const int LVL7_R23_SEP_EC = 0;

	private const int LVL7_R5_LAYIDX = 0;

	private const int LVL7_R5_REP_IC = 201;

	private const int LVL7_R5_REP_EC = 24;

	private const int LVL7_R5_SEP_IC = 201;

	private const int LVL7_R5_SEP_EC = 24;

	private const int LVL8_R8_LAYIDX = 1;

	private const int LVL8_R8_REP_IC = 225;

	private const int LVL8_R8_REP_EC = 32;

	private const int LVL8_R8_SEP_IC = 232;

	private const int LVL8_R8_SEP_EC = 32;

	private const int LVL8_R3_LAYIDX = 1;

	private const int LVL8_R3_REP_IC = 87;

	private const int LVL8_R3_REP_EC = 0;

	private const int LVL8_R3_SEP_IC = 87;

	private const int LVL8_R3_SEP_EC = 0;

	private const int LVL8_R6_LAYIDX = 1;

	private const int LVL8_R6_REP_IC = 133;

	private const int LVL8_R6_REP_EC = 18;

	private const int LVL8_R6_SEP_IC = 131;

	private const int LVL8_R6_SEP_EC = 22;

	private const int LVL9_R14_LAYIDX = 1;

	private const int LVL9_R14_REP_IC = 160;

	private const int LVL9_R14_REP_EC = 27;

	private const int LVL9_R14_SEP_IC = 160;

	private const int LVL9_R14_SEP_EC = 27;

	private const int LVL9_R19_LAYIDX = 1;

	private const int LVL9_R19_REP_IC = 158;

	private const int LVL9_R19_REP_EC = 0;

	private const int LVL9_R19_SEP_IC = 158;

	private const int LVL9_R19_SEP_EC = 0;

	private const int LVL9_R13_LAYIDX = 0;

	private const int LVL9_R13_REP_IC = 144;

	private const int LVL9_R13_REP_EC = 22;

	private const int LVL9_R13_SEP_IC = 144;

	private const int LVL9_R13_SEP_EC = 22;

	private const int LVL10_R17_LAYIDX = 0;

	private const int LVL10_R17_REP_IC = 141;

	private const int LVL10_R17_REP_EC = 24;

	private const int LVL10_R17_SEP_IC = 149;

	private const int LVL10_R17_SEP_EC = 25;

	private const int LVL10_R20_LAYIDX = 0;

	private const int LVL10_R20_REP_IC = 155;

	private const int LVL10_R20_REP_EC = 0;

	private const int LVL10_R20_SEP_IC = 155;

	private const int LVL10_R20_SEP_EC = 0;

	private const int LVL10_R18_LAYIDX = 2;

	private const int LVL10_R18_REP_IC = 81;

	private const int LVL10_R18_REP_EC = 0;

	private const int LVL10_R18_SEP_IC = 81;

	private const int LVL10_R18_SEP_EC = 0;

	private const int LVL10_R16_LAYIDX = 0;

	private const int LVL10_R16_REP_IC = 128;

	private const int LVL10_R16_REP_EC = 24;

	private const int LVL10_R16_SEP_IC = 121;

	private const int LVL10_R16_SEP_EC = 24;

	private const int LVL11_R13_LAYIDX = 1;

	private const int LVL11_R13_REP_IC = 144;

	private const int LVL11_R13_REP_EC = 19;

	private const int LVL11_R13_SEP_IC = 144;

	private const int LVL11_R13_SEP_EC = 22;

	private const int LVL11_R18_LAYIDX = 0;

	private const int LVL11_R18_REP_IC = 81;

	private const int LVL11_R18_REP_EC = 0;

	private const int LVL11_R18_SEP_IC = 89;

	private const int LVL11_R18_SEP_EC = 0;

	private const int LVL11_R15_LAYIDX = 1;

	private const int LVL11_R15_REP_IC = 130;

	private const int LVL11_R15_REP_EC = 24;

	private const int LVL11_R15_SEP_IC = 130;

	private const int LVL11_R15_SEP_EC = 22;

	private const int LVL12_R19_LAYIDX = 2;

	private const int LVL12_R19_REP_IC = 158;

	private const int LVL12_R19_REP_EC = 0;

	private const int LVL12_R19_SEP_IC = 158;

	private const int LVL12_R19_SEP_EC = 0;

	private const int LVL12_R17_LAYIDX = 1;

	private const int LVL12_R17_REP_IC = 141;

	private const int LVL12_R17_REP_EC = 30;

	private const int LVL12_R17_SEP_IC = 142;

	private const int LVL12_R17_SEP_EC = 30;

	private const int LVL12_R21_LAYIDX = 1;

	private const int LVL12_R21_REP_IC = 91;

	private const int LVL12_R21_REP_EC = 0;

	private const int LVL12_R21_SEP_IC = 91;

	private const int LVL12_R21_SEP_EC = 0;

	private const int LVL13_R2_LAYIDX = 1;

	private const int LVL13_R2_REP_IC = 103;

	private const int LVL13_R2_REP_EC = 23;

	private const int LVL13_R2_SEP_IC = 109;

	private const int LVL13_R2_SEP_EC = 25;

	private const int LVL13_R4_LAYIDX = 1;

	private const int LVL13_R4_REP_IC = 122;

	private const int LVL13_R4_REP_EC = 0;

	private const int LVL13_R4_SEP_IC = 122;

	private const int LVL13_R4_SEP_EC = 0;

	private const int LVL13_R9_LAYIDX = 1;

	private const int LVL13_R9_REP_IC = 234;

	private const int LVL13_R9_REP_EC = 28;

	private const int LVL13_R9_SEP_IC = 231;

	private const int LVL13_R9_SEP_EC = 29;

	private const int LVL14_R16_LAYIDX = 1;

	private const int LVL14_R16_REP_IC = 121;

	private const int LVL14_R16_REP_EC = 27;

	private const int LVL14_R16_SEP_IC = 124;

	private const int LVL14_R16_SEP_EC = 26;

	private const int LVL14_R20_LAYIDX = 1;

	private const int LVL14_R20_REP_IC = 155;

	private const int LVL14_R20_REP_EC = 0;

	private const int LVL14_R20_SEP_IC = 155;

	private const int LVL14_R20_SEP_EC = 0;

	private const int LVL14_R18_LAYIDX = 1;

	private const int LVL14_R18_REP_IC = 81;

	private const int LVL14_R18_REP_EC = 0;

	private const int LVL14_R18_SEP_IC = 81;

	private const int LVL14_R18_SEP_EC = 0;

	private const int LVL14_R12_LAYIDX = 1;

	private const int LVL14_R12_REP_IC = 224;

	private const int LVL14_R12_REP_EC = 25;

	private const int LVL14_R12_SEP_IC = 215;

	private const int LVL14_R12_SEP_EC = 24;

	private const int LVL15_R7_LAYIDX = 0;

	private const int LVL15_R7_REP_IC = 299;

	private const int LVL15_R7_REP_EC = 42;

	private const int LVL15_R7_SEP_IC = 307;

	private const int LVL15_R7_SEP_EC = 42;

	private const int LVL15_R11_LAYIDX = 1;

	private const int LVL15_R11_REP_IC = 136;

	private const int LVL15_R11_REP_EC = 0;

	private const int LVL15_R11_SEP_IC = 136;

	private const int LVL15_R11_SEP_EC = 0;

	private const int LVL15_R5_LAYIDX = 1;

	private const int LVL15_R5_REP_IC = 204;

	private const int LVL15_R5_REP_EC = 28;

	private const int LVL15_R5_SEP_IC = 204;

	private const int LVL15_R5_SEP_EC = 30;

	private const int LVL15_R23_LAYIDX = 1;

	private const int LVL15_R23_REP_IC = 126;

	private const int LVL15_R23_REP_EC = 0;

	private const int LVL15_R23_SEP_IC = 126;

	private const int LVL15_R23_SEP_EC = 0;

	private const int LVL15_R10_LAYIDX = 0;

	private const int LVL15_R10_REP_IC = 361;

	private const int LVL15_R10_REP_EC = 36;

	private const int LVL15_R10_SEP_IC = 356;

	private const int LVL15_R10_SEP_EC = 36;

	public const int LEVEL_COUNT = 15;

	public static LevelObjective[] ObjectiveRep;

	public static LevelObjective[] ObjectiveSep;

	public static int[] LevelMultiplier;

	public static LevelNameAndLayer[][] RoomsRep;

	public static LevelNameAndLayer[][] RoomsSep;

	static Levels()
	{
		LevelObjective[] array = new LevelObjective[15];
		ref LevelObjective reference = ref array[0];
		LevelObjective levelObjective = new LevelObjective(ObjectiveTypes.DESTROY, Strings.Get(StringConsts.MISSION_TITLE_LIGHT1), Strings.Get(StringConsts.MISSION_BRIEF_LIGHT1));
		reference = levelObjective;
		ref LevelObjective reference2 = ref array[1];
		LevelObjective levelObjective2 = new LevelObjective(ObjectiveTypes.KILL_EM_ALL, Strings.Get(StringConsts.MISSION_TITLE_LIGHT2), Strings.Get(StringConsts.MISSION_BRIEF_LIGHT2));
		reference2 = levelObjective2;
		ref LevelObjective reference3 = ref array[2];
		LevelObjective levelObjective3 = new LevelObjective(ObjectiveTypes.BUILD, Strings.Get(StringConsts.MISSION_TITLE_LIGHT3), Strings.Get(StringConsts.MISSION_BRIEF_LIGHT3));
		reference3 = levelObjective3;
		ref LevelObjective reference4 = ref array[3];
		LevelObjective levelObjective4 = new LevelObjective(ObjectiveTypes.DESTROY, Strings.Get(StringConsts.MISSION_TITLE_LIGHT4), Strings.Get(StringConsts.MISSION_BRIEF_LIGHT4));
		reference4 = levelObjective4;
		ref LevelObjective reference5 = ref array[4];
		LevelObjective levelObjective5 = new LevelObjective(ObjectiveTypes.KILL_EM_ALL, Strings.Get(StringConsts.MISSION_TITLE_LIGHT5), Strings.Get(StringConsts.MISSION_BRIEF_LIGHT5));
		reference5 = levelObjective5;
		ref LevelObjective reference6 = ref array[5];
		LevelObjective levelObjective6 = new LevelObjective(ObjectiveTypes.KILL_EM_ALL, Strings.Get(StringConsts.MISSION_TITLE_LIGHT6), Strings.Get(StringConsts.MISSION_BRIEF_LIGHT6));
		reference6 = levelObjective6;
		ref LevelObjective reference7 = ref array[6];
		LevelObjective levelObjective7 = new LevelObjective(ObjectiveTypes.BUILD, Strings.Get(StringConsts.MISSION_TITLE_LIGHT7), Strings.Get(StringConsts.MISSION_BRIEF_LIGHT7));
		reference7 = levelObjective7;
		ref LevelObjective reference8 = ref array[7];
		LevelObjective levelObjective8 = new LevelObjective(ObjectiveTypes.DESTROY, Strings.Get(StringConsts.MISSION_TITLE_LIGHT8), Strings.Get(StringConsts.MISSION_BRIEF_LIGHT8));
		reference8 = levelObjective8;
		ref LevelObjective reference9 = ref array[8];
		LevelObjective levelObjective9 = new LevelObjective(ObjectiveTypes.BUILD, Strings.Get(StringConsts.MISSION_TITLE_LIGHT9), Strings.Get(StringConsts.MISSION_BRIEF_LIGHT9));
		reference9 = levelObjective9;
		ref LevelObjective reference10 = ref array[9];
		LevelObjective levelObjective10 = new LevelObjective(ObjectiveTypes.DESTROY, Strings.Get(StringConsts.MISSION_TITLE_LIGHT10), Strings.Get(StringConsts.MISSION_BRIEF_LIGHT10));
		reference10 = levelObjective10;
		ref LevelObjective reference11 = ref array[10];
		LevelObjective levelObjective11 = new LevelObjective(ObjectiveTypes.BUILD, Strings.Get(StringConsts.MISSION_TITLE_LIGHT11), Strings.Get(StringConsts.MISSION_BRIEF_LIGHT11));
		reference11 = levelObjective11;
		ref LevelObjective reference12 = ref array[11];
		LevelObjective levelObjective12 = new LevelObjective(ObjectiveTypes.KILL_EM_ALL, Strings.Get(StringConsts.MISSION_TITLE_LIGHT12), Strings.Get(StringConsts.MISSION_BRIEF_LIGHT12));
		reference12 = levelObjective12;
		ref LevelObjective reference13 = ref array[12];
		LevelObjective levelObjective13 = new LevelObjective(ObjectiveTypes.KILL_EM_ALL, Strings.Get(StringConsts.MISSION_TITLE_LIGHT13), Strings.Get(StringConsts.MISSION_BRIEF_LIGHT13));
		reference13 = levelObjective13;
		ref LevelObjective reference14 = ref array[13];
		LevelObjective levelObjective14 = new LevelObjective(ObjectiveTypes.DESTROY, Strings.Get(StringConsts.MISSION_TITLE_LIGHT14), Strings.Get(StringConsts.MISSION_BRIEF_LIGHT14));
		reference14 = levelObjective14;
		ref LevelObjective reference15 = ref array[14];
		LevelObjective levelObjective15 = new LevelObjective(ObjectiveTypes.DESTROY, Strings.Get(StringConsts.MISSION_TITLE_LIGHT15), Strings.Get(StringConsts.MISSION_BRIEF_LIGHT15));
		reference15 = levelObjective15;
		ObjectiveRep = array;
		LevelObjective[] array2 = new LevelObjective[15];
		ref LevelObjective reference16 = ref array2[0];
		LevelObjective levelObjective16 = new LevelObjective(ObjectiveTypes.DESTROY, Strings.Get(StringConsts.MISSION_TITLE_DARK1), Strings.Get(StringConsts.MISSION_BRIEF_DARK1));
		reference16 = levelObjective16;
		ref LevelObjective reference17 = ref array2[1];
		LevelObjective levelObjective17 = new LevelObjective(ObjectiveTypes.KILL_EM_ALL, Strings.Get(StringConsts.MISSION_TITLE_DARK2), Strings.Get(StringConsts.MISSION_BRIEF_DARK2));
		reference17 = levelObjective17;
		ref LevelObjective reference18 = ref array2[2];
		LevelObjective levelObjective18 = new LevelObjective(ObjectiveTypes.BUILD, Strings.Get(StringConsts.MISSION_TITLE_DARK3), Strings.Get(StringConsts.MISSION_BRIEF_DARK3));
		reference18 = levelObjective18;
		ref LevelObjective reference19 = ref array2[3];
		LevelObjective levelObjective19 = new LevelObjective(ObjectiveTypes.BUILD, Strings.Get(StringConsts.MISSION_TITLE_DARK4), Strings.Get(StringConsts.MISSION_BRIEF_DARK4));
		reference19 = levelObjective19;
		ref LevelObjective reference20 = ref array2[4];
		LevelObjective levelObjective20 = new LevelObjective(ObjectiveTypes.KILL_EM_ALL, Strings.Get(StringConsts.MISSION_TITLE_DARK5), Strings.Get(StringConsts.MISSION_BRIEF_DARK5));
		reference20 = levelObjective20;
		ref LevelObjective reference21 = ref array2[5];
		LevelObjective levelObjective21 = new LevelObjective(ObjectiveTypes.KILL_EM_ALL, Strings.Get(StringConsts.MISSION_TITLE_DARK6), Strings.Get(StringConsts.MISSION_BRIEF_DARK6));
		reference21 = levelObjective21;
		ref LevelObjective reference22 = ref array2[6];
		LevelObjective levelObjective22 = new LevelObjective(ObjectiveTypes.DESTROY, Strings.Get(StringConsts.MISSION_TITLE_DARK7), Strings.Get(StringConsts.MISSION_BRIEF_DARK7));
		reference22 = levelObjective22;
		ref LevelObjective reference23 = ref array2[7];
		LevelObjective levelObjective23 = new LevelObjective(ObjectiveTypes.BUILD, Strings.Get(StringConsts.MISSION_TITLE_DARK8), Strings.Get(StringConsts.MISSION_BRIEF_DARK8));
		reference23 = levelObjective23;
		ref LevelObjective reference24 = ref array2[8];
		LevelObjective levelObjective24 = new LevelObjective(ObjectiveTypes.DESTROY, Strings.Get(StringConsts.MISSION_TITLE_DARK9), Strings.Get(StringConsts.MISSION_BRIEF_DARK9));
		reference24 = levelObjective24;
		ref LevelObjective reference25 = ref array2[9];
		LevelObjective levelObjective25 = new LevelObjective(ObjectiveTypes.DESTROY, Strings.Get(StringConsts.MISSION_TITLE_DARK10), Strings.Get(StringConsts.MISSION_BRIEF_DARK10));
		reference25 = levelObjective25;
		ref LevelObjective reference26 = ref array2[10];
		LevelObjective levelObjective26 = new LevelObjective(ObjectiveTypes.BUILD, Strings.Get(StringConsts.MISSION_TITLE_DARK11), Strings.Get(StringConsts.MISSION_BRIEF_DARK11));
		reference26 = levelObjective26;
		ref LevelObjective reference27 = ref array2[11];
		LevelObjective levelObjective27 = new LevelObjective(ObjectiveTypes.KILL_EM_ALL, Strings.Get(StringConsts.MISSION_TITLE_DARK12), Strings.Get(StringConsts.MISSION_BRIEF_DARK12));
		reference27 = levelObjective27;
		ref LevelObjective reference28 = ref array2[12];
		LevelObjective levelObjective28 = new LevelObjective(ObjectiveTypes.KILL_EM_ALL, Strings.Get(StringConsts.MISSION_TITLE_DARK13), Strings.Get(StringConsts.MISSION_BRIEF_DARK13));
		reference28 = levelObjective28;
		ref LevelObjective reference29 = ref array2[13];
		LevelObjective levelObjective29 = new LevelObjective(ObjectiveTypes.BUILD, Strings.Get(StringConsts.MISSION_TITLE_DARK14), Strings.Get(StringConsts.MISSION_BRIEF_DARK14));
		reference29 = levelObjective29;
		ref LevelObjective reference30 = ref array2[14];
		LevelObjective levelObjective30 = new LevelObjective(ObjectiveTypes.DESTROY, Strings.Get(StringConsts.MISSION_TITLE_DARK15), Strings.Get(StringConsts.MISSION_BRIEF_DARK15));
		reference30 = levelObjective30;
		ObjectiveSep = array2;
		LevelMultiplier = new int[15]
		{
			1, 1, 1, 1, 1, 2, 2, 2, 2, 2,
			3, 3, 3, 3, 3
		};
		LevelNameAndLayer[][] array3 = new LevelNameAndLayer[15][];
		LevelNameAndLayer[] array4 = new LevelNameAndLayer[1];
		ref LevelNameAndLayer reference31 = ref array4[0];
		LevelNameAndLayer levelNameAndLayer = new LevelNameAndLayer("room_8_sp", 0, 230, 24);
		reference31 = levelNameAndLayer;
		array3[0] = array4;
		LevelNameAndLayer[] array5 = new LevelNameAndLayer[2];
		ref LevelNameAndLayer reference32 = ref array5[0];
		LevelNameAndLayer levelNameAndLayer2 = new LevelNameAndLayer("room_4_sp", 0, 122, 0);
		reference32 = levelNameAndLayer2;
		ref LevelNameAndLayer reference33 = ref array5[1];
		LevelNameAndLayer levelNameAndLayer3 = new LevelNameAndLayer("room_6_sp", 0, 131, 19);
		reference33 = levelNameAndLayer3;
		array3[1] = array5;
		LevelNameAndLayer[] array6 = new LevelNameAndLayer[2];
		ref LevelNameAndLayer reference34 = ref array6[0];
		LevelNameAndLayer levelNameAndLayer4 = new LevelNameAndLayer("room_19_pl", 0, 158, 0);
		reference34 = levelNameAndLayer4;
		ref LevelNameAndLayer reference35 = ref array6[1];
		LevelNameAndLayer levelNameAndLayer5 = new LevelNameAndLayer("room_15_pl", 0, 131, 17);
		reference35 = levelNameAndLayer5;
		array3[2] = array6;
		LevelNameAndLayer[] array7 = new LevelNameAndLayer[3];
		ref LevelNameAndLayer reference36 = ref array7[0];
		LevelNameAndLayer levelNameAndLayer6 = new LevelNameAndLayer("room_1_sp", 0, 144, 13);
		reference36 = levelNameAndLayer6;
		ref LevelNameAndLayer reference37 = ref array7[1];
		LevelNameAndLayer levelNameAndLayer7 = new LevelNameAndLayer("room_3_sp", 0, 87, 0);
		reference37 = levelNameAndLayer7;
		ref LevelNameAndLayer reference38 = ref array7[2];
		LevelNameAndLayer levelNameAndLayer8 = new LevelNameAndLayer("room_2_sp", 0, 109, 18);
		reference38 = levelNameAndLayer8;
		array3[3] = array7;
		LevelNameAndLayer[] array8 = new LevelNameAndLayer[3];
		ref LevelNameAndLayer reference39 = ref array8[0];
		LevelNameAndLayer levelNameAndLayer9 = new LevelNameAndLayer("room_12_pl", 0, 215, 20);
		reference39 = levelNameAndLayer9;
		ref LevelNameAndLayer reference40 = ref array8[1];
		LevelNameAndLayer levelNameAndLayer10 = new LevelNameAndLayer("room_21_pl", 0, 91, 0);
		reference40 = levelNameAndLayer10;
		ref LevelNameAndLayer reference41 = ref array8[2];
		LevelNameAndLayer levelNameAndLayer11 = new LevelNameAndLayer("room_14_pl", 0, 162, 23);
		reference41 = levelNameAndLayer11;
		array3[4] = array8;
		LevelNameAndLayer[] array9 = new LevelNameAndLayer[2];
		ref LevelNameAndLayer reference42 = ref array9[0];
		LevelNameAndLayer levelNameAndLayer12 = new LevelNameAndLayer("room_11_sp", 0, 136, 0);
		reference42 = levelNameAndLayer12;
		ref LevelNameAndLayer reference43 = ref array9[1];
		LevelNameAndLayer levelNameAndLayer13 = new LevelNameAndLayer("room_9_sp", 0, 231, 29);
		reference43 = levelNameAndLayer13;
		array3[5] = array9;
		LevelNameAndLayer[] array10 = new LevelNameAndLayer[2];
		ref LevelNameAndLayer reference44 = ref array10[0];
		LevelNameAndLayer levelNameAndLayer14 = new LevelNameAndLayer("room_23_sp", 0, 126, 0);
		reference44 = levelNameAndLayer14;
		ref LevelNameAndLayer reference45 = ref array10[1];
		LevelNameAndLayer levelNameAndLayer15 = new LevelNameAndLayer("room_5_sp", 0, 201, 24);
		reference45 = levelNameAndLayer15;
		array3[6] = array10;
		LevelNameAndLayer[] array11 = new LevelNameAndLayer[3];
		ref LevelNameAndLayer reference46 = ref array11[0];
		LevelNameAndLayer levelNameAndLayer16 = new LevelNameAndLayer("room_8_sp", 1, 225, 32);
		reference46 = levelNameAndLayer16;
		ref LevelNameAndLayer reference47 = ref array11[1];
		LevelNameAndLayer levelNameAndLayer17 = new LevelNameAndLayer("room_3_sp", 1, 87, 0);
		reference47 = levelNameAndLayer17;
		ref LevelNameAndLayer reference48 = ref array11[2];
		LevelNameAndLayer levelNameAndLayer18 = new LevelNameAndLayer("room_6_sp", 1, 133, 18);
		reference48 = levelNameAndLayer18;
		array3[7] = array11;
		LevelNameAndLayer[] array12 = new LevelNameAndLayer[3];
		ref LevelNameAndLayer reference49 = ref array12[0];
		LevelNameAndLayer levelNameAndLayer19 = new LevelNameAndLayer("room_14_pl", 1, 160, 27);
		reference49 = levelNameAndLayer19;
		ref LevelNameAndLayer reference50 = ref array12[1];
		LevelNameAndLayer levelNameAndLayer20 = new LevelNameAndLayer("room_19_pl", 1, 158, 0);
		reference50 = levelNameAndLayer20;
		ref LevelNameAndLayer reference51 = ref array12[2];
		LevelNameAndLayer levelNameAndLayer21 = new LevelNameAndLayer("room_13_pl", 0, 144, 22);
		reference51 = levelNameAndLayer21;
		array3[8] = array12;
		LevelNameAndLayer[] array13 = new LevelNameAndLayer[4];
		ref LevelNameAndLayer reference52 = ref array13[0];
		LevelNameAndLayer levelNameAndLayer22 = new LevelNameAndLayer("room_17_pl", 0, 141, 24);
		reference52 = levelNameAndLayer22;
		ref LevelNameAndLayer reference53 = ref array13[1];
		LevelNameAndLayer levelNameAndLayer23 = new LevelNameAndLayer("room_20_pl", 0, 155, 0);
		reference53 = levelNameAndLayer23;
		ref LevelNameAndLayer reference54 = ref array13[2];
		LevelNameAndLayer levelNameAndLayer24 = new LevelNameAndLayer("room_18_pl", 2, 81, 0);
		reference54 = levelNameAndLayer24;
		ref LevelNameAndLayer reference55 = ref array13[3];
		LevelNameAndLayer levelNameAndLayer25 = new LevelNameAndLayer("room_16_pl", 0, 128, 24);
		reference55 = levelNameAndLayer25;
		array3[9] = array13;
		LevelNameAndLayer[] array14 = new LevelNameAndLayer[3];
		ref LevelNameAndLayer reference56 = ref array14[0];
		LevelNameAndLayer levelNameAndLayer26 = new LevelNameAndLayer("room_13_pl", 1, 144, 19);
		reference56 = levelNameAndLayer26;
		ref LevelNameAndLayer reference57 = ref array14[1];
		LevelNameAndLayer levelNameAndLayer27 = new LevelNameAndLayer("room_18_pl", 0, 81, 0);
		reference57 = levelNameAndLayer27;
		ref LevelNameAndLayer reference58 = ref array14[2];
		LevelNameAndLayer levelNameAndLayer28 = new LevelNameAndLayer("room_15_pl", 1, 130, 24);
		reference58 = levelNameAndLayer28;
		array3[10] = array14;
		LevelNameAndLayer[] array15 = new LevelNameAndLayer[3];
		ref LevelNameAndLayer reference59 = ref array15[0];
		LevelNameAndLayer levelNameAndLayer29 = new LevelNameAndLayer("room_19_pl", 2, 158, 0);
		reference59 = levelNameAndLayer29;
		ref LevelNameAndLayer reference60 = ref array15[1];
		LevelNameAndLayer levelNameAndLayer30 = new LevelNameAndLayer("room_21_pl", 1, 91, 0);
		reference60 = levelNameAndLayer30;
		ref LevelNameAndLayer reference61 = ref array15[2];
		LevelNameAndLayer levelNameAndLayer31 = new LevelNameAndLayer("room_17_pl", 1, 141, 30);
		reference61 = levelNameAndLayer31;
		array3[11] = array15;
		LevelNameAndLayer[] array16 = new LevelNameAndLayer[3];
		ref LevelNameAndLayer reference62 = ref array16[0];
		LevelNameAndLayer levelNameAndLayer32 = new LevelNameAndLayer("room_2_sp", 1, 103, 23);
		reference62 = levelNameAndLayer32;
		ref LevelNameAndLayer reference63 = ref array16[1];
		LevelNameAndLayer levelNameAndLayer33 = new LevelNameAndLayer("room_4_sp", 1, 122, 0);
		reference63 = levelNameAndLayer33;
		ref LevelNameAndLayer reference64 = ref array16[2];
		LevelNameAndLayer levelNameAndLayer34 = new LevelNameAndLayer("room_9_sp", 1, 234, 28);
		reference64 = levelNameAndLayer34;
		array3[12] = array16;
		LevelNameAndLayer[] array17 = new LevelNameAndLayer[4];
		ref LevelNameAndLayer reference65 = ref array17[0];
		LevelNameAndLayer levelNameAndLayer35 = new LevelNameAndLayer("room_16_pl", 1, 121, 27);
		reference65 = levelNameAndLayer35;
		ref LevelNameAndLayer reference66 = ref array17[1];
		LevelNameAndLayer levelNameAndLayer36 = new LevelNameAndLayer("room_20_pl", 1, 155, 0);
		reference66 = levelNameAndLayer36;
		ref LevelNameAndLayer reference67 = ref array17[2];
		LevelNameAndLayer levelNameAndLayer37 = new LevelNameAndLayer("room_18_pl", 1, 81, 0);
		reference67 = levelNameAndLayer37;
		ref LevelNameAndLayer reference68 = ref array17[3];
		LevelNameAndLayer levelNameAndLayer38 = new LevelNameAndLayer("room_12_pl", 1, 224, 25);
		reference68 = levelNameAndLayer38;
		array3[13] = array17;
		LevelNameAndLayer[] array18 = new LevelNameAndLayer[5];
		ref LevelNameAndLayer reference69 = ref array18[0];
		LevelNameAndLayer levelNameAndLayer39 = new LevelNameAndLayer("room_7_sp", 0, 299, 42);
		reference69 = levelNameAndLayer39;
		ref LevelNameAndLayer reference70 = ref array18[1];
		LevelNameAndLayer levelNameAndLayer40 = new LevelNameAndLayer("room_11_sp", 1, 136, 0);
		reference70 = levelNameAndLayer40;
		ref LevelNameAndLayer reference71 = ref array18[2];
		LevelNameAndLayer levelNameAndLayer41 = new LevelNameAndLayer("room_5_sp", 1, 204, 28);
		reference71 = levelNameAndLayer41;
		ref LevelNameAndLayer reference72 = ref array18[3];
		LevelNameAndLayer levelNameAndLayer42 = new LevelNameAndLayer("room_23_sp", 1, 126, 0);
		reference72 = levelNameAndLayer42;
		ref LevelNameAndLayer reference73 = ref array18[4];
		LevelNameAndLayer levelNameAndLayer43 = new LevelNameAndLayer("room_10_sp", 0, 361, 36);
		reference73 = levelNameAndLayer43;
		array3[14] = array18;
		RoomsRep = array3;
		LevelNameAndLayer[][] array19 = new LevelNameAndLayer[15][];
		LevelNameAndLayer[] array20 = new LevelNameAndLayer[1];
		ref LevelNameAndLayer reference74 = ref array20[0];
		LevelNameAndLayer levelNameAndLayer44 = new LevelNameAndLayer("room_8_sp", 0, 230, 24);
		reference74 = levelNameAndLayer44;
		array19[0] = array20;
		LevelNameAndLayer[] array21 = new LevelNameAndLayer[2];
		ref LevelNameAndLayer reference75 = ref array21[0];
		LevelNameAndLayer levelNameAndLayer45 = new LevelNameAndLayer("room_4_sp", 0, 122, 0);
		reference75 = levelNameAndLayer45;
		ref LevelNameAndLayer reference76 = ref array21[1];
		LevelNameAndLayer levelNameAndLayer46 = new LevelNameAndLayer("room_6_sp", 0, 131, 19);
		reference76 = levelNameAndLayer46;
		array19[1] = array21;
		LevelNameAndLayer[] array22 = new LevelNameAndLayer[2];
		ref LevelNameAndLayer reference77 = ref array22[0];
		LevelNameAndLayer levelNameAndLayer47 = new LevelNameAndLayer("room_19_pl", 0, 158, 0);
		reference77 = levelNameAndLayer47;
		ref LevelNameAndLayer reference78 = ref array22[1];
		LevelNameAndLayer levelNameAndLayer48 = new LevelNameAndLayer("room_15_pl", 0, 131, 17);
		reference78 = levelNameAndLayer48;
		array19[2] = array22;
		LevelNameAndLayer[] array23 = new LevelNameAndLayer[3];
		ref LevelNameAndLayer reference79 = ref array23[0];
		LevelNameAndLayer levelNameAndLayer49 = new LevelNameAndLayer("room_2_sp", 0, 107, 16);
		reference79 = levelNameAndLayer49;
		ref LevelNameAndLayer reference80 = ref array23[1];
		LevelNameAndLayer levelNameAndLayer50 = new LevelNameAndLayer("room_3_sp", 0, 87, 0);
		reference80 = levelNameAndLayer50;
		ref LevelNameAndLayer reference81 = ref array23[2];
		LevelNameAndLayer levelNameAndLayer51 = new LevelNameAndLayer("room_1_sp", 0, 141, 15);
		reference81 = levelNameAndLayer51;
		array19[3] = array23;
		LevelNameAndLayer[] array24 = new LevelNameAndLayer[3];
		ref LevelNameAndLayer reference82 = ref array24[0];
		LevelNameAndLayer levelNameAndLayer52 = new LevelNameAndLayer("room_14_pl", 0, 160, 23);
		reference82 = levelNameAndLayer52;
		ref LevelNameAndLayer reference83 = ref array24[1];
		LevelNameAndLayer levelNameAndLayer53 = new LevelNameAndLayer("room_21_pl", 0, 91, 0);
		reference83 = levelNameAndLayer53;
		ref LevelNameAndLayer reference84 = ref array24[2];
		LevelNameAndLayer levelNameAndLayer54 = new LevelNameAndLayer("room_12_pl", 0, 217, 20);
		reference84 = levelNameAndLayer54;
		array19[4] = array24;
		LevelNameAndLayer[] array25 = new LevelNameAndLayer[2];
		ref LevelNameAndLayer reference85 = ref array25[0];
		LevelNameAndLayer levelNameAndLayer55 = new LevelNameAndLayer("room_11_sp", 0, 136, 0);
		reference85 = levelNameAndLayer55;
		ref LevelNameAndLayer reference86 = ref array25[1];
		LevelNameAndLayer levelNameAndLayer56 = new LevelNameAndLayer("room_9_sp", 0, 231, 29);
		reference86 = levelNameAndLayer56;
		array19[5] = array25;
		LevelNameAndLayer[] array26 = new LevelNameAndLayer[2];
		ref LevelNameAndLayer reference87 = ref array26[0];
		LevelNameAndLayer levelNameAndLayer57 = new LevelNameAndLayer("room_23_sp", 0, 126, 0);
		reference87 = levelNameAndLayer57;
		ref LevelNameAndLayer reference88 = ref array26[1];
		LevelNameAndLayer levelNameAndLayer58 = new LevelNameAndLayer("room_5_sp", 0, 201, 24);
		reference88 = levelNameAndLayer58;
		array19[6] = array26;
		LevelNameAndLayer[] array27 = new LevelNameAndLayer[3];
		ref LevelNameAndLayer reference89 = ref array27[0];
		LevelNameAndLayer levelNameAndLayer59 = new LevelNameAndLayer("room_6_sp", 1, 131, 22);
		reference89 = levelNameAndLayer59;
		ref LevelNameAndLayer reference90 = ref array27[1];
		LevelNameAndLayer levelNameAndLayer60 = new LevelNameAndLayer("room_3_sp", 1, 87, 0);
		reference90 = levelNameAndLayer60;
		ref LevelNameAndLayer reference91 = ref array27[2];
		LevelNameAndLayer levelNameAndLayer61 = new LevelNameAndLayer("room_8_sp", 1, 232, 32);
		reference91 = levelNameAndLayer61;
		array19[7] = array27;
		LevelNameAndLayer[] array28 = new LevelNameAndLayer[3];
		ref LevelNameAndLayer reference92 = ref array28[0];
		LevelNameAndLayer levelNameAndLayer62 = new LevelNameAndLayer("room_13_pl", 0, 144, 22);
		reference92 = levelNameAndLayer62;
		ref LevelNameAndLayer reference93 = ref array28[1];
		LevelNameAndLayer levelNameAndLayer63 = new LevelNameAndLayer("room_19_pl", 1, 158, 0);
		reference93 = levelNameAndLayer63;
		ref LevelNameAndLayer reference94 = ref array28[2];
		LevelNameAndLayer levelNameAndLayer64 = new LevelNameAndLayer("room_14_pl", 1, 160, 27);
		reference94 = levelNameAndLayer64;
		array19[8] = array28;
		LevelNameAndLayer[] array29 = new LevelNameAndLayer[4];
		ref LevelNameAndLayer reference95 = ref array29[0];
		LevelNameAndLayer levelNameAndLayer65 = new LevelNameAndLayer("room_16_pl", 0, 121, 24);
		reference95 = levelNameAndLayer65;
		ref LevelNameAndLayer reference96 = ref array29[1];
		LevelNameAndLayer levelNameAndLayer66 = new LevelNameAndLayer("room_18_pl", 2, 81, 0);
		reference96 = levelNameAndLayer66;
		ref LevelNameAndLayer reference97 = ref array29[2];
		LevelNameAndLayer levelNameAndLayer67 = new LevelNameAndLayer("room_20_pl", 0, 155, 0);
		reference97 = levelNameAndLayer67;
		ref LevelNameAndLayer reference98 = ref array29[3];
		LevelNameAndLayer levelNameAndLayer68 = new LevelNameAndLayer("room_17_pl", 0, 149, 25);
		reference98 = levelNameAndLayer68;
		array19[9] = array29;
		LevelNameAndLayer[] array30 = new LevelNameAndLayer[3];
		ref LevelNameAndLayer reference99 = ref array30[0];
		LevelNameAndLayer levelNameAndLayer69 = new LevelNameAndLayer("room_15_pl", 1, 130, 22);
		reference99 = levelNameAndLayer69;
		ref LevelNameAndLayer reference100 = ref array30[1];
		LevelNameAndLayer levelNameAndLayer70 = new LevelNameAndLayer("room_18_pl", 0, 89, 0);
		reference100 = levelNameAndLayer70;
		ref LevelNameAndLayer reference101 = ref array30[2];
		LevelNameAndLayer levelNameAndLayer71 = new LevelNameAndLayer("room_13_pl", 1, 144, 22);
		reference101 = levelNameAndLayer71;
		array19[10] = array30;
		LevelNameAndLayer[] array31 = new LevelNameAndLayer[3];
		ref LevelNameAndLayer reference102 = ref array31[0];
		LevelNameAndLayer levelNameAndLayer72 = new LevelNameAndLayer("room_21_pl", 1, 91, 0);
		reference102 = levelNameAndLayer72;
		ref LevelNameAndLayer reference103 = ref array31[1];
		LevelNameAndLayer levelNameAndLayer73 = new LevelNameAndLayer("room_19_pl", 2, 158, 0);
		reference103 = levelNameAndLayer73;
		ref LevelNameAndLayer reference104 = ref array31[2];
		LevelNameAndLayer levelNameAndLayer74 = new LevelNameAndLayer("room_17_pl", 1, 142, 30);
		reference104 = levelNameAndLayer74;
		array19[11] = array31;
		LevelNameAndLayer[] array32 = new LevelNameAndLayer[3];
		ref LevelNameAndLayer reference105 = ref array32[0];
		LevelNameAndLayer levelNameAndLayer75 = new LevelNameAndLayer("room_9_sp", 1, 231, 29);
		reference105 = levelNameAndLayer75;
		ref LevelNameAndLayer reference106 = ref array32[1];
		LevelNameAndLayer levelNameAndLayer76 = new LevelNameAndLayer("room_4_sp", 1, 122, 0);
		reference106 = levelNameAndLayer76;
		ref LevelNameAndLayer reference107 = ref array32[2];
		LevelNameAndLayer levelNameAndLayer77 = new LevelNameAndLayer("room_2_sp", 1, 109, 25);
		reference107 = levelNameAndLayer77;
		array19[12] = array32;
		LevelNameAndLayer[] array33 = new LevelNameAndLayer[4];
		ref LevelNameAndLayer reference108 = ref array33[0];
		LevelNameAndLayer levelNameAndLayer78 = new LevelNameAndLayer("room_12_pl", 1, 215, 24);
		reference108 = levelNameAndLayer78;
		ref LevelNameAndLayer reference109 = ref array33[1];
		LevelNameAndLayer levelNameAndLayer79 = new LevelNameAndLayer("room_18_pl", 1, 81, 0);
		reference109 = levelNameAndLayer79;
		ref LevelNameAndLayer reference110 = ref array33[2];
		LevelNameAndLayer levelNameAndLayer80 = new LevelNameAndLayer("room_20_pl", 1, 155, 0);
		reference110 = levelNameAndLayer80;
		ref LevelNameAndLayer reference111 = ref array33[3];
		LevelNameAndLayer levelNameAndLayer81 = new LevelNameAndLayer("room_16_pl", 1, 124, 26);
		reference111 = levelNameAndLayer81;
		array19[13] = array33;
		LevelNameAndLayer[] array34 = new LevelNameAndLayer[5];
		ref LevelNameAndLayer reference112 = ref array34[0];
		LevelNameAndLayer levelNameAndLayer82 = new LevelNameAndLayer("room_10_sp", 0, 356, 36);
		reference112 = levelNameAndLayer82;
		ref LevelNameAndLayer reference113 = ref array34[1];
		LevelNameAndLayer levelNameAndLayer83 = new LevelNameAndLayer("room_23_sp", 1, 126, 0);
		reference113 = levelNameAndLayer83;
		ref LevelNameAndLayer reference114 = ref array34[2];
		LevelNameAndLayer levelNameAndLayer84 = new LevelNameAndLayer("room_5_sp", 1, 204, 30);
		reference114 = levelNameAndLayer84;
		ref LevelNameAndLayer reference115 = ref array34[3];
		LevelNameAndLayer levelNameAndLayer85 = new LevelNameAndLayer("room_11_sp", 1, 136, 0);
		reference115 = levelNameAndLayer85;
		ref LevelNameAndLayer reference116 = ref array34[4];
		LevelNameAndLayer levelNameAndLayer86 = new LevelNameAndLayer("room_7_sp", 0, 307, 42);
		reference116 = levelNameAndLayer86;
		array19[14] = array34;
		RoomsSep = array19;
	}
}
