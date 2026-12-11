using UnityEngine;

public class ObjDestroyBreakablePart : MonoBehaviour, IBreakable
{
	public Transform explosionPoint;

	public GameObject[] additionalObjsToHide;

	public bool explodeOnFloor = true;

	private float _accumTime;

	private float _accumTimeFlash;

	private Transform _emitPoint;

	private GameObject _fallingPieces;

	private bool _hitted;

	private bool _destroyed;

	private bool _destroyParticles;

	private ObjDestroyMultiple _hub;

	private void Start()
	{
		_hub = base.gameObject.transform.parent.GetComponent(typeof(ObjDestroyMultiple)) as ObjDestroyMultiple;
		_hitted = false;
		_destroyed = false;
		_destroyParticles = false;
	}

	private void Update()
	{
		if (_hitted)
		{
			_accumTimeFlash += Time.deltaTime;
			if (_accumTimeFlash < 0.3f)
			{
				float num = 1f - _accumTimeFlash / 0.3f;
				Component[] componentsInChildren = base.gameObject.GetComponentsInChildren(typeof(Renderer));
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					Renderer renderer = componentsInChildren[i] as Renderer;
					if (renderer.material.HasProperty("_Emission"))
					{
						Material material = renderer.material;
						Color color = new Color(num, num, num);
						material.SetColor("_Emission", color);
					}
				}
			}
			else
			{
				_hitted = false;
			}
		}
		if (!_destroyParticles)
		{
			return;
		}
		_accumTime += Time.deltaTime;
		if (_accumTime < 3f)
		{
			if (!(_fallingPieces != null))
			{
				return;
			}
			Component[] componentsInChildren2 = _fallingPieces.GetComponentsInChildren(typeof(Renderer));
			for (int j = 0; j < componentsInChildren2.Length; j++)
			{
				Renderer renderer2 = componentsInChildren2[j] as Renderer;
				if (renderer2.gameObject.name.StartsWith("Brick") && renderer2.material.HasProperty("_Color"))
				{
					Color color2 = renderer2.material.color;
					Material material2 = renderer2.material;
					Color color3 = new Color(color2.r, color2.g, color2.b, Mathf.Lerp(0f, 1f, 3f - _accumTime));
					material2.color = color3;
				}
			}
		}
		else
		{
			if (_fallingPieces != null)
			{
				Object.Destroy(_fallingPieces);
			}
			base.gameObject.SetActiveRecursively(state: false);
			_destroyParticles = false;
		}
	}

	public void HitObject(float damage)
	{
		if (!_hitted)
		{
			_accumTimeFlash = 0f;
			_hitted = true;
			if (Random.value < 0.5f)
			{
				SoundManager.PlaySound(base.transform.position, SndId.SND_SABER_HIT_1);
			}
			else
			{
				SoundManager.PlaySound(base.transform.position, SndId.SND_SABER_HIT_2);
			}
			_hub.HitObject(damage);
		}
	}

	public void Destroy()
	{
		if (_destroyed)
		{
			return;
		}
		SoundManager.PlaySound(base.gameObject.transform.position, SndId.SND_EXPLOSION_MEDIUM);
		if (explosionPoint == null)
		{
			Vector3 vector = base.transform.position;
			if (explodeOnFloor)
			{
				Vector3 origin = new Vector3(vector.x, vector.y + 10f, vector.z);
				if (Physics.Raycast(origin, Vector3.down, out var hitInfo, 50f, 1048576))
				{
					vector = hitInfo.point;
				}
			}
			GameObject explosion = _hub.explosion;
			Vector3 position = vector;
			Vector3 euler = new Vector3(0f, 360f * PseudoRandom.GetNextSingle(), 0f);
			_fallingPieces = (GameObject)Object.Instantiate(explosion, position, Quaternion.Euler(euler));
		}
		else
		{
			GameObject explosion2 = _hub.explosion;
			Vector3 position2 = explosionPoint.position;
			Vector3 euler2 = new Vector3(0f, 360f * PseudoRandom.GetNextSingle(), 0f);
			_fallingPieces = (GameObject)Object.Instantiate(explosion2, position2, Quaternion.Euler(euler2));
		}
		if (base.gameObject.GetComponent<Renderer>() != null)
		{
			base.gameObject.GetComponent<Renderer>().enabled = false;
		}
		Component[] componentsInChildren = base.gameObject.GetComponentsInChildren(typeof(Renderer));
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			((Renderer)componentsInChildren[i]).enabled = false;
		}
		MeshCollider meshCollider = base.gameObject.GetComponent(typeof(MeshCollider)) as MeshCollider;
		if (meshCollider != null)
		{
			meshCollider.sharedMesh = null;
		}
		if (additionalObjsToHide != null)
		{
			for (int j = 0; j < additionalObjsToHide.Length; j++)
			{
				additionalObjsToHide[j].GetComponent<Renderer>().enabled = false;
				Component[] componentsInChildren2 = additionalObjsToHide[j].GetComponentsInChildren(typeof(Renderer));
				for (int k = 0; k < componentsInChildren2.Length; k++)
				{
					((Renderer)componentsInChildren2[k]).enabled = false;
				}
				MeshCollider meshCollider2 = additionalObjsToHide[j].GetComponent(typeof(MeshCollider)) as MeshCollider;
				if (meshCollider2 != null)
				{
					meshCollider2.sharedMesh = null;
				}
			}
		}
		_accumTime = 0f;
		_destroyed = true;
	}

	public void DestroyParticles()
	{
		_accumTime = 0f;
		_destroyParticles = true;
	}
}
