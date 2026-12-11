using UnityEngine;

public class DebugEx
{
	public static void DrawRect(Vector3 center, Vector3 normal, float width, float height, Color c)
	{
		Vector3 vector = Vector3Util.RotateX(normal, 90f);
		Vector3 vector2 = Vector3Util.RotateZ(normal, 90f);
		Vector3 vector3 = Vector3Util.RotateX(normal, -90f);
		Vector3 vector4 = Vector3Util.RotateZ(normal, -90f);
		Debug.DrawLine(vector, vector2, c);
		Debug.DrawLine(vector2, vector3, c);
		Debug.DrawLine(vector3, vector4, c);
		Debug.DrawLine(vector4, vector, c);
	}

	public static void DrawRectXZ(Vector3 center, float width, float height, Color c)
	{
		Vector3 vector = new Vector3(center.x - width / 2f, center.y, center.z - height / 2f);
		Vector3 vector2 = new Vector3(center.x - width / 2f, center.y, center.z + height / 2f);
		Vector3 vector3 = new Vector3(center.x + width / 2f, center.y, center.z + height / 2f);
		Vector3 vector4 = new Vector3(center.x + width / 2f, center.y, center.z - height / 2f);
		Debug.DrawLine(vector, vector2, c);
		Debug.DrawLine(vector2, vector3, c);
		Debug.DrawLine(vector3, vector4, c);
		Debug.DrawLine(vector4, vector, c);
	}

	public static void DrawRectCrossXZ(Vector3 center, float width, float height, Color c)
	{
		Vector3 vector = new Vector3(center.x - width / 2f, center.y, center.z - height / 2f);
		Vector3 vector2 = new Vector3(center.x - width / 2f, center.y, center.z + height / 2f);
		Vector3 vector3 = new Vector3(center.x + width / 2f, center.y, center.z + height / 2f);
		Vector3 vector4 = new Vector3(center.x + width / 2f, center.y, center.z - height / 2f);
		Debug.DrawLine(vector, vector2, c);
		Debug.DrawLine(vector2, vector3, c);
		Debug.DrawLine(vector3, vector4, c);
		Debug.DrawLine(vector4, vector, c);
		Debug.DrawLine(vector, vector3, c);
		Debug.DrawLine(vector2, vector4, c);
	}
}
