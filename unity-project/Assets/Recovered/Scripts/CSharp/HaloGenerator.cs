using UnityEngine;

public class HaloGenerator : MonoBehaviour
{
	public GameObject lightsaber;

	public Material lightsaberMaterial;

	public float thickness = 0.05f;

	private MeshFilter lightsaberMeshFilter;

	private MeshFilter lightsaberMeshFilterOriginal;

	private MeshRenderer lightsaberMeshRenderer;

	private bool readed;

	private void Start()
	{
	}

	public void SetMesh()
	{
		if (!readed)
		{
			lightsaberMeshFilterOriginal = lightsaber.GetComponent(typeof(MeshFilter)) as MeshFilter;
			if (!(lightsaberMeshFilterOriginal == null) && !(lightsaberMaterial == null))
			{
				lightsaberMeshRenderer = base.gameObject.AddComponent(typeof(MeshRenderer)) as MeshRenderer;
				lightsaberMeshFilter = base.gameObject.AddComponent(typeof(MeshFilter)) as MeshFilter;
				lightsaberMeshFilter.mesh = lightsaberMeshFilterOriginal.mesh;
				lightsaberMeshRenderer.material = lightsaberMaterial;
				lightsaberMeshRenderer.material.SetFloat("_Thickness", thickness);
				readed = true;
			}
		}
		else
		{
			lightsaberMeshFilter.sharedMesh = lightsaberMeshFilterOriginal.sharedMesh;
		}
	}

	public void SetMaterial(Material m)
	{
		lightsaberMeshRenderer.material = m;
		lightsaberMeshRenderer.material.SetFloat("_Thickness", thickness);
	}
}
