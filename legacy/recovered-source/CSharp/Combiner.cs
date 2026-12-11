using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Combiner : MonoBehaviour
{
	public GameObject ParentObject;

	public string[] tagsToProcess = new string[0];

	public string[] goNamesToExclude = new string[0];

	public Vector3[] gridSizes = new Vector3[0];

	public Vector3[] gridOffsets = new Vector3[0];

	private List<GameObject[]> gameObjects;

	private List<GameObject>[][] grids;

	private List<Vector3[]> gridsMinMax;

	private bool isEditor = true;

	private Hashtable meshFilters;

	private void Start()
	{
		isEditor = false;
		if (ParentObject == null)
		{
			ParentObject = base.gameObject;
		}
		CombinerDebug combinerDebug = (CombinerDebug)base.gameObject.GetComponent(typeof(CombinerDebug));
		if (combinerDebug != null)
		{
			combinerDebug.enabled = false;
		}
		Init();
	}

	private void Init()
	{
		gameObjects = new List<GameObject[]>();
		grids = new List<GameObject>[tagsToProcess.Length][];
		gridsMinMax = new List<Vector3[]>();
		meshFilters = new Hashtable();
		for (int i = 0; i < tagsToProcess.Length; i++)
		{
			GameObject[] array = GameObject.FindGameObjectsWithTag(tagsToProcess[i]);
			List<GameObject> list = new List<GameObject>();
			for (int j = 0; j < array.Length; j++)
			{
				Component[] componentsInChildren = array[j].GetComponentsInChildren(typeof(MeshFilter));
				for (int k = 0; k < componentsInChildren.Length; k++)
				{
					if (meshFilters.ContainsKey(componentsInChildren[k]))
					{
						continue;
					}
					bool flag = false;
					for (int l = 0; l < goNamesToExclude.Length; l++)
					{
						if (componentsInChildren[k].gameObject.name == goNamesToExclude[l])
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						meshFilters.Add(componentsInChildren[k], componentsInChildren[k].gameObject);
						list.Add(componentsInChildren[k].gameObject);
					}
				}
			}
			if (list.Count == 0)
			{
				Debug.Log("Combiner error. There is not objects to combine. Script aborted.");
				break;
			}
			gameObjects.Add(list.ToArray());
			CalculateGrid(i);
		}
	}

	private void CalculateGrid(int pos)
	{
		GameObject[] array = gameObjects[pos];
		gridsMinMax.Add(CalculateMinMax(array, pos));
		Vector3[] minMax = GetMinMax(pos);
		int[] gridSize = GetGridSize(pos);
		int num = gridSize[0];
		int num2 = gridSize[2];
		int num3 = gridSize[3];
		grids[pos] = new List<GameObject>[num3];
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 vector = array[i].transform.position - minMax[0];
			int num4 = (int)Mathf.Floor(vector.x / gridSizes[pos].x);
			int num5 = (int)Mathf.Floor(vector.y / gridSizes[pos].y);
			int num6 = (int)Mathf.Floor(vector.z / gridSizes[pos].z);
			if (grids[pos][num4 + num5 * num2 + num6 * num] == null)
			{
				grids[pos][num4 + num5 * num2 + num6 * num] = new List<GameObject>();
			}
			grids[pos][num4 + num5 * num2 + num6 * num].Add(array[i]);
		}
		for (int j = 0; j < grids[pos].Length; j++)
		{
			if (grids[pos][j] == null || grids[pos][j].Count <= 0)
			{
				continue;
			}
			Vector3 vector2 = grids[pos][j][0].transform.position - minMax[0];
			if (!isEditor)
			{
				GameObject gameObject = new GameObject();
				gameObject.transform.parent = ParentObject.transform;
				gameObject.name = tagsToProcess[pos] + "_" + j;
				Transform obj = gameObject.transform;
				Vector3 position = new Vector3(minMax[0].x + Mathf.Floor(vector2.x / gridSizes[pos].x) * gridSizes[pos].x, minMax[0].y + Mathf.Floor(vector2.y / gridSizes[pos].y) * gridSizes[pos].y, minMax[0].z + Mathf.Floor(vector2.z / gridSizes[pos].z) * gridSizes[pos].z);
				obj.position = position;
				for (int k = 0; k < grids[pos][j].Count; k++)
				{
					grids[pos][j][k].transform.parent = gameObject.transform;
				}
				if (grids[pos][j].Count > 1)
				{
					CombinerUtility.Combine(gameObject);
				}
			}
		}
	}

	private Vector3[] CalculateMinMax(GameObject[] gos, int pos)
	{
		if (gos == null || gos.Length == 0)
		{
			return null;
		}
		Vector3 vector = new Vector3(gos[0].transform.position.x, gos[0].transform.position.y, gos[0].transform.position.z);
		Vector3 vector2 = new Vector3(gos[0].transform.position.x - Mathf.Abs(gridOffsets[pos].x), gos[0].transform.position.y - Mathf.Abs(gridOffsets[pos].y), gos[0].transform.position.z - Mathf.Abs(gridOffsets[pos].z));
		for (int i = 1; i < gos.Length; i++)
		{
			vector2.x = Mathf.Max(vector2.x, gos[i].transform.position.x);
			vector2.y = Mathf.Max(vector2.y, gos[i].transform.position.y);
			vector2.z = Mathf.Max(vector2.z, gos[i].transform.position.z);
			vector.x = Mathf.Min(vector.x, gos[i].transform.position.x - Mathf.Abs(gridOffsets[pos].x));
			vector.y = Mathf.Min(vector.y, gos[i].transform.position.y - Mathf.Abs(gridOffsets[pos].y));
			vector.z = Mathf.Min(vector.z, gos[i].transform.position.z - Mathf.Abs(gridOffsets[pos].z));
		}
		return new Vector3[2] { vector, vector2 };
	}

	public void Rebuild()
	{
		Init();
	}

	public Vector3[] GetMinMax(int pos)
	{
		return gridsMinMax[pos];
	}

	public int[] GetGridSize(int pos)
	{
		Vector3[] minMax = GetMinMax(pos);
		Vector3 vector = minMax[1] - minMax[0];
		int num = (int)Mathf.Ceil(vector.x / gridSizes[pos].x);
		int num2 = (int)Mathf.Ceil(vector.y / gridSizes[pos].y);
		int num3 = (int)Mathf.Ceil(vector.z / gridSizes[pos].z);
		return new int[4]
		{
			num,
			num2,
			num3,
			num * num2 * num3
		};
	}

	public GameObject[] GetGameObjectsByPos(int pos)
	{
		return gameObjects[pos];
	}
}
