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

	private static Vector3Int CellAt(Vector3 position, Vector3 origin, Vector3 cellSize)
	{
		Vector3 delta = position - origin;
		return new Vector3Int(Mathf.FloorToInt(delta.x / cellSize.x),
			Mathf.FloorToInt(delta.y / cellSize.y), Mathf.FloorToInt(delta.z / cellSize.z));
	}

	private Vector3[] CalculateMinMax(GameObject[] objects, int pos)
	{
		Vector3 min = objects[0].transform.position;
		Vector3 max = min;
		for (int i = 1; i < objects.Length; i++)
		{
			Vector3 point = objects[i].transform.position;
			min = Vector3.Min(min, point);
			max = Vector3.Max(max, point);
		}
		Vector3 offset = gridOffsets[pos];
		Vector3 origin = min - new Vector3(Mathf.Abs(offset.x), Mathf.Abs(offset.y), Mathf.Abs(offset.z));
		return new[] { origin, max };
	}

	public int[] GetGridSize(int pos)
	{
		Vector3[] bounds = GetMinMax(pos);
		// The maximum is itself an object position and belongs to a cell,
		// including when all objects share a coordinate or lie on a boundary.
		Vector3Int size = CellAt(bounds[1], bounds[0], gridSizes[pos]) + Vector3Int.one;
		return new[] { size.x, size.y, size.z, checked(size.x * size.y * size.z) };
	}

	private void CalculateGrid(int pos)
	{
		GameObject[] objects = gameObjects[pos];
		Vector3[] bounds = CalculateMinMax(objects, pos);
		gridsMinMax.Add(bounds);
		int[] size = GetGridSize(pos);
		int width = size[0], depth = size[2];
		int plane = width * depth;
		Vector3 origin = bounds[0], cellSize = gridSizes[pos];
		var cells = grids[pos] = new List<GameObject>[size[3]];
		foreach (GameObject item in objects)
		{
			Vector3Int cell = CellAt(item.transform.position, origin, cellSize);
			int index = cell.x + cell.z * width + cell.y * plane;
			if (cells[index] == null) cells[index] = new List<GameObject>();
			cells[index].Add(item);
		}
		if (isEditor) return;
		for (int index = 0; index < cells.Length; index++)
		{
			List<GameObject> members = cells[index];
			if (members == null) continue;
			var group = new GameObject(tagsToProcess[pos] + "_" + index);
			group.transform.SetParent(ParentObject.transform, true);
			var cell = new Vector3(index % width, index / plane, index / width % depth);
			group.transform.position = origin + Vector3.Scale(cell, cellSize);
			foreach (GameObject item in members)
				item.transform.SetParent(group.transform, true);
			if (members.Count > 1) CombinerUtility.Combine(group);
		}
	}

	public void Rebuild()
	{
		Init();
	}

	public Vector3[] GetMinMax(int pos)
	{
		return gridsMinMax[pos];
	}

	public GameObject[] GetGameObjectsByPos(int pos)
	{
		return gameObjects[pos];
	}
}
