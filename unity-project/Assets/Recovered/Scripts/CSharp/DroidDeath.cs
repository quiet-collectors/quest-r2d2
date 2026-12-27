using UnityEngine;

public class DroidDeath : MonoBehaviour, IState
{
	private float _accumTime;

	private float _accumTimeDeadFlashing;

	private float _accumTimeFallback;

	private DroidStateMaster _sm;

	private bool _isDead;

	private bool _isDeadAndHidded;

	private CharacterController _cc;

	private Projector _shadowProjector;

	private int _fall;

	public string Name => base.gameObject.name;

	public void EnterState()
	{
		_accumTime = 0f;
		_accumTimeDeadFlashing = 0f;
		_sm.RemoveAllCaps();
		_sm.AddCap(2);
		_cc = _sm.parentGO.transform.GetComponentInChildren(typeof(CharacterController)) as CharacterController;
		if (_sm.npcType == DroidStateMaster.NPCType.Droid)
		{
			SoundManager.PlaySound(_sm.parentGO.transform.position, SndId.SND_FALL_DROID);
		}
		else
		{
			SoundManager.PlaySound(_sm.parentGO.transform.position, SndId.SND_FALL_TROOPER);
		}
		if (_sm.debugIA)
		{
			_sm.Notify("DEATH", "");
		}
		_isDead = false;
		_isDeadAndHidded = false;
		if (_sm.droidInPieces == null || PseudoRandom.GetNextSingle() < 1f - _sm.dieInPiecesProb)
		{
			_sm.fallInPieces = false;
		}
		if (_sm.droidInPieces != null && CheatMaster.instance.HasCheatEnabled("MEGAFORCE"))
		{
			_sm.fallInPieces = true;
		}
		if (_sm.fallInPieces)
		{
			_sm.droidSkinned.SetActiveRecursively(state: false);
			_cc.radius = 0f;
			_cc.detectCollisions = false;
			_sm.droidInPieces.SetActiveRecursively(state: true);
			fallInPieces();
		}
		_shadowProjector = _sm.parentGO.GetComponentInChildren(typeof(Projector)) as Projector;
		if (PlayerStateMaster.instance.team != _sm.GetTeam())
		{
			switch (_sm.droidType)
			{
			case DroidStateMaster.DroidType.Simple:
				ScoreManager.AddBasicEnemy();
				break;
			case DroidStateMaster.DroidType.Blue:
				ScoreManager.AddBlueEnemy();
				break;
			case DroidStateMaster.DroidType.Red:
				ScoreManager.AddRedEnemy();
				break;
			case DroidStateMaster.DroidType.Super:
				ScoreManager.AddSuperEnemy();
				break;
			}
			Object.Instantiate(_sm.blueDiamond, _sm.parentGO.transform.position, Quaternion.identity);
		}
	}

	public void LeaveState()
	{
	}

	private void fallInPieces()
	{
		float num = _sm.maxFallInPiecesForce;
		if (CheatMaster.instance.HasCheatEnabled("MEGAFORCE"))
		{
			num = _sm.maxFallInPiecesForce * 3f;
		}
		Component[] componentsInChildren = _sm.droidInPieces.GetComponentsInChildren(typeof(Rigidbody));
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Rigidbody rigidbody = (Rigidbody)componentsInChildren[i];
			Vector3 force = new Vector3(_sm.parentGO.transform.forward.x * -1f * num * PseudoRandom.GetNextSingle(), 0.5f * _sm.maxFallInPiecesForce * PseudoRandom.GetNextSingle(), _sm.parentGO.transform.forward.y * -1f * num * PseudoRandom.GetNextSingle());
			rigidbody.AddForce(force);
			Vector3 torque = new Vector3(PseudoRandom.GetNextSingle(), PseudoRandom.GetNextSingle(), PseudoRandom.GetNextSingle());
			rigidbody.AddTorque(torque);
		}
	}

	public void SetActive(bool active)
	{
		base.gameObject.active = active;
	}

	public void SetStateManager(StateMaster sm)
	{
		_sm = sm as DroidStateMaster;
	}

	public void HeavyUpdate()
	{
	}

	private void Update()
	{
		if (Options.OnPause || _isDeadAndHidded)
		{
			return;
		}
		_accumTime += Time.deltaTime;
		_accumTimeDeadFlashing += Time.deltaTime;
		if (_isDead)
		{
			if (_accumTime > 1f && _accumTime < 2.5f)
			{
				if (_accumTimeDeadFlashing > 0.02f)
				{
					Component[] componentsInChildren = _sm.parentGO.GetComponentsInChildren(typeof(Renderer));
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						Renderer renderer = componentsInChildren[i] as Renderer;
						renderer.enabled = !renderer.enabled;
					}
					if (_shadowProjector != null)
					{
						_shadowProjector.enabled = !_shadowProjector.enabled;
					}
					_accumTimeDeadFlashing = 0f;
				}
			}
			else
			{
				_isDeadAndHidded = true;
				_sm.parentGO.SetActiveRecursively(state: false);
			}
			if (!isFloorUnderMyFeet())
			{
				_cc.SimpleMove(Vector3.zero);
			}
			return;
		}
		if (_accumTime > 1f)
		{
			if (CombatHandler.instance.activeEnemies.Contains(_sm.parentGO))
			{
				CombatHandler.instance.activeEnemies.Remove(_sm.parentGO);
			}
			_isDead = true;
			if (!_sm.fallInPieces)
			{
				_cc.height = 0.001f;
				CharacterController cc = _cc;
				Vector3 center = new Vector3(_cc.center.x, -100f, _cc.center.z);
				cc.center = center;
				_cc.detectCollisions = false;
			}
		}
		if (!_sm.fallInPieces)
		{
			_accumTimeFallback += Time.deltaTime;
			if (_accumTimeFallback < _sm.fallBackTImeAtDeath)
			{
				fallback(_accumTimeFallback / _sm.fallBackTImeAtDeath);
			}
			else if (!isFloorUnderMyFeet())
			{
				_cc.SimpleMove(Vector3.zero);
			}
		}
	}

	private void fallback(float t)
	{
		GameObject closestEnemy = _sm.GetClosestEnemy();
		if (!(closestEnemy == null))
		{
			Vector3 vector = _sm.parentGO.transform.position - closestEnemy.transform.position;
			vector = new Vector3(vector.x, 0f, vector.z);
			vector.Normalize();
			_cc.SimpleMove(vector * 5f * (_sm.fallBackTImeAtDeath - t));
		}
	}

	private bool isFloorUnderMyFeet()
	{
		float distance = 2f;
		RaycastHit hitInfo;
		return Physics.Raycast(direction: new Vector3(0f, -1f, 0f), origin: _sm.parentGO.transform.position, hitInfo: out hitInfo, maxDistance: distance, layerMask: 1048576);
	}
}
