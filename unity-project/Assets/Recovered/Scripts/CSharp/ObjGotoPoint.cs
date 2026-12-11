using UnityEngine;

public class ObjGotoPoint : MonoBehaviour, ILevelObjective
{
	private GameObject player;

	private GameObject gotoLocation;

	private float gotoLocationRadius;

	private void Start()
	{
		player = GameObject.FindWithTag("Player");
		gotoLocation = GameObject.Find("EntityGotoLocation");
		if (gotoLocation != null)
		{
			MeshFilter meshFilter = gotoLocation.GetComponent(typeof(MeshFilter)) as MeshFilter;
			Mesh mesh = meshFilter.mesh;
			gotoLocationRadius = 0f;
			for (int i = 0; i < mesh.vertices.Length; i++)
			{
				float num = Vector3Util.DistanceXZ(Vector3.zero, mesh.vertices[i]);
				if (num > gotoLocationRadius)
				{
					gotoLocationRadius = num;
				}
			}
			gotoLocationRadius *= gotoLocation.transform.localScale.x;
		}
		else
		{
			Debug.Log("Warning: No EntityGotoLocation placed on the level.");
		}
	}

	private void Update()
	{
	}

	public bool IsObjectiveDone()
	{
		if (player == null)
		{
			return false;
		}
		float num = Vector3Util.DistanceXZ(player.transform.position, gotoLocation.transform.position);
		return num <= gotoLocationRadius;
	}

	public ObjectiveType GetObjectiveType()
	{
		return ObjectiveType.GO_TO_POINT;
	}
}
