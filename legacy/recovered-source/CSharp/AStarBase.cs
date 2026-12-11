using UnityEngine;

public class AStarBase
{
	public Vector3 pos;

	public float cost;

	public AStarBase prevBase;

	public AStarBase nextBase;

	public AStarBase()
	{
	}

	public AStarBase(Vector3 p, float c)
	{
		pos = p;
		cost = c;
		prevBase = null;
		nextBase = null;
	}
}
