using System;
using UnityEngine;

public class Vector3Util
{
	public static Vector3 GetLookAt(Vector3 ori, Vector3 dst)
	{
		Vector3 result = dst - ori;
		result.Normalize();
		return result;
	}

	public static Vector3 GetPoint(Vector3 ori, Vector3 dir, float distance)
	{
		return new Ray(ori, dir).GetPoint(distance);
	}

	public static float DistanceXZ(Vector3 v1, Vector3 v2)
	{
		return Mathf.Sqrt((v1.x - v2.x) * (v1.x - v2.x) + (v1.z - v2.z) * (v1.z - v2.z));
	}

	public static Vector3 Normalize(Vector3 v)
	{
		v.Normalize();
		return v;
	}

	public static Vector3 RotateX(Vector3 v, float angle)
	{
		float f = angle * ((float)Math.PI / 180f);
		return new Vector3(v.x, v.y * Mathf.Cos(f) + v.z * Mathf.Sin(f), v.y * Mathf.Sin(f) * -1f + v.z * Mathf.Cos(f));
	}

	public static Vector3 RotateY(Vector3 v, float angle)
	{
		float f = angle * ((float)Math.PI / 180f);
		return new Vector3(v.x * Mathf.Cos(f) + v.z * Mathf.Sin(f) * -1f, v.y, v.x * Mathf.Sin(f) + v.z * Mathf.Cos(f));
	}

	public static Vector3 RotateZ(Vector3 v, float angle)
	{
		float f = angle * ((float)Math.PI / 180f);
		return new Vector3(v.x * Mathf.Cos(f) + v.y * Mathf.Sin(f), v.x * Mathf.Sin(f) * -1f + v.y * Mathf.Cos(f), v.z);
	}

	public static Vector3 RotateXRad(Vector3 v, float angle)
	{
		return new Vector3(v.x, v.y * Mathf.Cos(angle) + v.z * Mathf.Sin(angle), v.y * Mathf.Sin(angle) * -1f + v.z * Mathf.Cos(angle));
	}

	public static Vector3 RotateYRad(Vector3 v, float angle)
	{
		return new Vector3(v.x * Mathf.Cos(angle) + v.z * Mathf.Sin(angle) * -1f, v.y, v.x * Mathf.Sin(angle) + v.z * Mathf.Cos(angle));
	}

	public static Vector3 RotateZRad(Vector3 v, float angle)
	{
		return new Vector3(v.x * Mathf.Cos(angle) + v.y * Mathf.Sin(angle), v.x * Mathf.Sin(angle) * -1f + v.y * Mathf.Cos(angle), v.z);
	}

	public static Vector3 ApplyRandonOnAngleY(Vector3 pos, int maxErrorDegrees, float err)
	{
		float num = (float)maxErrorDegrees * err;
		float num2 = PseudoRandom.GetNextSingle() * num;
		return RotateY(pos, num2 - num / 2f);
	}
}
