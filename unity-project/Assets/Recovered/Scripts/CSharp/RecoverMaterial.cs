using UnityEngine;

public class RecoverMaterial : MonoBehaviour
{
	public Material originalMaterial;

	private SkinnedMeshRenderer _smr;

	private void Awake()
	{
		Object.DontDestroyOnLoad(this);
	}

	private void Start()
	{
		_smr = base.gameObject.GetComponent(typeof(SkinnedMeshRenderer)) as SkinnedMeshRenderer;
	}

	private void Update()
	{
		if (_smr.sharedMaterial == null || _smr.sharedMaterial.name.StartsWith("Default"))
		{
			Debug.Log("Should recover material");
			_smr.sharedMaterial = originalMaterial;
		}
	}

	public void RecoverNow()
	{
		_smr = base.gameObject.GetComponent(typeof(SkinnedMeshRenderer)) as SkinnedMeshRenderer;
		if (_smr != null)
		{
			_smr.sharedMaterial = originalMaterial;
		}
	}
}
