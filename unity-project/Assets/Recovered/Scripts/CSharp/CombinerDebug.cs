using UnityEngine;

[ExecuteInEditMode]
public class CombinerDebug : MonoBehaviour
{
	public Color[] GridColors = new Color[0];

	public bool[] DrawGrid = new bool[0];

	public bool[] DrawCubes = new bool[0];

	public int[] GridsY = new int[0];

	private Combiner dm;

	private void Awake()
	{
		dm = (Combiner)base.gameObject.GetComponent(typeof(Combiner));
		Rebuild();
	}

	private void Update()
	{
		if (!base.enabled)
		{
			return;
		}
		if (dm.tagsToProcess.Length != GridColors.Length || dm.tagsToProcess.Length != DrawGrid.Length || dm.tagsToProcess.Length != GridsY.Length || dm.tagsToProcess.Length != DrawCubes.Length)
		{
			Color[] array = new Color[dm.tagsToProcess.Length];
			bool[] array2 = new bool[dm.tagsToProcess.Length];
			int[] array3 = new int[dm.tagsToProcess.Length];
			bool[] array4 = new bool[dm.tagsToProcess.Length];
			for (int i = 0; i < array.Length; i++)
			{
				try
				{
					ref Color reference = ref array[i];
					reference = GridColors[i];
				}
				catch
				{
					array[i] = default(Color);
					array[i].r = Random.RandomRange(0f, 1f);
					array[i].g = Random.RandomRange(0f, 1f);
					array[i].b = Random.RandomRange(0f, 1f);
				}
				try
				{
					array2[i] = DrawGrid[i];
				}
				catch
				{
					array2[i] = false;
				}
				try
				{
					array4[i] = DrawCubes[i];
				}
				catch
				{
					array4[i] = false;
				}
				try
				{
					array3[i] = GridsY[i];
				}
				catch
				{
					array3[i] = i * 10 + 10;
				}
			}
			GridColors = array;
			DrawGrid = array2;
			DrawCubes = array4;
			GridsY = array3;
		}
		Rebuild();
	}

	private void Rebuild()
	{
		dm.Rebuild();
	}

	private void OnDrawGizmos()
	{
		if (!base.enabled)
		{
			return;
		}
		for (int i = 0; i < DrawGrid.Length; i++)
		{
			if (DrawGrid[i])
			{
				DrawG(i);
			}
			if (DrawCubes[i])
			{
				DrawC(i);
			}
		}
	}

	private void DrawG(int pos)
	{
		Color color = new Color(GridColors[pos].r, GridColors[pos].g, GridColors[pos].b);
		Gizmos.color = color;
		Vector3[] minMax = dm.GetMinMax(pos);
		int[] gridSize = dm.GetGridSize(pos);
		int num = gridSize[0];
		int num2 = gridSize[1];
		int num3 = gridSize[2];
		for (int i = 0; i <= num; i++)
		{
			Vector3 vector = default(Vector3);
			Vector3 to = default(Vector3);
			for (int j = 0; j <= num3; j++)
			{
				vector.x = minMax[0].x + dm.gridSizes[pos].x * (float)i;
				vector.y = minMax[0].y;
				vector.z = minMax[0].z + dm.gridSizes[pos].z * (float)j;
				to.x = minMax[0].x + dm.gridSizes[pos].x * (float)i;
				to.y = minMax[0].y + dm.gridSizes[pos].y * (float)num2;
				to.z = minMax[0].z + dm.gridSizes[pos].z * (float)j;
				Gizmos.DrawLine(vector, to);
				for (int k = 0; k <= num2; k++)
				{
					vector.x = minMax[0].x + dm.gridSizes[pos].x * (float)i;
					vector.y = minMax[0].y + dm.gridSizes[pos].y * (float)k;
					vector.z = minMax[0].z;
					to.x = minMax[0].x + dm.gridSizes[pos].x * (float)i;
					to.y = minMax[0].y + dm.gridSizes[pos].y * (float)k;
					to.z = minMax[0].z + dm.gridSizes[pos].z * (float)num3;
					Gizmos.DrawLine(vector, to);
					vector.x = minMax[0].x;
					vector.y = minMax[0].y + dm.gridSizes[pos].y * (float)k;
					vector.z = minMax[0].z + dm.gridSizes[pos].z * (float)j;
					to.x = minMax[0].x + dm.gridSizes[pos].x * (float)num;
					to.y = minMax[0].y + dm.gridSizes[pos].y * (float)k;
					to.z = minMax[0].z + dm.gridSizes[pos].z * (float)j;
					Gizmos.DrawLine(vector, to);
				}
			}
		}
	}

	private void DrawC(int pos)
	{
		Color color = new Color(GridColors[pos].r, GridColors[pos].g, GridColors[pos].b);
		Gizmos.color = color;
		GameObject[] gameObjectsByPos = dm.GetGameObjectsByPos(pos);
		for (int i = 0; i < gameObjectsByPos.Length; i++)
		{
			MeshFilter meshFilter = (MeshFilter)gameObjectsByPos[i].GetComponent(typeof(MeshFilter));
			if (meshFilter != null)
			{
				Mesh sharedMesh = meshFilter.sharedMesh;
				Vector3 center = sharedMesh.bounds.center + gameObjectsByPos[i].transform.position;
				Vector3 size = new Vector3(1f, 1f, 1f);
				Gizmos.DrawCube(center, size);
			}
		}
	}
}
