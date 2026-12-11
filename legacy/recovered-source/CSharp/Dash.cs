using System.Collections.Generic;
using UnityEngine;

public class Dash : BaseState
{
	private DashStats _ds;

	private Vector3 _initPos;

	private Vector3 _lastPos;

	public Vector3 dashDirection;

	private bool _startAttack;

	private string[] _animNames = new string[2] { "dashAttack", "dashEnd" };

	private int[] _caps = new int[2] { 30, 31 };

	private int _currentAnim;

	private LegoCharacterProps _lcp;

	private List<Collider> ignoredColliders;

	private GameObject cannonbalHalo;

	private bool _startedMoving;

	public override void Awake()
	{
		base.Awake();
		_name = 10;
		GetSabers();
		ActiveTrail(active: false);
		_ds = player.GetComponent(typeof(DashStats)) as DashStats;
		DashCollide.DashOnCollide += OnCollide;
	}

	public override void OnEnable()
	{
		ComboAnimHack comboAnimHack = player.GetComponent(typeof(ComboAnimHack)) as ComboAnimHack;
		_actionMatcher.avatarAnimation["dashStart"].speed = comboAnimHack.dashStartSpeed;
		_actionMatcher.avatarAnimation["dashAttack"].speed = comboAnimHack.dashAttackSpeed;
		_actionMatcher.avatarAnimation["dashEnd"].speed = comboAnimHack.dashEndSpeed;
		DashCollide dashCollide = player.GetComponentInChildren(typeof(DashCollide)) as DashCollide;
		if (dashCollide != null)
		{
			cannonbalHalo = dashCollide.gameObject;
			if (cannonbalHalo != null)
			{
				cannonbalHalo.SetActiveRecursively(state: false);
			}
		}
	}

	public override void Start()
	{
		_lcp = player.GetComponent(typeof(LegoCharacterProps)) as LegoCharacterProps;
		ignoredColliders = new List<Collider>();
	}

	public override void DoJump()
	{
		SwapState(2);
	}

	public override void Wake()
	{
		dashDirection = PlayerStateMaster.dashDirection;
		dashDirection.Normalize();
		_initPos = player.transform.position;
		_actionMatcher.matchCaps.Add(28L);
		_startAttack = false;
		_currentAnim = 0;
		_lastPos = Vector3.zero;
		ignoredColliders.Clear();
		ActiveTrail(active: true);
		if (cannonbalHalo != null)
		{
			cannonbalHalo.SetActiveRecursively(state: true);
		}
		SoundManager.PlaySound(player.transform.position, SndId.SND_DASH_ATTACK);
		_startedMoving = false;
	}

	public override void Sleep()
	{
		base.Sleep();
		_actionMatcher.matchCaps.Clear();
		List<Collider>.Enumerator enumerator = ignoredColliders.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				Collider current = enumerator.Current;
				Physics.IgnoreCollision(current, _controller, ignore: false);
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		if (cannonbalHalo != null)
		{
			cannonbalHalo.SetActiveRecursively(state: false);
		}
		ActiveTrail(active: false);
	}

	public override void FixedUpdate()
	{
		if (!(Vector3.Distance(_initPos, player.transform.position) <= _ds.dashDistance) || _lastPos == player.transform.position)
		{
			_startedMoving = false;
			if (!_startAttack)
			{
				_startAttack = true;
				_actionMatcher.matchCaps.Remove(28L);
				_actionMatcher.matchCaps.Add(30L);
			}
			else
			{
				float length = _actionMatcher.avatarAnimation[_animNames[_currentAnim]].length;
				float time = _actionMatcher.avatarAnimation[_animNames[_currentAnim]].time;
				if (time > length)
				{
					BaseState.direction = Vector3.zero;
					if (_currentAnim < 1)
					{
						_actionMatcher.matchCaps.Remove(_caps[_currentAnim]);
						_actionMatcher.matchCaps.Add(_caps[++_currentAnim]);
					}
					else
					{
						SwapState(0);
					}
				}
			}
		}
		else
		{
			_startedMoving = true;
			BaseState.direction = dashDirection * _ds.dashSpeed;
			Collider[] array = Physics.OverlapSphere(player.transform.position, 2f);
			Collider[] array2 = array;
			int num = array2.Length;
			for (int i = 0; i < num; i++)
			{
				Collider collider = array2[i];
				if (collider.name == "Battle Droid")
				{
					Physics.IgnoreCollision(collider, _controller);
					if (!ignoredColliders.Contains(collider))
					{
						ignoredColliders.Add(collider);
					}
				}
			}
		}
		if (BulletManager.HitBullets(_lcp.team, player.transform.position, player.transform.forward, _fs.shootReflectionAngle, 0.75f, _fs.shootReflectionHitProb, out var bulletOwnerT))
		{
			player.transform.LookAt(bulletOwnerT.position);
			Transform transform = player.transform;
			Vector3 eulerAngles = new Vector3(0f, player.transform.eulerAngles.y, 0f);
			transform.eulerAngles = eulerAngles;
			SoundManager.PlaySound(player.transform.position, SndId.SND_LS_HIT_LASER_1);
		}
	}

	public override void LateUpdate()
	{
		if (_startedMoving)
		{
			_lastPos = player.transform.position;
		}
	}

	public void OnCollide(Collider c)
	{
		if (player != c.gameObject && !(_lcp == null) && CharacterManager.IsAnEnemy(_lcp.team, c.gameObject))
		{
			PlayerStateMaster.instance.HitToEnemy(c.gameObject);
			BattleDroid battleDroid = c.gameObject.GetComponent(typeof(BattleDroid)) as BattleDroid;
			battleDroid.Hit(player, _ds.dashDamage, stun: true);
		}
	}
}
