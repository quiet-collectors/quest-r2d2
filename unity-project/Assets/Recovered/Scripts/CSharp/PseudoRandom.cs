using UnityEngine;

public class PseudoRandom
{
	public static float GetNextSingle()
	{
		return Random.value;
	}

	public static int GetNextInt(int maxBound)
	{
		return (int)Mathf.Floor(Random.value * (float)maxBound);
	}

	public static int GetNextInt(int minBound, int maxBound)
	{
		return Random.Range(minBound, maxBound);
	}
}
