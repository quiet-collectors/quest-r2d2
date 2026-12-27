using UnityEngine;

public class BreakableObject : MonoBehaviour, IBreakable
{
	public int initialLifeEnery = 50;

	public GameObject explosion;

	public GameObject gem;

	public GameObject[] additionalObjsToHideImmediate;

	public GameObject[] additionalObjsToHideAtEnd;

	private float _currentEnergy;

	private float _accumTime;

	private float _accumTimeFlash;

	private Transform _emitPoint;

	private Transform _emitPointSmoke;

	private Transform _explosionPoint;

	private GameObject _fallingPieces;

	private ObjDestroy _hub;

	private Particle _smokePS;

	private bool _notifyDestroy;

	private bool _geometryHidden;

	private bool _hitted;

	// Rocks hide themselves after 0.15 s and objective antennas switch off immediately.
	// Their detached bricks must keep the original scaled-time fade even then.
	private sealed class DebrisLifetime : MonoBehaviour
	{
		private float expires;
		private Renderer[] pieces;

		private void Awake()
		{
			expires = Time.time + 3f;
			Object.Destroy(gameObject, 3f);
			pieces = GetComponentsInChildren<Renderer>();
		}

		private void Update()
		{
			float remaining = expires - Time.time;
			if (remaining >= 1f) return;
			foreach (Renderer piece in pieces)
			{
				if (!piece || !piece.name.StartsWith("Brick")) continue;
				Material material = piece.material;
				if (!material.HasProperty("_Color")) continue;
				Color color = material.color;
				color.a = Mathf.Clamp01(remaining);
				material.color = color;
			}
		}
	}

	private void Awake()
	{
		Transform parent = base.transform;
		while (parent != base.transform.root)
		{
			if (parent.GetComponent(typeof(ObjDestroy)) != null)
			{
				_hub = parent.GetComponent(typeof(ObjDestroy)) as ObjDestroy;
			}
			else
			{
				if (_hub == null && parent.parent != null)
				{
					_hub = parent.parent.GetComponent(typeof(ObjDestroy)) as ObjDestroy;
				}
				if (_hub == null && parent.parent != null && parent.parent.parent != null)
				{
					_hub = parent.parent.parent.GetComponent(typeof(ObjDestroy)) as ObjDestroy;
				}
			}
			parent = parent.parent;
		}
		if (_hub != null)
		{
			explosion = _hub.explosion;
			gem = _hub.gem;
		}
	}

	private void Start()
	{
		_currentEnergy = initialLifeEnery;
		Component[] componentsInChildren = base.gameObject.GetComponentsInChildren(typeof(Transform));
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (string.Compare(componentsInChildren[i].name, "emitPoint") == 0)
			{
				_emitPoint = componentsInChildren[i].transform;
			}
			if (string.Compare(componentsInChildren[i].name, "emitPointSmoke") == 0)
			{
				_emitPointSmoke = componentsInChildren[i].transform;
			}
			if (string.Compare(componentsInChildren[i].name, "explosionPoint") == 0)
			{
				_explosionPoint = componentsInChildren[i].transform;
			}
		}
		_notifyDestroy = false;
		if (_emitPoint == null)
		{
			_emitPoint = base.gameObject.transform;
		}
		_geometryHidden = false;
		_hitted = false;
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
		if (_currentEnergy != 0f)
		{
			return;
		}
		if (!_notifyDestroy)
		{
			if (_hub != null)
			{
				_hub.NotifyPanelDestroy();
			}
			_notifyDestroy = true;
		}
		_accumTime += Time.deltaTime;
		if (_accumTime > 0.15f && !_geometryHidden)
		{
			Vector3 position = base.gameObject.transform.position;
			base.gameObject.GetComponent<Renderer>().enabled = false;
			MeshCollider meshCollider = base.gameObject.GetComponent<Collider>() as MeshCollider;
			if (meshCollider != null)
			{
				meshCollider.sharedMesh = null;
			}
			else
			{
				BoxCollider boxCollider = base.gameObject.GetComponent<Collider>() as BoxCollider;
				boxCollider.size = Vector3.zero;
			}
			Component[] componentsInChildren2 = base.gameObject.GetComponentsInChildren(typeof(Renderer));
			for (int j = 0; j < componentsInChildren2.Length; j++)
			{
				Renderer renderer2 = componentsInChildren2[j] as Renderer;
				renderer2.enabled = false;
			}
			if (additionalObjsToHideImmediate != null)
			{
				for (int k = 0; k < additionalObjsToHideImmediate.Length; k++)
				{
					if (additionalObjsToHideImmediate[k] != null)
					{
						additionalObjsToHideImmediate[k].SetActiveRecursively(state: false);
					}
				}
			}
			spawnObject(position);
			_geometryHidden = true;
		}
		if (_accumTime < 3f)
		{
			if (_smokePS != null)
			{
				_smokePS.StopEmit();
			}
			return;
		}
		base.gameObject.SetActiveRecursively(state: false);
		if (additionalObjsToHideAtEnd == null)
		{
			return;
		}
		for (int m = 0; m < additionalObjsToHideAtEnd.Length; m++)
		{
			if (additionalObjsToHideAtEnd[m] != null)
			{
				additionalObjsToHideAtEnd[m].SetActiveRecursively(state: false);
			}
		}
	}

	public void HitObject(float damage)
	{
		if (_hitted || _currentEnergy == 0f)
		{
			return;
		}
		if (Random.value < 0.5f)
		{
			SoundManager.PlaySound(_emitPoint.position, SndId.SND_SABER_HIT_1);
		}
		else
		{
			SoundManager.PlaySound(_emitPoint.position, SndId.SND_SABER_HIT_2);
		}
		_currentEnergy -= damage;
		if (_currentEnergy < 0f)
		{
			_currentEnergy = 0f;
		}
		if (_currentEnergy == 0f)
		{
			Destroy();
			return;
		}
		if (_emitPoint != null)
		{
			ParticleManager.EmitSparks(_emitPoint.position, _emitPoint);
		}
		if (_emitPointSmoke != null && _currentEnergy < 50f && _smokePS == null)
		{
			_smokePS = ParticleManager.EmitSmoke(_emitPointSmoke.position, _emitPointSmoke);
		}
		_accumTimeFlash = 0f;
		_hitted = true;
	}

	private void spawnObject(Vector3 pos)
	{
		if (!(gem != null))
		{
			return;
		}
		if (!(gem.GetComponent(typeof(BattleDroid)) as BattleDroid != null))
		{
			if (_explosionPoint == null)
			{
				GameObject original = gem;
				Vector3 position = new Vector3(pos.x, pos.y + 0.21f, pos.z);
				Vector3 euler = new Vector3(270f, 0f, 0f);
				Object.Instantiate(original, position, Quaternion.Euler(euler));
			}
			else
			{
				GameObject original2 = gem;
				Vector3 vector = new Vector3(_explosionPoint.position.x, _explosionPoint.position.y + 0.21f, _explosionPoint.position.z);
				Vector3 position2 = vector;
				Vector3 euler2 = new Vector3(270f, 0f, 0f);
				Object.Instantiate(original2, position2, Quaternion.Euler(euler2));
			}
			return;
		}
		Vector3 origin = new Vector3(pos.x, pos.y + 20f, pos.z);
		if (!Physics.Raycast(origin, Vector3.down, out var hitInfo, 50f, 1048576))
		{
			return;
		}
		Vector3 point = hitInfo.point;
		CharacterController characterController = gem.GetComponent(typeof(CharacterController)) as CharacterController;
		GameObject original3 = gem;
		Vector3 position3 = new Vector3(point.x, point.y + characterController.height, point.z);
		GameObject gameObject = (GameObject)Object.Instantiate(original3, position3, Quaternion.Euler(Vector3.zero));
		DroidStateMaster droidStateMaster = gameObject.GetComponentInChildren(typeof(DroidStateMaster)) as DroidStateMaster;
		if (droidStateMaster != null)
		{
			droidStateMaster.pathFindingMaxDepth = 200;
		}
		GameObject gameObject2 = GameObject.FindGameObjectWithTag("Player");
		if (gameObject2 != null)
		{
			Transform obj = gameObject.transform;
			Vector3 worldPosition = new Vector3(gameObject2.transform.position.x, gameObject.transform.position.y, gameObject2.transform.position.z);
			obj.LookAt(worldPosition);
		}
		CharacterManager.AddCharacter(gameObject);
		if (!(gameObject2 != null))
		{
			return;
		}
		LegoCharacterProps legoCharacterProps = gameObject.GetComponent(typeof(LegoCharacterProps)) as LegoCharacterProps;
		LegoCharacterProps legoCharacterProps2 = gameObject2.GetComponent(typeof(LegoCharacterProps)) as LegoCharacterProps;
		if (legoCharacterProps.team == legoCharacterProps2.team)
		{
			GameObject gameObject3 = GameObject.FindGameObjectWithTag("RoomManagers");
			if (gameObject3 != null)
			{
				NPCGroup nPCGroup = gameObject3.GetComponent(typeof(NPCGroup)) as NPCGroup;
				nPCGroup.AddFollower(gameObject);
				Debug.Log("Add a follower");
			}
			else
			{
				Debug.Log("Please add the RoomManagers prefab to the room because I cannot add a follower for the player.");
			}
			if (legoCharacterProps.team == Team.REPUBLIC)
			{
				SoundManager.PlaySound(legoCharacterProps.transform.position, SndId.SND_YES_SIR);
			}
			else
			{
				SoundManager.PlaySound(legoCharacterProps.transform.position, SndId.SND_ROGER_ROGER);
			}
		}
	}

	public void Destroy()
	{
		SoundManager.PlaySound(base.gameObject.transform.position, SndId.SND_EXPLOSION_MEDIUM);
		if (_explosionPoint == null)
		{
			GameObject original = explosion;
			Vector3 position = base.gameObject.transform.position;
			Vector3 euler = new Vector3(0f, 360f * PseudoRandom.GetNextSingle(), 0f);
			_fallingPieces = (GameObject)Object.Instantiate(original, position, Quaternion.Euler(euler));
		}
		else
		{
			GameObject original2 = explosion;
			Vector3 position2 = _explosionPoint.position;
			Vector3 euler2 = new Vector3(0f, 360f * PseudoRandom.GetNextSingle(), 0f);
			_fallingPieces = (GameObject)Object.Instantiate(original2, position2, Quaternion.Euler(euler2));
		}
		_fallingPieces.AddComponent<DebrisLifetime>();
		_accumTime = 0f;
	}
}
