using UnityEngine;

public class WigDisabler : MonoBehaviour
{
	private GameObject _player;

	public Material originalMaterial;

	public Texture originalTexture;

	private MeshRenderer _mr;

	private void Awake()
	{
		Object.DontDestroyOnLoad(this);
	}

	private void Start()
	{
		_player = GameObject.FindGameObjectWithTag("Player");
		_mr = base.gameObject.GetComponent(typeof(MeshRenderer)) as MeshRenderer;
	}

	private void OnEnable()
	{
		checkTexture();
		if (_player != null)
		{
			HelmetCheat helmetCheat = _player.GetComponent(typeof(HelmetCheat)) as HelmetCheat;
			if (helmetCheat.IsAnyHelmetEnabled())
			{
				base.gameObject.active = false;
			}
		}
	}

	private void Update()
	{
		checkTexture();
	}

	private void checkTexture()
	{
		if (_mr.sharedMaterial == null || (_mr.sharedMaterial != null && _mr.sharedMaterial.name.StartsWith("Default")))
		{
			Debug.Log("Should recover material");
			_mr.sharedMaterial = originalMaterial;
		}
		if (_mr.sharedMaterial != null && (_mr.sharedMaterial.mainTexture == null || _mr.sharedMaterial.name.StartsWith("Default")))
		{
			Debug.Log("Should recover texture");
			_mr.sharedMaterial.mainTexture = originalTexture;
		}
	}
}
