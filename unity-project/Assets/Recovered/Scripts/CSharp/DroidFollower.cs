using UnityEngine;

public class DroidFollower : MonoBehaviour, IState
{
	private LegoCharacterProps _lcp;

	private DroidStateMaster _sm;

	private Vector3[] _path;

	private Vector3 _movingToPoint;

	private int _curNode;

	private CharacterController _cc;

	private Vector3 _lockedFriendPos;

	private Vector3 _translationDir;

	private float _accumTime;

	private float _accumTimeEvading;

	private bool _evading;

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
		_lockedFriendPos = _sm.GetPositionInFormation();
		findPath();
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
				_sm.Notify("FOLLOW_LEADER", "Change to COMBAT. Enemy at shoot distance.");
			}
			_sm.ChangeState("Combat");
		}
		if (!_sm.stayInPlace)
		{
			_accumTime += Time.deltaTime;
			if (_sm.recalculatePathPeriod != 0f && _accumTime > _sm.recalculatePathPeriod)
			{
				_path = null;
			}
			if (_path == null)
			{
				if (!findPath())
				{
					if (_sm.debugIA)
					{
						_sm.Notify("FOLLOW_LEADER", "Change to IDLE. There is not path to friend.");
					}
					_sm.ChangeState("Idle");
				}
			}
			else if (_evading)
			{
				_accumTimeEvading += Time.deltaTime;
				if (_accumTimeEvading > 0.5f)
				{
					_evading = false;
					if (!findPath())
					{
						if (_sm.debugIA)
						{
							_sm.Notify("FOLLOW_LEADER", "Change to IDLE. Cannot find a path to the leader.");
						}
						_sm.ChangeState("Idle");
					}
				}
				else if (_sm.CanMove(_sm.parentGO.transform.position, _translationDir, 1f))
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
				}
				else if ((double)Vector3Util.DistanceXZ(_sm.parentGO.transform.position, _sm.GetPositionInFormation()) <= 1.5)
				{
					if (_sm.debugIA)
					{
						_sm.Notify("FOLLOW_LEADER", "Change to IDLE. GOAL reached.");
					}
					_sm.ChangeState("Idle");
				}
				else if (!findPath())
				{
					if (_sm.debugIA)
					{
						_sm.Notify("FOLLOW_LEADER", "Change to IDLE. There is not path to friend.");
					}
					_sm.ChangeState("Idle");
				}
			}
			else if (_sm.CanMove(_sm.parentGO.transform.position, _translationDir))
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
		}
		else if (_lockedFriendPos != Vector3.zero)
		{
			_sm.parentGO.transform.LookAt(_lockedFriendPos);
			Transform obj2 = _sm.parentGO.transform;
			Vector3 eulerAngles2 = new Vector3(0f, _sm.parentGO.transform.eulerAngles.y, 0f);
			obj2.eulerAngles = eulerAngles2;
		}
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

	private bool findPath()
	{
		_lockedFriendPos = _sm.GetPositionInFormation();
		if (_lockedFriendPos != Vector3.zero)
		{
			_path = DroidBrainMaster.ResolvePath(_sm.parentGO.transform.position, _lockedFriendPos, _sm.pathFindingMaxDepth);
			if (_path == null)
			{
				return false;
			}
			_accumTime = 0f;
			prevDistance = 0f;
			_curNode = 0;
			_movingToPoint = _path[_curNode];
			_translationDir = _movingToPoint - _sm.parentGO.transform.position;
			_translationDir.Normalize();
			return true;
		}
		return false;
	}

	public bool IsAPathToFriend()
	{
		_lockedFriendPos = _sm.GetPositionInFormation();
		if (_lockedFriendPos == Vector3.zero)
		{
			return false;
		}
		return DroidBrainMaster.ResolvePath(_sm.parentGO.transform.position, _lockedFriendPos, _sm.pathFindingMaxDepth) != null;
	}

	private GameObject enemyAtShootDistance()
	{
		GameObject[] enemyList = CharacterManager.GetEnemyList(_lcp.team);
		if (enemyList != null)
		{
			for (int i = 0; i < enemyList.Length; i++)
			{
				GameObject gameObject = CharacterSight.IsEnemyAtSight(_sm.parentGO, enemyList[i], _sm.radiusOfShootSight * 0.8f, _sm.angleOfShootSight, drawGuideLines: true);
				if (gameObject != null)
				{
					return gameObject;
				}
			}
		}
		return null;
	}
}
