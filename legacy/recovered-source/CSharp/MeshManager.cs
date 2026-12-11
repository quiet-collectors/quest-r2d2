using System.Collections.Generic;
using UnityEngine;

public class MeshManager
{
	private static Dictionary<string, Mesh> _tileMeshes = new Dictionary<string, Mesh>();

	public static Mesh GetMesh(string meshName)
	{
		if (_tileMeshes.ContainsKey(meshName))
		{
			return _tileMeshes[meshName];
		}
		return null;
	}

	public static void AddMesh(string meshName, Mesh newMesh)
	{
		if (!_tileMeshes.ContainsKey(meshName))
		{
			_tileMeshes.Add(meshName, newMesh);
		}
	}

	public static void ClearAll()
	{
		_tileMeshes.Clear();
	}
}
