using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombinerUtility : MonoBehaviour
{
	public static List<GameObject> Combine(GameObject go)
	{
		List<GameObject> list = new List<GameObject>();
		bool generateStrips = false;
		Component[] componentsInChildren = go.GetComponentsInChildren(typeof(MeshFilter));
		Matrix4x4 worldToLocalMatrix = go.transform.worldToLocalMatrix;
		Hashtable hashtable = new Hashtable();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			MeshFilter meshFilter = (MeshFilter)componentsInChildren[i];
			Renderer renderer = componentsInChildren[i].GetComponent<Renderer>();
			MeshCombineUtility.MeshInstance meshInstance = new MeshCombineUtility.MeshInstance
			{
				mesh = meshFilter.mesh
			};
			if (!(renderer != null) || !renderer.enabled || !(meshInstance.mesh != null))
			{
				continue;
			}
			meshInstance.transform = worldToLocalMatrix * meshFilter.transform.localToWorldMatrix;
			GameObject gameObject = meshFilter.gameObject;
			GameObject gameObject2 = gameObject;
			bool flag = false;
			while (gameObject2 != null)
			{
				if (!(gameObject2.transform.localScale.x >= 0f) || !(gameObject2.transform.localScale.y >= 0f) || gameObject2.transform.localScale.z < 0f)
				{
					flag = !flag;
				}
				if ((gameObject2.transform.localScale.x < 0f && !(gameObject2.transform.localScale.y >= 0f)) || (gameObject2.transform.localScale.x < 0f && !(gameObject2.transform.localScale.z >= 0f)) || (gameObject2.transform.localScale.z < 0f && gameObject2.transform.localScale.y < 0f))
				{
					flag = !flag;
				}
				if (gameObject2.transform.localScale.x < 0f && gameObject2.transform.localScale.y < 0f && gameObject2.transform.localScale.x < 0f && gameObject2.transform.localScale.z < 0f && gameObject2.transform.localScale.z < 0f && gameObject2.transform.localScale.y < 0f)
				{
					flag = !flag;
				}
				gameObject2 = ((!(gameObject2.transform.parent == null)) ? gameObject2.transform.parent.gameObject : null);
			}
			if (flag)
			{
				int[] triangles = meshInstance.mesh.triangles;
				for (int j = 0; j < meshInstance.mesh.triangles.Length; j += 3)
				{
					int num = meshInstance.mesh.triangles[j];
					int num2 = meshInstance.mesh.triangles[j + 1];
					triangles[j] = num2;
					triangles[j + 1] = num;
				}
				meshInstance.mesh.triangles = triangles;
				meshInstance.mesh.Optimize();
			}
			Material[] sharedMaterials = renderer.sharedMaterials;
			for (int k = 0; k < sharedMaterials.Length; k++)
			{
				meshInstance.subMeshIndex = Math.Min(k, meshInstance.mesh.subMeshCount - 1);
				ArrayList arrayList = (ArrayList)hashtable[sharedMaterials[k]];
				if (arrayList != null)
				{
					arrayList.Add(meshInstance);
					continue;
				}
				arrayList = new ArrayList();
				arrayList.Add(meshInstance);
				hashtable.Add(sharedMaterials[k], arrayList);
			}
			renderer.enabled = false;
		}
		foreach (object item in hashtable)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			ArrayList arrayList2 = (ArrayList)dictionaryEntry.Value;
			MeshCombineUtility.MeshInstance[] combines = (MeshCombineUtility.MeshInstance[])arrayList2.ToArray(typeof(MeshCombineUtility.MeshInstance));
			if (hashtable.Count == 1)
			{
				if (go.GetComponent(typeof(MeshFilter)) == null)
				{
					go.AddComponent(typeof(MeshFilter));
				}
				if (!go.GetComponent("MeshRenderer"))
				{
					go.AddComponent<MeshRenderer>();
				}
				MeshFilter meshFilter2 = (MeshFilter)go.GetComponent(typeof(MeshFilter));
				meshFilter2.mesh = MeshCombineUtility.Combine(combines, generateStrips);
				go.GetComponent<Renderer>().material = (Material)dictionaryEntry.Key;
				go.GetComponent<Renderer>().enabled = true;
				list.Add(go);
			}
			else
			{
				GameObject gameObject3 = new GameObject("Combined mesh");
				gameObject3.transform.parent = go.transform;
				gameObject3.transform.localScale = Vector3.one;
				gameObject3.transform.localRotation = Quaternion.identity;
				gameObject3.transform.localPosition = Vector3.zero;
				gameObject3.AddComponent(typeof(MeshFilter));
				gameObject3.AddComponent<MeshRenderer>();
				gameObject3.GetComponent<Renderer>().material = (Material)dictionaryEntry.Key;
				MeshFilter meshFilter3 = (MeshFilter)gameObject3.GetComponent(typeof(MeshFilter));
				meshFilter3.mesh = MeshCombineUtility.Combine(combines, generateStrips);
				list.Add(gameObject3);
			}
		}
		return list;
	}
}
