public class Layers
{
	public const int Default = 1;

	public const int TransparentFX = 2;

	public const int IgnoreRaycast = 4;

	public const int Floor = 1048576;

	public const int Walls = 2097152;

	public const int Props = 4194304;

	public const int Entities = 8388608;

	public const int NPCs = 16777216;

	public const int Columns = 33554432;

	public const int Doors = 67108864;

	public const int Hotspots = 134217728;

	public const int TipTrigger = 268435456;

	public const int FloorNum = 20;

	public const int WallsNum = 21;

	public const int PropsNum = 22;

	public const int EntitiesNum = 23;

	public const int NPCsNum = 24;

	public const int ColumnsNum = 25;

	public const int DoorsNum = 26;

	public const int HotspotsNum = 27;

	public const int TipTriggerNum = 28;

	public static int GetAllExcept(int layer)
	{
		return 0xFFFF & ~layer;
	}
}
