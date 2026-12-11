using UnityEngine;

public class GlobalMaterialChanger : MonoBehaviour
{
	public GameObject rootGameObject;

	public Material materialReplacement;

	private void Start()
	{
		if (!(rootGameObject == null) && !(materialReplacement == null))
		{
			RecursiveMaterialChanger(rootGameObject, materialReplacement);
		}
	}

	private void Update()
	{
	}

	private void RecursiveMaterialChanger(GameObject parent, Material mat)
	{
		int childCount = parent.transform.GetChildCount();
		if (parent.GetComponent<Renderer>() != null)
		{
			parent.GetComponent<Renderer>().material = mat;
		}
		for (int i = 0; i < childCount; i++)
		{
			GameObject parent2 = parent.transform.GetChild(i).gameObject;
			RecursiveMaterialChanger(parent2, mat);
		}
	}
}
