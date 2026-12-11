using UnityEngine;

public class Polygon
{
	private Vector3[] deadAreaPointsWS;

	private Vector2[] deadAreaPointsSS;

	private Vector2[] deadAreaVectorsSS;

	private float zValue;

	private int lastPointNum;

	public Polygon(int sides)
	{
		SetPolygonSideCount(sides);
	}

	public void SetPolygonSideCount(int sides)
	{
		deadAreaPointsWS = new Vector3[sides];
		deadAreaPointsSS = new Vector2[sides];
		deadAreaVectorsSS = new Vector2[sides];
		Clear();
	}

	public void AddPointSS(Vector2 pointSS, float zVal)
	{
		zValue = zVal;
		deadAreaPointsSS[lastPointNum] = pointSS;
		lastPointNum++;
	}

	public void UpdatePoints(Camera cam)
	{
		for (int i = 0; i < deadAreaPointsWS.Length; i++)
		{
			ref Vector3 reference = ref deadAreaPointsWS[i];
			Vector3 position = new Vector3(deadAreaPointsSS[i].x, deadAreaPointsSS[i].y, zValue);
			reference = cam.ScreenToWorldPoint(position);
		}
	}

	public void Clear()
	{
		lastPointNum = 0;
	}

	public void Draw()
	{
		for (int i = 0; i < deadAreaVectorsSS.Length; i++)
		{
			if (i + 1 < deadAreaVectorsSS.Length)
			{
				Debug.DrawLine(deadAreaPointsWS[i], deadAreaPointsWS[i + 1], Color.red);
			}
			else
			{
				Debug.DrawLine(deadAreaPointsWS[i], deadAreaPointsWS[0], Color.red);
			}
		}
	}

	public bool PointIsOutside(Vector3 scnPos)
	{
		for (int i = 0; i < deadAreaVectorsSS.Length; i++)
		{
			if (i + 1 < deadAreaVectorsSS.Length)
			{
				ref Vector2 reference = ref deadAreaVectorsSS[i];
				reference = deadAreaPointsSS[i + 1] - deadAreaPointsSS[i];
			}
			else
			{
				ref Vector2 reference2 = ref deadAreaVectorsSS[i];
				reference2 = deadAreaPointsSS[0] - deadAreaPointsSS[i];
			}
		}
		for (int j = 0; j < deadAreaPointsSS.Length; j++)
		{
			Vector2 v = new Vector2(0f - deadAreaVectorsSS[j].y, deadAreaVectorsSS[j].x);
			Vector2 vector = Vector2Util.Normalize(v);
			Vector2 vector2 = new Vector2(deadAreaPointsSS[j].x - scnPos.x, deadAreaPointsSS[j].y - scnPos.y);
			if (vector2.x * vector.x + vector2.y * vector.y < 0f)
			{
				return true;
			}
		}
		return false;
	}
}
