using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Combo : BaseState
{
	private Transform spinRoot;
	private Quaternion spinRestRotation;
	private Vector3 spinRestPosition;

	private ComboStats _cs;

	private LegoCharacterProps _lcp;

	private LightSaberRay[] _lightSaberRays;

	private int[] _caps;

	private int[] _negCaps;

	private int _currentCap;

	private int _lastCap;

	private int _finalCap;

	private float[] _speed;

	private int _currentAttack;

	private Queue _attackOrder;

	private float step;

	private bool _attacking;

	private float speedX;

	private float speedZ;

	private int[] _currentCaps;

	private SndId[] _soundA = new SndId[3]
	{
		SndId.SND_SABER_A1,
		SndId.SND_SABER_B1,
		SndId.SND_SABER_C1
	};

	private SndId[] _soundB = new SndId[3]
	{
		SndId.SND_SABER_A2,
		SndId.SND_SABER_B2,
		SndId.SND_SABER_C2
	};

	private SndId[] _soundC = new SndId[3]
	{
		SndId.SND_SABER_A3,
		SndId.SND_SABER_B3,
		SndId.SND_SABER_C3
	};

	private int[] _comboA = new int[3] { 4, 5, 6 };

	private int[] _negComboA = new int[3] { 7, 8, 9 };

	private int[] _comboB = new int[3] { 10, 11, 12 };

	private int[] _negComboB = new int[3] { 13, 14, 15 };

	private int[] _comboC = new int[3] { 16, 17, 18 };

	private int[] _negComboC = new int[3] { 19, 20, 21 };

	private int[] _comboARun = new int[3] { 36, 37, 6 };

	private int[] _negComboARun = new int[3] { 38, 39, 9 };

	private int[] _comboBRun = new int[3] { 40, 41, 12 };

	private int[] _negComboBRun = new int[3] { 42, 43, 15 };

	private int[] _comboCRun = new int[3] { 44, 45, 18 };

	private int[] _negComboCRun = new int[3] { 46, 47, 21 };

	private List<int[]> _combos;

	private List<int[]> _negCombos;

	private int _currentCombo;

	private bool _moving;

	private float _easeSpeed;

	private float[] _damage;

	private UpgradeStats _upgradeStats;

	public override void Awake()
	{
		base.Awake();
	}

	public override void Start()
	{
		spinRoot = _actionMatcher.avatarAnimation.transform.Find("SK");
		if (spinRoot)
		{
			spinRestRotation = spinRoot.localRotation;
			spinRestPosition = spinRoot.localPosition;
		}
		GetSabers();
		ActiveTrail(_attacking);
		_lcp = player.GetComponent(typeof(LegoCharacterProps)) as LegoCharacterProps;
		_name = 3;
		_attackOrder = new Queue();
		_combos = new List<int[]>();
		_combos.Add(_comboA);
		_combos.Add(_comboB);
		_combos.Add(_comboC);
		_combos.Add(_comboARun);
		_combos.Add(_comboBRun);
		_combos.Add(_comboCRun);
		_negCombos = new List<int[]>();
		_negCombos.Add(_negComboA);
		_negCombos.Add(_negComboB);
		_negCombos.Add(_negComboC);
		_negCombos.Add(_negComboARun);
		_negCombos.Add(_negComboBRun);
		_negCombos.Add(_negComboCRun);
		_cs = player.GetComponent(typeof(ComboStats)) as ComboStats;
		_speed = new float[3];
		_speed[0] = _cs.comboSpeed1;
		_speed[1] = _cs.comboSpeed2;
		_speed[2] = _cs.comboSpeed3;
		_attacking = false;
		_easeSpeed = 0f;
		Component[] componentsInChildren = player.GetComponentsInChildren(typeof(LightSaberRay));
		if (componentsInChildren != null)
		{
			_lightSaberRays = new LightSaberRay[componentsInChildren.Length];
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				_lightSaberRays[i] = componentsInChildren[i] as LightSaberRay;
			}
		}
		_damage = new float[3];
		_upgradeStats = player.GetComponent(typeof(UpgradeStats)) as UpgradeStats;
	}

	public override void OnEnable()
	{
		ComboAnimHack comboAnimHack = player.GetComponent(typeof(ComboAnimHack)) as ComboAnimHack;
		_actionMatcher.avatarAnimation["combo01_1a"].speed = comboAnimHack.attackSpeedA_1;
		_actionMatcher.avatarAnimation["combo01_2a"].speed = comboAnimHack.attackSpeedA_2;
		_actionMatcher.avatarAnimation["combo01_3a"].speed = comboAnimHack.attackSpeedA_3;
		_actionMatcher.avatarAnimation["combo01_1b"].speed = comboAnimHack.backSpeedA_1;
		_actionMatcher.avatarAnimation["combo01_2b"].speed = comboAnimHack.backSpeedA_2;
		_actionMatcher.avatarAnimation["combo01_3b"].speed = comboAnimHack.backSpeedA_3;
		_actionMatcher.avatarAnimation["combo02_1a"].speed = comboAnimHack.attackSpeedB_1;
		_actionMatcher.avatarAnimation["combo02_2a"].speed = comboAnimHack.attackSpeedB_2;
		_actionMatcher.avatarAnimation["combo02_3a"].speed = comboAnimHack.attackSpeedB_3;
		_actionMatcher.avatarAnimation["combo02_1b"].speed = comboAnimHack.backSpeedB_1;
		_actionMatcher.avatarAnimation["combo02_2b"].speed = comboAnimHack.backSpeedB_2;
		_actionMatcher.avatarAnimation["combo02_3b"].speed = comboAnimHack.backSpeedB_3;
		_actionMatcher.avatarAnimation["combo03_1a"].speed = comboAnimHack.attackSpeedC_1;
		_actionMatcher.avatarAnimation["combo03_2a"].speed = comboAnimHack.attackSpeedC_2;
		_actionMatcher.avatarAnimation["combo03_3a"].speed = comboAnimHack.attackSpeedC_3;
		_actionMatcher.avatarAnimation["combo03_1b"].speed = comboAnimHack.backSpeedC_1;
		_actionMatcher.avatarAnimation["combo03_2b"].speed = comboAnimHack.backSpeedC_2;
		_actionMatcher.avatarAnimation["combo03_3b"].speed = comboAnimHack.backSpeedC_3;
		_actionMatcher.avatarAnimation["combo01_1aRun"].speed = comboAnimHack.attackSpeedA_1;
		_actionMatcher.avatarAnimation["combo01_2aRun"].speed = comboAnimHack.attackSpeedA_2;
		_actionMatcher.avatarAnimation["combo01_1bRun"].speed = comboAnimHack.backSpeedA_1;
		_actionMatcher.avatarAnimation["combo01_2bRun"].speed = comboAnimHack.backSpeedA_2;
		_actionMatcher.avatarAnimation["combo02_1aRun"].speed = comboAnimHack.attackSpeedB_1;
		_actionMatcher.avatarAnimation["combo02_2aRun"].speed = comboAnimHack.attackSpeedB_2;
		_actionMatcher.avatarAnimation["combo02_1bRun"].speed = comboAnimHack.backSpeedB_1;
		_actionMatcher.avatarAnimation["combo02_2bRun"].speed = comboAnimHack.backSpeedB_2;
		_actionMatcher.avatarAnimation["combo03_1aRun"].speed = comboAnimHack.attackSpeedC_1;
		_actionMatcher.avatarAnimation["combo03_2aRun"].speed = comboAnimHack.attackSpeedC_2;
		_actionMatcher.avatarAnimation["combo03_1bRun"].speed = comboAnimHack.backSpeedC_1;
		_actionMatcher.avatarAnimation["combo03_2bRun"].speed = comboAnimHack.backSpeedC_2;
	}

	public override void DashAttack()
	{
		SwapState(10);
	}

	public override void Wake()
	{
		if (_cs.firstComboOdds + _cs.secondComboOdds + _cs.thirdComboOdds < 100f)
		{
			float num = Random.Range(0f, 99.99f);
			if (num < _cs.firstComboOdds)
			{
				if (Input.GetAxisRaw("Horizontal") == 0f && Input.GetAxisRaw("Vertical") == 0f)
				{
					_currentCombo = 0;
				}
				else
				{
					_currentCombo = 3;
				}
			}
			else if (num < _cs.firstComboOdds + _cs.secondComboOdds)
			{
				if (Input.GetAxisRaw("Horizontal") == 0f && Input.GetAxisRaw("Vertical") == 0f)
				{
					_currentCombo = 1;
				}
				else
				{
					_currentCombo = 4;
				}
			}
			else if (num < _cs.firstComboOdds + _cs.secondComboOdds + _cs.thirdComboOdds)
			{
				if (Input.GetAxisRaw("Horizontal") == 0f && Input.GetAxisRaw("Vertical") == 0f)
				{
					_currentCombo = 2;
				}
				else
				{
					_currentCombo = 5;
				}
			}
			_moving = ((_currentCombo >= 3) ? true : false);
			_caps = _combos[_currentCombo];
			_negCaps = _negCombos[_currentCombo];
			_finalCap = _combos[_currentCombo][2];
			_lastCap = _combos[_currentCombo][0];
		}
		_currentCap = 0;
		_currentAttack = 1;
		_easeSpeed = 0f;
		_attackOrder.Clear();
		_actionMatcher.matchCaps.Add(_caps[0]);
		_attacking = true;
		ActiveTrail(_attacking);
		step = _cs.lastAttackSpeed;
		int num2 = Random.Range(0, 3);
		SoundManager.PlaySound(player.transform.position, _soundA[num2]);
		if (_damage != null)
		{
			if (PlayerSession.IsLoaded())
			{
				_damage[0] = _upgradeStats.firstHitDamage[PlayerSession.characterPrg[PlayerSession.selectedCharacter].damageUpgrades];
				_damage[1] = _upgradeStats.secondHitDamage[PlayerSession.characterPrg[PlayerSession.selectedCharacter].damageUpgrades];
				_damage[2] = _upgradeStats.thirdHitDamage[PlayerSession.characterPrg[PlayerSession.selectedCharacter].damageUpgrades];
			}
			else
			{
				_damage[0] = 50f;
				_damage[1] = 50f;
				_damage[2] = 100f;
			}
		}
	}

	public override void Sleep()
	{
		base.Sleep();
		// Only the spinning finisher keys SK itself. An interruption leaves
		// its last pose on the rig because dash and run animate SK/root.
		if (spinRoot && _actionMatcher.currentAnimName == "combo03_3a")
		{
			spinRoot.SetLocalPositionAndRotation(spinRestPosition, spinRestRotation);
		}
		_actionMatcher.matchCaps.Clear();
		_attacking = false;
		ActiveTrail(_attacking);
		if (_lastCap == _finalCap)
		{
			cooldown = _cs.comboCooldown;
		}
	}

	public override void Move()
	{
		if (_currentCap == 2)
		{
			speed = step;
			if (step > 0f)
			{
				step -= 0.1f;
			}
			else
			{
				step = 0f;
			}
		}
	}

	public override void Attack()
	{
		float length = _actionMatcher.avatarAnimation[_actionMatcher.currentAnimName].length;
		float time = _actionMatcher.avatarAnimation[_actionMatcher.currentAnimName].time;
		if (!(time > length - _cs.attackCooldown) || _actionMatcher.matchCaps.Contains(_negCaps[_currentCap]) || _currentCap >= 2 || _currentCap == _currentAttack)
		{
			return;
		}
		_currentCap++;
		if (Input.GetAxisRaw("Horizontal") == 0f && Input.GetAxisRaw("Vertical") == 0f)
		{
			if (_moving)
			{
				_caps = _combos[_currentCombo - 3];
				_negCaps = _negCombos[_currentCombo - 3];
				_attackOrder.Enqueue(_caps[_currentCap]);
			}
			else
			{
				_attackOrder.Enqueue(_caps[_currentCap]);
			}
		}
		else if (!_moving)
		{
			_caps = _combos[_currentCombo + 3];
			_negCaps = _negCombos[_currentCombo + 3];
			_attackOrder.Enqueue(_caps[_currentCap]);
		}
		else
		{
			_attackOrder.Enqueue(_caps[_currentCap]);
		}
	}

	public override void FixedUpdate()
	{
		for (int i = 0; i < _lightSaberRays.Length; i++)
		{
			_lightSaberRays[i].currentDamage = _damage[_currentCap] * (float)PlayerStateMaster.damageMultiplier;
		}
		if (_speed[_currentCap] != 0f)
		{
			_easeSpeed += (_speed[_currentCap] - _easeSpeed) * _cs.runAttackEaseSpeed;
			speed = _speed[_currentCap] - _easeSpeed;
		}
		float y = BaseState.direction.y;
		BaseState.direction.y = 0f;
		BaseState.direction.x = Input.GetAxisRaw("Horizontal");
		BaseState.direction.z = Input.GetAxisRaw("Vertical");
		BaseState.direction.Normalize();
		BaseState.direction *= speed;
		BaseState.direction.y = y;
	}

	public override void LateUpdate()
	{
		float length = _actionMatcher.avatarAnimation[_actionMatcher.currentAnimName].length;
		float time = _actionMatcher.avatarAnimation[_actionMatcher.currentAnimName].time;
		if (time > length)
		{
			if (_attackOrder.Count > 0)
			{
				int lastCap = (int)_attackOrder.Peek();
				_actionMatcher.matchCaps.Add((int)_attackOrder.Dequeue());
				_actionMatcher.matchCaps.Remove(_lastCap);
				_lastCap = lastCap;
				_currentAttack++;
				if (_currentCap == 2)
				{
					thirdComboStrike();
					int num = Random.Range(0, 3);
					SoundManager.PlaySound(player.transform.position, _soundC[num]);
				}
				else
				{
					_easeSpeed = 0f;
					int num2 = Random.Range(0, 3);
					SoundManager.PlaySound(player.transform.position, _soundB[num2]);
				}
				_attacking = true;
			}
			else if (_actionMatcher.matchCaps.Contains(_negCaps[_currentCap]))
			{
				if (_controller.velocity.x != 0f || _controller.velocity.z != 0f)
				{
					SwapState(1);
				}
				else
				{
					SwapState(0);
				}
			}
			else
			{
				_attacking = false;
				_actionMatcher.matchCaps.Remove(_lastCap);
				_actionMatcher.matchCaps.Add(_negCaps[_currentCap]);
			}
		}
		ActiveTrail(_attacking);
		if (!_attacking)
		{
			return;
		}
		float hitProb = 0.99f;
		if (PlayerSession.IsLoaded())
		{
			hitProb = _upgradeStats.laserHitReflection[PlayerSession.characterPrg[PlayerSession.selectedCharacter].laserRefHitUpgrades];
		}
		if (BulletManager.HitBullets(_lcp.team, player.transform.position, player.transform.forward, _fs.shootReflectionAngle, 0.75f, hitProb, out var bulletOwnerT))
		{
			player.transform.LookAt(bulletOwnerT.position);
			Transform transform = player.transform;
			Vector3 eulerAngles = new Vector3(0f, player.transform.eulerAngles.y, 0f);
			transform.eulerAngles = eulerAngles;
			if (Random.value <= 0.5f)
			{
				SoundManager.PlaySound(player.transform.position, SndId.SND_LS_HIT_LASER_1);
			}
			else
			{
				SoundManager.PlaySound(player.transform.position, SndId.SND_LS_HIT_LASER_3);
			}
		}
	}

	private void thirdComboStrike()
	{
		for (int i = 0; i < _lightSaberRays.Length; i++)
		{
			_lightSaberRays[i].Enable(hitIsCombo: true);
		}
	}
}
