using UnityEngine;

[ExecuteInEditMode]
public class DroidPtrlBasic : MonoBehaviour, IPatrolBehaviour, IState
{
	private CharacterController _cc;

	private bool enemyDetected;

	private LegoCharacterProps _lcp;

	private DroidStateMaster _sm;

	private DroidPersuit _dp;

	private DroidFollower _df;

	private float _accumTimeToIdle;

	private float _timeToIdle = 1f;

	private int _nodeCount;

	public string Name => base.gameObject.name;

	public void EnterState()
	{
		if (_cc == null)
		{
			_cc = _sm.parentGO.GetComponent(typeof(CharacterController)) as CharacterController;
		}
		if (_lcp == null)
		{
			_lcp = _sm.parentGO.GetComponent(typeof(LegoCharacterProps)) as LegoCharacterProps;
		}
		_accumTimeToIdle = 0f;
		_timeToIdle = PseudoRandom.GetNextInt(5, 30);
		if (_sm.patrolWayPath != null)
		{
			_sm.patrolWayPath.gameObject.active = true;
			Component[] componentsInChildren = _sm.patrolWayPath.GetComponentsInChildren(typeof(WayPathNode));
			if (componentsInChildren != null)
			{
				_nodeCount = componentsInChildren.Length;
			}
		}
		if (CombatHandler.instance != null && CombatHandler.instance.activeEnemies.Contains(base.gameObject.transform.parent.parent.gameObject))
		{
			CombatHandler.instance.activeEnemies.Remove(base.gameObject.transform.parent.parent.gameObject);
		}
	}

	public void LeaveState()
	{
		if (_sm.patrolWayPath != null)
		{
			if (_sm.patrolWayPath.IsPlaying())
			{
				_sm.patrolWayPath.Pause();
			}
			_sm.patrolWayPath.gameObject.active = false;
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

	private void Start()
	{
		if (_cc == null)
		{
			_cc = _sm.parentGO.GetComponent(typeof(CharacterController)) as CharacterController;
		}
		if (_lcp == null)
		{
			_lcp = _sm.parentGO.GetComponent(typeof(LegoCharacterProps)) as LegoCharacterProps;
		}
		Component[] componentsInChildren = base.gameObject.transform.parent.GetComponentsInChildren(typeof(DroidPersuit), includeInactive: true);
		if (componentsInChildren != null)
		{
			_dp = componentsInChildren[0] as DroidPersuit;
		}
		componentsInChildren = base.gameObject.transform.parent.GetComponentsInChildren(typeof(DroidFollower), includeInactive: true);
		if (componentsInChildren != null)
		{
			_df = componentsInChildren[0] as DroidFollower;
		}
	}

	private void Update()
	{
		if (Options.OnPause || !_sm.ShouldThink() || !Application.isPlaying)
		{
			return;
		}
		if (enemyInListenRadius() != null || enemyAtSight() != null || _sm.alwaysSeeThePlayer)
		{
			if (_dp.IsAPathToEnemy())
			{
				if (_sm.debugIA)
				{
					_sm.Notify("PATROL", "Change to PERSUIT. Enemy at sight.");
				}
				_sm.ChangeState("Persuit");
				if (_sm.GetTeam() == Team.SEPARATIST)
				{
					float num = Random.Range(0, 9);
					if (num > 7f)
					{
						SoundManager.PlaySound(_sm.parentGO.transform.position, SndId.SND_UH_OH);
					}
				}
			}
			else
			{
				GameObject closestEnemy = _sm.GetClosestEnemy();
				if (closestEnemy != null)
				{
					_sm.parentGO.transform.LookAt(closestEnemy.transform.position);
					Transform obj = _sm.parentGO.transform;
					Vector3 eulerAngles = new Vector3(0f, _sm.parentGO.transform.eulerAngles.y, 0f);
					obj.eulerAngles = eulerAngles;
				}
				if (enemyAtShootDistance() != null)
				{
					if (_sm.debugIA)
					{
						_sm.Notify("PATROL", "Change to COMBAT. Enemy at shoot distance.");
					}
					_sm.ChangeState("Combat");
				}
			}
		}
		else if (_df.IsAPathToFriend())
		{
			if (_sm.debugIA)
			{
				_sm.Notify("PATROL", "Change to FOLLOW_LEADER. There is a path to a friend.");
			}
			_sm.ChangeState("FollowFriend");
		}
		_accumTimeToIdle += Time.deltaTime;
		if (_accumTimeToIdle > _timeToIdle)
		{
			_accumTimeToIdle = 0f;
			if (_sm.debugIA)
			{
				_sm.Notify("PATROL", "Change to IDLE. TimeCounter.");
			}
			_sm.ChangeState("Idle");
		}
		if (_nodeCount > 1)
		{
			patrol();
		}
		else
		{
			_cc.SimpleMove(Vector3.zero);
		}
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
				CharacterSight.DrawCone(_sm.parentGO, _sm.radiusOfSight, _sm.angleOfSight, (!enemyDetected) ? Color.green : Color.red);
			}
		}
	}

	private GameObject enemyAtSight()
	{
		GameObject[] enemyList = CharacterManager.GetEnemyList(_lcp.team);
		if (enemyList != null)
		{
			for (int i = 0; i < enemyList.Length; i++)
			{
				GameObject gameObject = CharacterSight.IsEnemyAtSight(_sm.parentGO, enemyList[i], _sm.radiusOfSight, _sm.angleOfSight, drawGuideLines: true);
				if (gameObject != null)
				{
					return gameObject;
				}
			}
		}
		return null;
	}

	private GameObject enemyInListenRadius()
	{
		GameObject[] enemyList = CharacterManager.GetEnemyList(_lcp.team);
		if (enemyList != null)
		{
			for (int i = 0; i < enemyList.Length; i++)
			{
				if (Vector3Util.DistanceXZ(_sm.parentGO.transform.position, enemyList[i].transform.position) < _sm.radiusOfListening)
				{
					return enemyList[i];
				}
			}
		}
		return null;
	}

	private GameObject enemyAtShootDistance()
	{
		GameObject[] enemyList = CharacterManager.GetEnemyList(_lcp.team);
		if (enemyList != null)
		{
			for (int i = 0; i < enemyList.Length; i++)
			{
				GameObject gameObject = CharacterSight.IsEnemyAtSight(_sm.parentGO, enemyList[i], _sm.radiusOfShootSight, _sm.angleOfShootSight, drawGuideLines: true);
				if (gameObject != null)
				{
					return gameObject;
				}
			}
		}
		return null;
	}

	private void patrol()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (_sm.patrolWayPath != null)
		{
			if (!_sm.patrolWayPath.IsPlaying() && _sm.patrolWayPath.gameObject.active)
			{
				if (_sm.patrolWayPath.IsPaused())
				{
					_sm.patrolWayPath.Resume();
				}
				else
				{
					_sm.patrolWayPath.Play(_sm.parentGO, walkToFirstNode: true, _sm.patrolSpeed);
				}
			}
		}
		else
		{
			_cc.SimpleMove(Vector3.zero);
		}
	}

	public bool GetNextPatrolPoint(out Vector3 pos)
	{
		if (_sm.patrolWayPath != null)
		{
			pos = _sm.patrolWayPath.GetNextWayPointPos();
			return true;
		}
		pos = Vector3.zero;
		return false;
	}
}
