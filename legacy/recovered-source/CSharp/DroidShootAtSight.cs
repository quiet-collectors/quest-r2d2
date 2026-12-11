using UnityEngine;

[ExecuteInEditMode]
public class DroidShootAtSight : MonoBehaviour, ICombatBehaviour, IState
{
	private bool enemyDetected;

	private LegoCharacterProps _lcp;

	private CharacterController _cc;

	private float _accumTime;

	private float _shootRate;

	private Transform _weaponFirePoint;

	private Transform _weaponFirePoint2;

	private DroidStateMaster _sm;

	private float _accumTimeNotDetected;

	private float _accumTimeRecoil;

	private bool _shoot;

	private GameObject _lockedEnemy;

	private bool _movingBackward;

	private bool _shouldSwitchGun;

	private bool _switchGun;

	private int _currentCap;

	public string Name => base.gameObject.name;

	public void EnterState()
	{
		if (!CombatHandler.instance.activeEnemies.Contains(base.gameObject.transform.parent.parent.gameObject))
		{
			CombatHandler.instance.activeEnemies.Add(base.gameObject.transform.parent.parent.gameObject);
		}
		_accumTime = _shootRate;
	}

	public void LeaveState()
	{
		_sm.RemoveCap(3);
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

	private void Start()
	{
		if (_sm == null)
		{
			_sm = base.gameObject.transform.parent.GetComponent(typeof(DroidStateMaster)) as DroidStateMaster;
		}
		_lcp = _sm.parentGO.GetComponent(typeof(LegoCharacterProps)) as LegoCharacterProps;
		_cc = _sm.parentGO.GetComponent(typeof(CharacterController)) as CharacterController;
		_shootRate = 1f / (float)_sm.shootsPerSecond;
		_accumTime = _shootRate;
	}

	private void Update()
	{
		if (Options.OnPause || !Application.isPlaying)
		{
			return;
		}
		_accumTime += Time.deltaTime;
		if (_shoot)
		{
			_accumTimeRecoil += Time.deltaTime;
			if (_accumTimeRecoil > 0.2f)
			{
				_sm.RemoveCap(_currentCap);
				_shoot = false;
			}
		}
		if (enemyAtShootSight(useAngleOfSight: false) == null)
		{
			if (enemyAtSight(useAngleOfSight: false) != null)
			{
				if (_sm.debugIA)
				{
					_sm.Notify("COMBAT", "Change to PERSUIT. Enemy out of shoot distance.");
				}
				_sm.ChangeState("Persuit");
			}
			else
			{
				_accumTimeNotDetected += Time.deltaTime;
				if (_accumTimeNotDetected > _sm.outOfSightTimeout)
				{
					enemyDetected = false;
					if (_sm.debugIA)
					{
						_sm.Notify("COMBAT", $"Change to BACKTOPATROL. Enemy out of sight for about {_sm.outOfSightTimeout}.");
					}
					_sm.ChangeState("BackToPatrol");
				}
			}
		}
		else
		{
			_accumTimeNotDetected = 0f;
			enemyDetected = true;
			if (!_sm.stayInPlace && ((distanceToEnemy() < _sm.radiusOfKeepDistance && !_movingBackward) || (distanceToEnemy() < _sm.radiusOfKeepDistance * 1.1f && _movingBackward)))
			{
				if (canMoveBackward())
				{
					_movingBackward = true;
					_sm.RemoveCap(_currentCap);
					_sm.AddCap(7);
					_cc.SimpleMove(_sm.parentGO.transform.forward * -1f * _sm.backwardSpeed);
				}
				else
				{
					_sm.RemoveCap(7);
					_movingBackward = false;
				}
			}
			else
			{
				_sm.RemoveCap(7);
				_movingBackward = false;
			}
		}
		_cc.SimpleMove(Vector3.zero);
	}

	private void LateUpdate()
	{
		if (!Options.OnPause)
		{
			if (_sm == null)
			{
				_sm = base.gameObject.transform.parent.GetComponent(typeof(DroidStateMaster)) as DroidStateMaster;
			}
			if (_sm.drawGuideLines)
			{
				CharacterSight.DrawCone(_sm.parentGO, _sm.radiusOfShootSight, _sm.angleOfShootSight, (!enemyDetected) ? Color.cyan : Color.red);
			}
		}
	}

	private GameObject enemyAtShootSight(bool useAngleOfSight)
	{
		GameObject[] enemyList = CharacterManager.GetEnemyList(_lcp.team);
		if (enemyList != null)
		{
			for (int i = 0; i < enemyList.Length; i++)
			{
				GameObject gameObject = CharacterSight.IsEnemyAtSight(_sm.parentGO, enemyList[i], _sm.radiusOfShootSight, (!useAngleOfSight) ? 360f : _sm.angleOfShootSight, drawGuideLines: true);
				if (gameObject != null)
				{
					_sm.parentGO.transform.LookAt(gameObject.transform.position);
					Transform obj = _sm.parentGO.transform;
					Vector3 eulerAngles = new Vector3(0f, _sm.parentGO.transform.eulerAngles.y, 0f);
					obj.eulerAngles = eulerAngles;
					_lockedEnemy = gameObject;
					shootAtEnemy(gameObject);
					return gameObject;
				}
			}
		}
		return null;
	}

	private void shootAtEnemy(GameObject go)
	{
		if (!(_accumTime >= _shootRate))
		{
			return;
		}
		if (_weaponFirePoint == null)
		{
			BattleDroid battleDroid = _sm.parentGO.GetComponent(typeof(BattleDroid)) as BattleDroid;
			_weaponFirePoint = battleDroid.GetWeaponFirePoint();
			if (battleDroid.weaponType == WeaponType.HANDGUN)
			{
				_weaponFirePoint2 = battleDroid.GetWeaponFirePoint2();
				_shouldSwitchGun = true;
			}
		}
		_sm.RemoveCap(7);
		Transform transform;
		if (_shouldSwitchGun)
		{
			transform = ((!_switchGun) ? _weaponFirePoint2 : _weaponFirePoint);
			_currentCap = ((!_switchGun) ? 8 : 3);
			_switchGun = !_switchGun;
		}
		else
		{
			transform = _weaponFirePoint;
			_currentCap = 3;
		}
		BulletManager.Shoot(_lcp.team, transform, go.transform.position, _sm.weaponDamage, _sm.parentGO.transform);
		_sm.AddCap(_currentCap);
		_accumTimeRecoil = 0f;
		_shoot = true;
		if (_sm.npcType == DroidStateMaster.NPCType.Droid)
		{
			SoundManager.PlaySound(_sm.parentGO.transform.position, SndId.SND_LASER_FIRE);
		}
		else
		{
			SoundManager.PlaySound(_sm.parentGO.transform.position, SndId.SND_TROOPER_FIRE);
		}
		_accumTime %= _shootRate;
	}

	private GameObject enemyAtSight(bool useAngleOfSight)
	{
		GameObject[] enemyList = CharacterManager.GetEnemyList(_lcp.team);
		if (enemyList != null)
		{
			for (int i = 0; i < enemyList.Length; i++)
			{
				GameObject gameObject = CharacterSight.IsEnemyAtSight(_sm.parentGO, enemyList[i], _sm.radiusOfSight, (!useAngleOfSight) ? 360f : _sm.angleOfSight, drawGuideLines: true);
				if (gameObject != null)
				{
					return gameObject;
				}
			}
		}
		return null;
	}

	private float distanceToEnemy()
	{
		if (_lockedEnemy != null)
		{
			return Vector3Util.DistanceXZ(_lockedEnemy.transform.position, _sm.parentGO.transform.position);
		}
		return float.MaxValue;
	}

	private bool canMoveBackward()
	{
		float num = 1f;
		float num2 = 2f;
		Vector3 vector = _sm.parentGO.transform.position + _sm.parentGO.transform.forward * -1f * num;
		Vector3 vector2 = new Vector3(0f, -1f, 0f);
		Debug.DrawLine(_sm.parentGO.transform.position, vector, Color.red);
		Debug.DrawLine(vector, vector + vector2 * num2, Color.red);
		if (Physics.Raycast(_sm.parentGO.transform.position, _sm.parentGO.transform.forward * -1f, out var hitInfo, num))
		{
			return false;
		}
		if (Physics.Raycast(vector, vector2, out hitInfo, num2, 1048576))
		{
			return true;
		}
		return false;
	}
}
