using System;
using UnityEngine;

public class CharacterSight
{
	public static GameObject IsEnemyAtSight(GameObject goFrom, GameObject goTo, float radiusOfSight, float angleOfSight, bool drawGuideLines)
	{
		Vector3 position = goFrom.transform.position;
		if (Vector3Util.DistanceXZ(goTo.transform.position, position) < radiusOfSight)
		{
			Vector3 vector = goTo.transform.position - position;
			Vector2 v = new Vector2(vector.x, vector.z);
			Vector2 vector2 = Vector2Util.Normalize(v);
			Vector2 vector3 = new Vector2(goFrom.transform.forward.x, goFrom.transform.forward.z);
			float num = 0f;
			if (vector2 != vector3)
			{
				num = Vector2Util.GetAngleBetweenVectors(vector2, vector3);
			}
			if (angleOfSight / -2f <= num && num <= angleOfSight / 2f && Physics.Raycast(position, goTo.transform.position - position, out var hitInfo, Layers.GetAllExcept(268435456)) && hitInfo.transform.name == goTo.name)
			{
				if (drawGuideLines)
				{
					Debug.DrawRay(position, goTo.transform.position - position, Color.green);
				}
				return goTo;
			}
		}
		if (drawGuideLines)
		{
			Debug.DrawRay(position, goTo.transform.position - position, Color.red);
		}
		return null;
	}

	public static bool IsEnemyInsideCone(GameObject goFrom, GameObject goTo, float radiusOfSight, float angleOfSight)
	{
		Vector3 position = goFrom.transform.position;
		if (Vector3Util.DistanceXZ(goTo.transform.position, position) < radiusOfSight)
		{
			Vector3 vector = goTo.transform.position - position;
			Vector2 v = new Vector2(vector.x, vector.z);
			Vector2 vector2 = Vector2Util.Normalize(v);
			Vector2 vector3 = new Vector2(goFrom.transform.forward.x, goFrom.transform.forward.z);
			float num = 0f;
			if (vector2 != vector3)
			{
				num = Vector2Util.GetAngleBetweenVectors(vector2, vector3);
			}
			if (angleOfSight / -2f <= num && num <= angleOfSight / 2f)
			{
				return true;
			}
		}
		return false;
	}

	public static void DrawCone(GameObject go, float radiusOfSight, float angleOfSight, Color lineColor)
	{
		Vector3 position = go.transform.position;
		Vector3 v = new Vector3(radiusOfSight, 0f, 0f);
		Vector3 v2 = new Vector3(radiusOfSight * Mathf.Cos(angleOfSight / 2f * ((float)Math.PI / 180f)), 0f, radiusOfSight * Mathf.Sin(angleOfSight / 2f * ((float)Math.PI / 180f)));
		Vector3 v3 = new Vector3(radiusOfSight * Mathf.Cos(angleOfSight / -2f * ((float)Math.PI / 180f)), 0f, radiusOfSight * Mathf.Sin(angleOfSight / -2f * ((float)Math.PI / 180f)));
		float angle = go.transform.localEulerAngles.y - 90f;
		Vector3 vector = Vector3Util.RotateY(v, angle);
		Vector3 vector2 = Vector3Util.RotateY(v2, angle);
		Vector3 vector3 = Vector3Util.RotateY(v3, angle);
		Vector3 vector4 = position;
		Vector3 vector5 = new Vector3(position.x + vector.x, position.y + vector.y, position.z - vector.z);
		Vector3 vector6 = new Vector3(position.x + vector2.x, position.y + vector2.y, position.z - vector2.z);
		Vector3 vector7 = new Vector3(position.x + vector3.x, position.y + vector3.y, position.z - vector3.z);
		Debug.DrawLine(vector4, vector6, lineColor);
		Debug.DrawLine(vector6, vector5, lineColor);
		Debug.DrawLine(vector5, vector7, lineColor);
		Debug.DrawLine(vector7, vector4, lineColor);
	}
}
