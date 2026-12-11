using UnityEngine;

public class RecoverTexturePreloader : MonoBehaviour
{
	public Material originalMaterial;

	public Texture originalTexture;

	private MeshRenderer _mr;

	private void Awake()
	{
		Object.DontDestroyOnLoad(this);
	}

	private void Start()
	{
		_mr = base.gameObject.GetComponent(typeof(MeshRenderer)) as MeshRenderer;
	}

	private void Update()
	{
		if (_mr.sharedMaterial == null)
		{
			Debug.Log("Should recover material");
			_mr.sharedMaterial = originalMaterial;
		}
		if (_mr.sharedMaterial.name.StartsWith("Default"))
		{
			Debug.Log("Should recover material");
			_mr.sharedMaterial = originalMaterial;
		}
		if (_mr.sharedMaterial != null && _mr.sharedMaterial.mainTexture == null)
		{
			Debug.Log("Should recover texture");
			_mr.sharedMaterial.mainTexture = originalTexture;
		}
	}
}
