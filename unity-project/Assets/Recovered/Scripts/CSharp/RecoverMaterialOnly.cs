using UnityEngine;

public class RecoverMaterialOnly : MonoBehaviour
{
	public Material originalMaterial;

	private void Awake()
	{
		Object.DontDestroyOnLoad(this);
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (base.gameObject.GetComponent<Renderer>().sharedMaterial == null)
		{
			Debug.Log("Should recover material (RecoverMaterialOnly)");
			base.gameObject.GetComponent<Renderer>().sharedMaterial = originalMaterial;
		}
	}
}
