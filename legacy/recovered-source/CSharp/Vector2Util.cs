using UnityEngine;

public class Vector2Util
{
	public static Vector2 Normalize(Vector2 v)
	{
		float num = Mathf.Sqrt(v.x * v.x + v.y * v.y);
		return new Vector2(v.x / num, v.y / num);
	}

	public static float GetAngleBetweenVectors(Vector2 v1, Vector2 v2)
	{
		return Mathf.Acos(Vector2.Dot(v1, v2)) * 57.29578f;
	}
}
