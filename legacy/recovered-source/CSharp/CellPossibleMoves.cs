using UnityEngine;

public class CellPossibleMoves
{
	public const uint N = 0u;

	public const uint S = 1u;

	public const uint E = 2u;

	public const uint W = 3u;

	public const uint NE = 4u;

	public const uint NW = 5u;

	public const uint SE = 6u;

	public const uint SW = 7u;

	public const int OBSTACLE = 255;

	public uint obstacle;

	public CellPossibleMoves()
	{
		obstacle = 0u;
	}

	public void Add(uint val)
	{
		obstacle |= (uint)Mathf.Pow(2f, val);
	}

	public void Remove(uint val)
	{
		obstacle &= ~(uint)Mathf.Pow(2f, val);
	}

	public void RemoveAll()
	{
		obstacle = 0u;
	}

	public void SetAsObstacle()
	{
		obstacle = 255u;
	}

	public bool IsObstacle()
	{
		return obstacle == 255;
	}

	public bool Contains(uint val)
	{
		return (obstacle & ~(uint)Mathf.Pow(2f, val)) != obstacle;
	}
}
