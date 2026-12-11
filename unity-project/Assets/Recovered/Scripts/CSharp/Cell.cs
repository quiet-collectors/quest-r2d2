using UnityEngine;

public struct Cell
{
	public Vector3 pos;

	public CellPossibleMoves collide;

	public float cost;

	public Cell(float x, float y, float z)
	{
		pos = new Vector3(x, y, z);
		collide = new CellPossibleMoves();
		cost = 1f;
	}

	public Cell(Vector3 p)
	{
		pos = p;
		collide = new CellPossibleMoves();
		cost = 1f;
	}
}
