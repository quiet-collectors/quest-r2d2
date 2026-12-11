using UnityEngine;

public class Particle
{
	private const float DEF_LIFE_TIME = 0.8f;

	private float _accumTime;

	private GameObject _go;

	private Transform _attachToTransform;

	private float _lifeTime;

	public bool active;

	public GameObject go => _go;

	public Particle(GameObject particleGO)
	{
		_accumTime = 0f;
		_go = particleGO;
		_go.active = false;
		_lifeTime = 0.8f;
		active = false;
	}

	public void Update()
	{
		if (active)
		{
			if (_attachToTransform != null)
			{
				_go.transform.position = _attachToTransform.position;
			}
			_accumTime += Time.deltaTime;
			if (_accumTime > _lifeTime)
			{
				Destroy();
			}
		}
	}

	public void Destroy()
	{
		_go.active = false;
		active = false;
	}

	public void StopEmit()
	{
		_lifeTime = 5f;
		_go.GetComponent<QuestLegacyEmitter>().emit = false;
	}

	public void Emit(Vector3 pos)
	{
		Emit(pos, null, 0.8f);
	}

	public void Emit(Vector3 pos, Transform attachToTransform)
	{
		Emit(pos, attachToTransform, 0.8f);
	}

	public void Emit(Vector3 pos, Transform attachToTransform, float lifeTime)
	{
		_go.transform.position = pos;
		_go.active = true;
		_go.GetComponent<QuestLegacyEmitter>().emit = true;
		_go.GetComponent<QuestLegacyEmitter>().Emit();
		_attachToTransform = attachToTransform;
		_lifeTime = lifeTime;
		active = true;
		_accumTime = 0f;
	}
}
