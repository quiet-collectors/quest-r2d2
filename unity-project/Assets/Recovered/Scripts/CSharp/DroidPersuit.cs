using UnityEngine;

public class DroidPersuit : MonoBehaviour, IState
{
	private DroidStateMaster _sm;

	private Vector3[] _path;

	private Vector3 _movingToPoint;

	private int _curNode;

	private CharacterController _cc;

	private LegoCharacterProps _lcp;

	private GameObject _lockedEnemy;

	private Vector3 _translationDir;

	private float _accumTimeEvading;

	private bool _evading;

	private Vector3 _prevPosition;

	private int _samePositionCounter;

	private float prevDistance = float.MaxValue;

	public string Name => base.gameObject.name;

	private void Start()
	{
		_cc = _sm.parentGO.GetComponent(typeof(CharacterController)) as CharacterController;
		_lcp = _sm.parentGO.GetComponent(typeof(LegoCharacterProps)) as LegoCharacterProps;
	}

	public void EnterState()
	{
		if (_lcp == null)
		{
			_lcp = _sm.parentGO.GetComponent(typeof(LegoCharacterProps)) as LegoCharacterProps;
		}
		_lockedEnemy = _sm.GetClosestEnemy();
		_evading = false;
		if (_lockedEnemy != null)
		{
			findPath();
		}
		_samePositionCounter = 0;
	}

	public void LeaveState()
	{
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
		if (Options.OnPause)
		{
			return;
		}
		if (enemyAtShootDistance() != null)
		{
			if (_sm.debugIA)
			{
				_sm.Notify("PERSUIT", "Change to COMBAT. Enemy at shoot distance.");
			}
			_sm.ChangeState("Combat");
		}
		if (!_sm.stayInPlace)
		{
			if (_path == null)
			{
				if (_lockedEnemy == null)
				{
					_lockedEnemy = _sm.GetClosestEnemy();
				}
				if (_lockedEnemy == null || !findPath())
				{
					if (_sm.debugIA)
					{
						_sm.Notify("PERSUIT", "Change to IDLE. Cannot find a path to the locked enemy.");
					}
					_sm.ChangeState("Idle");
				}
			}
			else if (_evading)
			{
				_accumTimeEvading += Time.deltaTime;
				if (_accumTimeEvading > 0.6f)
				{
					_evading = false;
					if (_lockedEnemy == null)
					{
						_lockedEnemy = _sm.GetClosestEnemy();
					}
					if (_lockedEnemy == null || !findPath())
					{
						if (_sm.debugIA)
						{
							_sm.Notify("PERSUIT", "Change to IDLE. Cannot find a path to the locked enemy.");
						}
						_sm.ChangeState("Idle");
					}
				}
				else
				{
					if (_sm.CanMove(_sm.parentGO.transform.position, _translationDir, 1f))
					{
						_cc.SimpleMove(_translationDir * _sm.persuitSpeed);
					}
					else
					{
						_evading = true;
						_accumTimeEvading = 0f;
						_translationDir *= PseudoRandom.GetNextSingle();
						_translationDir.Normalize();
						_cc.SimpleMove(_translationDir * _sm.persuitSpeed);
					}
					lockAvoider();
				}
			}
			else if (isCurrentNodeReached())
			{
				_curNode++;
				if (_curNode < _path.Length)
				{
					_movingToPoint = _path[_curNode];
					_translationDir = _movingToPoint - _sm.parentGO.transform.position;
					_translationDir.Normalize();
					_sm.parentGO.transform.LookAt(_movingToPoint);
					Transform obj = _sm.parentGO.transform;
					Vector3 eulerAngles = new Vector3(0f, _sm.parentGO.transform.eulerAngles.y, 0f);
					obj.eulerAngles = eulerAngles;
					return;
				}
				if (_lockedEnemy == null)
				{
					_lockedEnemy = _sm.GetClosestEnemy();
				}
				if (findPath())
				{
					return;
				}
				if (_sm.patrolWayPath != null)
				{
					if (_sm.debugIA)
					{
						_sm.Notify("PERSUIT", "Change to BACKTOPATROL. Enemy out of sight, return to patrol path.");
					}
					_sm.ChangeState("BackToPatrol");
				}
				else
				{
					if (_sm.debugIA)
					{
						_sm.Notify("PERSUIT", "Change to IDLE. Enemy out of sight, no patrol path so go to IDLE.");
					}
					_sm.ChangeState("Idle");
				}
			}
			else
			{
				if (_sm.CanMove(_sm.parentGO.transform.position, _translationDir, 1f))
				{
					_cc.SimpleMove(_translationDir * _sm.persuitSpeed);
				}
				else
				{
					_evading = true;
					_accumTimeEvading = 0f;
					_translationDir *= PseudoRandom.GetNextSingle();
					_translationDir.Normalize();
					_cc.SimpleMove(_translationDir * _sm.persuitSpeed);
				}
				lockAvoider();
			}
		}
		else if (_lockedEnemy != null)
		{
			_sm.parentGO.transform.LookAt(_lockedEnemy.transform.position);
			Transform obj2 = _sm.parentGO.transform;
			Vector3 eulerAngles2 = new Vector3(0f, _sm.parentGO.transform.eulerAngles.y, 0f);
			obj2.eulerAngles = eulerAngles2;
		}
	}

	private void lockAvoider()
	{
		if (Vector3.Distance(_prevPosition, _sm.parentGO.transform.position) < 0.01f)
		{
			_samePositionCounter++;
			if (_samePositionCounter > 60)
			{
				Debug.Log("Droid: Mmmm, locked for a while. Look for other path.");
				if (_lockedEnemy == null)
				{
					_lockedEnemy = _sm.GetClosestEnemy();
				}
				if (!findPath())
				{
					if (_sm.debugIA)
					{
						_sm.Notify("PERSUIT", "Change to IDLE. Cannot find a path to the locked enemy.");
					}
					_sm.ChangeState("Idle");
				}
			}
		}
		_prevPosition = _sm.parentGO.transform.position;
	}

	private bool isCurrentNodeReached()
	{
		float num = Vector3Util.DistanceXZ(_sm.parentGO.transform.position, _movingToPoint);
		if (num > prevDistance)
		{
			_translationDir = _movingToPoint - _sm.parentGO.transform.position;
			_translationDir.Normalize();
			_sm.parentGO.transform.LookAt(_movingToPoint);
			Transform obj = _sm.parentGO.transform;
			Vector3 eulerAngles = new Vector3(0f, _sm.parentGO.transform.eulerAngles.y, 0f);
			obj.eulerAngles = eulerAngles;
		}
		prevDistance = num;
		return num < 0.1f;
	}

	private GameObject enemyAtShootDistance()
	{
		GameObject[] enemyList = CharacterManager.GetEnemyList(_lcp.team);
		if (enemyList != null)
		{
			for (int i = 0; i < enemyList.Length; i++)
			{
				_lockedEnemy = CharacterSight.IsEnemyAtSight(_sm.parentGO, enemyList[i], _sm.radiusOfShootSight * 0.8f, _sm.angleOfShootSight, drawGuideLines: true);
				if (_lockedEnemy != null)
				{
					return _lockedEnemy;
				}
			}
		}
		return null;
	}

	private bool findPath()
	{
		if (_lockedEnemy != null)
		{
			_path = DroidBrainMaster.ResolvePath(_sm.parentGO.transform.position, _lockedEnemy.transform.position, _sm.pathFindingMaxDepth);
			if (_path == null)
			{
				return false;
			}
			_curNode = 0;
			_movingToPoint = _path[_curNode];
			_translationDir = _movingToPoint - _sm.parentGO.transform.position;
			_translationDir.Normalize();
			_samePositionCounter = 0;
			_prevPosition = _sm.parentGO.transform.position;
			return true;
		}
		return false;
	}

	public bool IsAPathToEnemy()
	{
		if (_lockedEnemy == null)
		{
			_lockedEnemy = _sm.GetClosestEnemy();
			if (_lockedEnemy == null)
			{
				return false;
			}
		}
		return DroidBrainMaster.ResolvePath(_sm.parentGO.transform.position, _lockedEnemy.transform.position, _sm.pathFindingMaxDepth) != null;
	}
}
