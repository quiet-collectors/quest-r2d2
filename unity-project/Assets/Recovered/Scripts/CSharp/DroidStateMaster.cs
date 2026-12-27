using UnityEngine;

[ExecuteInEditMode]
public class DroidStateMaster : StateMaster
{
	public enum NPCType
	{
		Droid,
		Trooper
	}

	public enum DroidType
	{
		Simple,
		Blue,
		Red,
		Super
	}

	public const string PATROL = "Patrol";

	public const string COMBAT = "Combat";

	public const string HITTED = "Hitted";

	public const string DEATH = "Death";

	public const string PERSUIT = "Persuit";

	public const string BACKTOPATROL = "BackToPatrol";

	public const string IDLE = "Idle";

	public const string STUNNED = "Stunned";

	public const string FOLLOW_FRIEND = "FollowFriend";

	public string DEFAULT = "Idle";

	public float backToPatrolSpeed = 2f;

	public float patrolSpeed = 2f;

	public float persuitSpeed = 3.5f;

	public float backwardSpeed = 1.5f;

	public float radiusOfListening = 2f;

	public float radiusOfKeepDistance = 2f;

	public float radiusOfShootSight = 5f;

	public float radiusOfSight = 9f;

	public float angleOfShootSight = 140f;

	public float angleOfSight = 175f;

	public bool alwaysSeeThePlayer;

	public bool stayInPlace;

	public int shootsPerSecond = 1;

	public float weaponDamage = 15f;

	public WayPath patrolWayPath;

	public float fallBackTimeAtHit = 0.25f;

	public float fallBackTImeAtDeath = 0.8f;

	public float outOfSightTimeout = 2f;

	public float hittedTime = 1f;

	public bool drawGuideLines = true;

	public NPCType npcType;

	public DroidType droidType;

	public float recalculatePathPeriod;

	public float dontThinkIfDistanceToPlayerGreaterThan = 35f;

	public bool debugIA;

	public Material materialToUseInDeath;

	public float hitSparksLifeTime = 2f;

	public bool fallInPieces;

	public float maxFallInPiecesForce = 300f;

	public float dieInPiecesProb = 0.3f;

	public GameObject droidSkinned;

	public GameObject droidInPieces;

	public int pathFindingMaxDepth = 100;

	public GameObject blueDiamond;

	private ActionMatcher _am;

	private LegoCharacterProps _lcp;

	private NPCGroup _squadGroup;

	private int _squadMemberNum;

	private GameObject _parentGO;

	private StateMachineDebugger _stateMachineDbg;

	private GameObject _player;

	public ActionMatcher ActionMatcher => _am;

	public GameObject parentGO => _parentGO;

	private new void Awake()
	{
		base.Awake();
		_parentGO = base.gameObject.transform.parent.gameObject;
	}

	private new void Start()
	{
		base.Start();
		ChangeState(DEFAULT);
		_am = base.gameObject.transform.parent.GetComponent(typeof(ActionMatcher)) as ActionMatcher;
		_lcp = base.gameObject.transform.parent.GetComponent(typeof(LegoCharacterProps)) as LegoCharacterProps;
		_stateMachineDbg = base.gameObject.GetComponent(typeof(StateMachineDebugger)) as StateMachineDebugger;
		if (_stateMachineDbg != null)
		{
			_stateMachineDbg.SetTransform(base.gameObject.transform.parent.transform);
		}
		_player = GameObject.FindGameObjectWithTag("Player");
		if (droidInPieces != null)
		{
			droidInPieces.SetActiveRecursively(state: false);
		}
	}

	private void Update()
	{
		if (_player == null)
		{
			_player = GameObject.FindGameObjectWithTag("Player");
		}
		ShouldThink();
	}

	public bool Hit(GameObject from, float damage, bool stun)
	{
		if (string.Compare(GetState(), "Stunned") == 0)
		{
			return false;
		}
		if (stun)
		{
			if (debugIA)
			{
				Notify("Not STUNNED", "Change to STUNNED. Hitted using a combo.");
			}
			ChangeState("Stunned");
			return true;
		}
		ChangeState("Hitted");
		return true;
	}

	public Team GetTeam()
	{
		return _lcp.team;
	}

	public void Die()
	{
		if (debugIA)
		{
			Notify("ANY", "Change to DEATH. Hitted by sth.");
		}
		if (GetState() != "Death")
		{
			// A pit or BERSERKER can trigger death without lethal damage.
			// Publish it to objective and targeting queries before awarding the kill.
			if (_parentGO.TryGetComponent(out BattleDroid droid))
			{
				droid.MarkDead();
			}
			ChangeState("Death");
		}
	}

	public void AddCap(int cap)
	{
		_am.matchCaps.Add(cap);
	}

	public void RemoveCap(int cap)
	{
		_am.matchCaps.Remove(cap);
	}

	public void RemoveAllCaps()
	{
		_am.matchCaps.Clear();
	}

	public void RewindCurrentAction()
	{
		_am.RewindCurrentAction();
	}

	public GameObject GetClosestEnemy()
	{
		GameObject[] enemyList = CharacterManager.GetEnemyList(_lcp.team);
		float num = float.MaxValue;
		GameObject result = null;
		if (enemyList != null)
		{
			for (int i = 0; i < enemyList.Length; i++)
			{
				float num2 = Vector3.Distance(base.gameObject.transform.parent.position, enemyList[i].transform.position);
				if (num2 < num)
				{
					num = num2;
					result = enemyList[i];
				}
			}
		}
		return result;
	}

	public void SetSquadGroup(NPCGroup squadGroup, int memberNum)
	{
		_squadGroup = squadGroup;
		_squadMemberNum = memberNum;
	}

	public Vector3 GetPositionInFormation()
	{
		if (_squadGroup != null)
		{
			return _squadGroup.GetPositionInFormation(_squadMemberNum);
		}
		return Vector3.zero;
	}

	public bool CanMove(Vector3 pos, Vector3 dir)
	{
		return CanMove(pos, dir, 1f);
	}

	public bool CanMove(Vector3 pos, Vector3 dir, float minDistance)
	{
		if (_squadGroup != null)
		{
			return _squadGroup.CanMove(pos, dir, _squadMemberNum, minDistance);
		}
		return true;
	}

	public void Notify(string stateFrom, string str)
	{
		if (_stateMachineDbg != null)
		{
			_stateMachineDbg.Notify(stateFrom, str);
		}
	}

	public bool ShouldThink()
	{
		if (_player != null)
		{
			float num = Vector3Util.DistanceXZ(_player.transform.position, _parentGO.transform.position);
			return num < dontThinkIfDistanceToPlayerGreaterThan;
		}
		return false;
	}
}
