using UnityEngine;

public class DroidBackToPatrol : MonoBehaviour, IState
{
	private CharacterController _cc;

	private DroidStateMaster _sm;

	private Vector3[] _path;

	private DroidPtrlBasic _dpb;

	private LegoCharacterProps _lcp;

	private Vector3 _movingToPoint;

	private Vector3 _translationDir;

	private int _curNode;

	private float prevDistance = float.MaxValue;

	public string Name => base.gameObject.name;

	public void EnterState()
	{
		Component[] componentsInChildren = _sm.parentGO.GetComponentsInChildren(typeof(DroidPtrlBasic), includeInactive: true);
		if (componentsInChildren != null)
		{
			_dpb = componentsInChildren[0] as DroidPtrlBasic;
		}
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

	private void Start()
	{
		if (!(_sm == null))
		{
			_cc = _sm.parentGO.GetComponent(typeof(CharacterController)) as CharacterController;
			_lcp = _sm.parentGO.GetComponent(typeof(LegoCharacterProps)) as LegoCharacterProps;
		}
	}

	private void Update()
	{
		if (Options.OnPause)
		{
			return;
		}
		enemyAtSight();
		if (_path == null)
		{
			if (_sm.debugIA)
			{
				_sm.Notify("BACKTOPATROL", "Change to PATROL. Cannot find path to waypoint (@ Update)");
			}
			_sm.ChangeState("Patrol");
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
			else
			{
				_cc.SimpleMove(Vector3.zero);
				if (_sm.debugIA)
				{
					_sm.Notify("BACKTOPATROL", "Change to PATROL. Waypoint reached");
				}
				_sm.ChangeState("Patrol");
			}
		}
		else if (_sm.CanMove(_sm.parentGO.transform.position, _translationDir))
		{
			_cc.SimpleMove(_translationDir * _sm.backToPatrolSpeed);
		}
		else
		{
			_cc.SimpleMove(Vector3.zero);
		}
	}

	private void findPath()
	{
		if (!_dpb.GetNextPatrolPoint(out var pos))
		{
			return;
		}
		_path = DroidBrainMaster.ResolvePath(_sm.parentGO.transform.position, pos, _sm.pathFindingMaxDepth);
		if (_path == null)
		{
			if (_sm.debugIA)
			{
				_sm.Notify("BACKTOPATROL", "Change to PATROL. Cannot find path to waypoint (@ findPath).");
			}
			_sm.ChangeState("Patrol");
		}
		else
		{
			_curNode = 0;
			_movingToPoint = _path[_curNode];
			_translationDir = _movingToPoint - _sm.parentGO.transform.position;
			_translationDir.Normalize();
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

	private GameObject enemyAtSight()
	{
		GameObject[] enemyList = CharacterManager.GetEnemyList(_lcp.team);
		if (enemyList != null)
		{
			for (int i = 0; i < enemyList.Length; i++)
			{
				GameObject gameObject = CharacterSight.IsEnemyAtSight(_sm.parentGO, enemyList[i], _sm.radiusOfShootSight, _sm.angleOfShootSight, drawGuideLines: true);
				if (gameObject != null)
				{
					if (_sm.debugIA)
					{
						_sm.Notify("BACKTOPATROL", "Change to COMBAT. Enemy at sight.");
					}
					_sm.ChangeState("Combat");
				}
			}
		}
		return null;
	}
}
