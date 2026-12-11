using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStateMaster : MonoBehaviour, IDamageable
{
	public const int IDLE = 0;

	public const int RUN = 1;

	public const int JUMP = 2;

	public const int COMBO = 3;

	public const int STUN = 4;

	public const int DEATH = 5;

	public const int RESPAWN = 6;

	public const int FALL = 7;

	public const int AIR_ATTACK = 8;

	public const int WINK = 9;

	public const int DASH = 10;

	public const int FORCE = 11;

	public const int HOVER = 12;

	public const float ENGAGE_COMBAT_SOUND_MIN_INTERVAL = 30f;

	private const int MAX_REHEAL_NUM = 3;

	private const float BCK_MUSIC_INTERVAL = 60f;

	public static bool pitFall;

	public BaseState currentState;

	private List<BaseState> states;

	private CharacterController _controller;

	private float lastAttackInput;

	private float lastJumpInput;

	private float lastJumpTime;

	private float lastAttackTime;

	private bool _doingForce;

	[HideInInspector]
	public int lifeEnergy;

	private int _maxEnergy;

	public int lives;

	private int _maxLives;

	public int sableCount = 1;

	private SkinnedMeshRenderer _body;

	private MeshRenderer _wig;

	[HideInInspector]
	public bool hitted;

	public float hittedCooldown;

	public float hittedSwitch;

	private float _cooldownMax;

	private float _switchMax;

	private List<Lightsaber> _saberFX;

	private bool turnSabers;

	public float maxSaberTimer;

	private float turnTimer;

	private bool _grounded;

	private float _airCount;

	private Color _baseWigColor;

	private bool _hittedOnce;

	public Team team;

	public Color hittedBodyColor;

	public Color hittedWigColor;

	public bool inputLocked;

	public GameObject starsFun;

	public static Vector3 dashDirection;

	public static PlayerStateMaster instance;

	private bool engageCombat;

	private bool _stunned;

	private LightSaberRay[] _lightSaberRays;

	private SaberMaterials currentMaterial;

	public float _lastEngageCombatSoundPlayed;

	public static int damageMultiplier = 1;

	private UpgradeStats _upgradeStats;

	private KeyComboMaster _keyComboMaster;

	private int _reHealCounter;

	private float _triggerMusicAccumTime;

	private float _nextMusicInterval;

	public List<BaseState> States => states;

	public static event LevelStartHandler OnLevelStarted;

	public static void SetInputLock(bool val)
	{
		instance.inputLocked = val;
	}

	public void Awake()
	{
		states = new List<BaseState>();
		states.Add(new Idle());
		states.Add(new Run());
		states.Add(new Jump());
		states.Add(new Combo());
		states.Add(new Stun());
		states.Add(new Death());
		states.Add(new Respawn());
		states.Add(new Fall());
		states.Add(new AirAttack());
		states.Add(new Wink());
		states.Add(new Dash());
		states.Add(new Force());
		states.Add(new Hover());
		currentState = states[0];
		List<BaseState>.Enumerator enumerator = states.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				BaseState current = enumerator.Current;
				current.player = base.gameObject;
				current.Awake();
				_controller = base.gameObject.GetComponent(typeof(CharacterController)) as CharacterController;
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		LegoCharacterProps legoCharacterProps = base.gameObject.GetComponent(typeof(LegoCharacterProps)) as LegoCharacterProps;
		if (legoCharacterProps != null)
		{
			team = legoCharacterProps.team;
		}
		Component[] componentsInChildren = base.gameObject.GetComponentsInChildren(typeof(LightSaberRay));
		if (componentsInChildren != null)
		{
			_lightSaberRays = new LightSaberRay[componentsInChildren.Length];
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				_lightSaberRays[i] = componentsInChildren[i] as LightSaberRay;
			}
		}
		instance = this;
		_maxLives = lives;
		_upgradeStats = GetComponent(typeof(UpgradeStats)) as UpgradeStats;
		_keyComboMaster = GetComponentInChildren(typeof(KeyComboMaster)) as KeyComboMaster;
		inputLocked = true;
		_lastEngageCombatSoundPlayed = 0f;
		_doingForce = false;
		if (starsFun != null)
		{
			starsFun.SetActiveRecursively(state: false);
		}
		_nextMusicInterval = 60f;
	}

	public void Start()
	{
		List<BaseState>.Enumerator enumerator = states.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				BaseState current = enumerator.Current;
				current.Start();
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		_cooldownMax = hittedCooldown;
		_switchMax = hittedSwitch;
		Component[] componentsInChildren = base.gameObject.GetComponentsInChildren(typeof(Renderer));
		int num = componentsInChildren.Length;
		for (int i = 0; i < num; i++)
		{
			Renderer renderer = (Renderer)componentsInChildren[i];
			if (renderer.name == "root")
			{
				_body = renderer as SkinnedMeshRenderer;
			}
			if (renderer.name == "anakinWig" || renderer.name == "obiwanWig")
			{
				_wig = renderer as MeshRenderer;
				if (_wig != null && _wig.material.HasProperty("_Color"))
				{
					_baseWigColor = _wig.material.color;
				}
			}
		}
		_saberFX = new List<Lightsaber>();
		Component[] componentsInChildren2 = base.gameObject.GetComponentsInChildren(typeof(Lightsaber));
		int num2 = componentsInChildren2.Length;
		for (int j = 0; j < num2; j++)
		{
			Lightsaber lightsaber = (Lightsaber)componentsInChildren2[j];
			currentMaterial = lightsaber.defaultMaterial;
			_saberFX.Add(lightsaber);
			if (sableCount == 1 && lightsaber.gameObject.transform.parent.parent.parent.gameObject.name == "leftHandNull")
			{
				lightsaber.gameObject.transform.parent.parent.gameObject.SetActiveRecursively(state: false);
			}
		}
		turnSabers = true;
		turnTimer = maxSaberTimer;
		_airCount = 0f;
	}

	public void FixedUpdate()
	{
		if (!inputLocked)
		{
			HandleInput();
		}
		currentState.FixedUpdate();
		RefreshStates();
		float num = CombatHandler.instance.activeEnemies.Count;
		if (num > 0f)
		{
			if (!engageCombat && Time.realtimeSinceStartup - _lastEngageCombatSoundPlayed >= 30f)
			{
				if (!SoundManager.IsPlayingMusic())
				{
					SoundManager.PlayMusic(SndId.SND_MUSIC_COMBAT_V3LM, fadeOutCurrent: true);
				}
				else
				{
					SoundManager.FadeOutMusic(1f, startMusicCombat);
				}
				_lastEngageCombatSoundPlayed = Time.realtimeSinceStartup;
				engageCombat = true;
			}
		}
		else if (engageCombat)
		{
			engageCombat = false;
		}
	}

	private void startMusicCombat()
	{
		SoundManager.PlayMusic(SndId.SND_MUSIC_COMBAT_V3LM, fadeOutCurrent: true);
	}

	public void Update()
	{
		if (currentState.lookForward)
		{
			LookForward();
		}
		currentState.Update();
		ScoreManager.UpdateTimer();
		_triggerMusicAccumTime += Time.deltaTime;
		if (!(_triggerMusicAccumTime > _nextMusicInterval))
		{
			return;
		}
		if (!SoundManager.IsPlayingMusic())
		{
			if (team == Team.REPUBLIC)
			{
				SoundManager.PlayMusic(SndId.SND_MUSIC_EXPLORATION_BRIGHT_SIDE_V2);
			}
			else
			{
				SoundManager.PlayMusic(SndId.SND_MUSIC_EXPLORATION_DARK_SIDE);
			}
			_triggerMusicAccumTime = 0f;
			_nextMusicInterval = 60f;
		}
		else
		{
			_nextMusicInterval = 5f;
		}
	}

	public void LateUpdate()
	{
		currentState.LateUpdate();
	}

	public void OnEnable()
	{
		currentState.Idle();
		List<BaseState>.Enumerator enumerator = states.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				BaseState current = enumerator.Current;
				current.OnEnable();
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		if (_saberFX != null)
		{
			Component[] componentsInChildren = base.gameObject.GetComponentsInChildren(typeof(Lightsaber));
			int num = componentsInChildren.Length;
			for (int i = 0; i < num; i++)
			{
				Lightsaber lightsaber = (Lightsaber)componentsInChildren[i];
				if (SceneMasterFG.IsFirstRoom())
				{
					currentMaterial = lightsaber.defaultMaterial;
				}
				if (sableCount == 1 && lightsaber.gameObject.transform.parent.parent.parent.gameObject.name == "leftHandNull")
				{
					lightsaber.gameObject.transform.parent.parent.gameObject.SetActiveRecursively(state: false);
				}
			}
		}
		Component[] componentsInChildren2 = base.gameObject.GetComponentsInChildren(typeof(RecoverMaterial));
		if (componentsInChildren2 != null)
		{
			for (int j = 0; j < componentsInChildren2.Length; j++)
			{
				RecoverMaterial recoverMaterial = componentsInChildren2[j] as RecoverMaterial;
				recoverMaterial.RecoverNow();
			}
		}
		EnableStarsFun(val: false);
		instance = this;
	}

	public void DoTaunt()
	{
		inputLocked = true;
		ReadyToPlay();
	}

	public void UnlockCheat(string type)
	{
		switch (type)
		{
		case "REDSABER":
		{
			List<Lightsaber>.Enumerator enumerator = _saberFX.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					Lightsaber current = enumerator.Current;
					if (current.gameObject.active)
					{
						currentMaterial = SaberMaterials.RED;
						current.SetSaberMaterial(currentMaterial);
					}
				}
				break;
			}
			finally
			{
				enumerator.Dispose();
			}
		}
		case "DUALSABER":
		{
			sableCount = 2;
			List<Lightsaber>.Enumerator enumerator3 = _saberFX.GetEnumerator();
			try
			{
				while (enumerator3.MoveNext())
				{
					Lightsaber current3 = enumerator3.Current;
					current3.gameObject.transform.parent.parent.gameObject.SetActiveRecursively(state: true);
					current3.SetSaberMaterial(currentMaterial);
				}
				break;
			}
			finally
			{
				enumerator3.Dispose();
			}
		}
		case "GREENSABER":
		{
			List<Lightsaber>.Enumerator enumerator2 = _saberFX.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					Lightsaber current2 = enumerator2.Current;
					if (current2.gameObject.active)
					{
						currentMaterial = SaberMaterials.GREEN;
						current2.SetSaberMaterial(currentMaterial);
					}
				}
				break;
			}
			finally
			{
				enumerator2.Dispose();
			}
		}
		case "DARKFORCE":
			damageMultiplier = 2;
			break;
		case "BIGHEADS":
		{
			UnityEngine.Object[] array = GameObject.FindGameObjectsWithTag("Character");
			for (int i = 0; i < array.Length; i++)
			{
				GameObject gameObject = (GameObject)array[i];
				BigHeadCheat bigHeadCheat = gameObject.GetComponentInChildren(typeof(BigHeadCheat)) as BigHeadCheat;
				if (bigHeadCheat != null)
				{
					bigHeadCheat.isCheatEnabled = !bigHeadCheat.isCheatEnabled;
				}
			}
			break;
		}
		case "REHEAL":
			if (_reHealCounter < 3)
			{
				lifeEnergy = _maxEnergy;
				GuiMaster.instance.TopHud.energyTo(lifeEnergy);
				_reHealCounter++;
			}
			break;
		case "CLONEHELMET":
		case "REDCLONEHELMET":
		{
			HelmetCheat helmetCheat = base.gameObject.GetComponent(typeof(HelmetCheat)) as HelmetCheat;
			if (helmetCheat != null)
			{
				if (type == "CLONEHELMET")
				{
					helmetCheat.EnableHelmet1();
				}
				else
				{
					helmetCheat.EnableHelmet2();
				}
			}
			break;
		}
		}
	}

	public void UndoCheat(string type)
	{
		switch (type)
		{
		case "REDSABER":
		{
			List<Lightsaber>.Enumerator enumerator2 = _saberFX.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					Lightsaber current2 = enumerator2.Current;
					if (current2.gameObject.active)
					{
						currentMaterial = SaberMaterials.BLUE;
						current2.SetSaberMaterial(currentMaterial);
					}
				}
				break;
			}
			finally
			{
				enumerator2.Dispose();
			}
		}
		case "DUALSABER":
			sableCount = 1;
			break;
		case "GREENSABER":
		{
			List<Lightsaber>.Enumerator enumerator = _saberFX.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					Lightsaber current = enumerator.Current;
					if (current.gameObject.active)
					{
						currentMaterial = SaberMaterials.RED;
						current.SetSaberMaterial(currentMaterial);
					}
				}
				break;
			}
			finally
			{
				enumerator.Dispose();
			}
		}
		case "DARKFORCE":
			damageMultiplier = 1;
			break;
		case "REHEAL":
			_reHealCounter = 0;
			break;
		}
	}

	private void HandleInput()
	{
		bool combo = _keyComboMaster.GetCombo(0);
		bool combo2 = _keyComboMaster.GetCombo(1);
		bool combo3 = _keyComboMaster.GetCombo(2);
		bool combo4 = _keyComboMaster.GetCombo(3);
		if (turnSabers)
		{
			if (_saberFX[0] != null)
			{
				_saberFX[0].turnSaber = true;
				if (_saberFX[0].saberLight != null)
				{
					_saberFX[0].saberLight.enabled = true;
				}
			}
			if (_saberFX.Count > 1 && _saberFX[1] != null)
			{
				_saberFX[1].turnSaber = true;
				if (_saberFX[1].saberLight != null)
				{
					_saberFX[1].saberLight.enabled = true;
				}
			}
		}
		else
		{
			if (_saberFX[0] != null)
			{
				_saberFX[0].turnSaber = false;
				if (_saberFX[0].saberLight != null)
				{
					_saberFX[0].saberLight.enabled = false;
				}
			}
			if (_saberFX.Count > 1 && _saberFX[1] != null)
			{
				_saberFX[1].turnSaber = false;
				if (_saberFX[1].saberLight != null)
				{
					_saberFX[1].saberLight.enabled = false;
				}
			}
		}
		if (_controller.collisionFlags == CollisionFlags.None)
		{
			_airCount += 1f;
			if (_airCount >= 2f)
			{
				_grounded = false;
			}
		}
		if (currentState.GravityDriven)
		{
			currentState.ApplyGravity();
		}
		if (!_grounded)
		{
			currentState.Falling();
		}
		else
		{
			currentState.OnGround();
		}
		if (Time.realtimeSinceStartup - lastAttackTime < 0.1f && Time.realtimeSinceStartup - lastJumpTime < 0.1f && !_doingForce && currentState.Name != 7 && currentState.Name != 2 && currentState.Name != 5 && currentState.Name != 6 && currentState.Name != 12)
		{
			currentState.Force();
			_doingForce = true;
		}
		if (!_doingForce)
		{
			if (Input.GetAxisRaw("Horizontal") != 0f || Input.GetAxisRaw("Vertical") != 0f)
			{
				currentState.Move();
			}
			if (lastJumpInput == 0f && lastJumpInput != Input.GetAxisRaw("Jump") && Input.GetAxis("Attack") == 0f)
			{
				currentState.DoJump();
			}
			if (lastAttackInput == 0f && lastAttackInput != Input.GetAxisRaw("Attack") && Input.GetAxis("Jump") == 0f)
			{
				for (int i = 0; i < _lightSaberRays.Length; i++)
				{
					if (_lightSaberRays[i].gameObject.active)
					{
						_lightSaberRays[i].Enable();
					}
				}
				turnTimer = maxSaberTimer;
				if (!turnSabers)
				{
					SoundManager.PlaySound(Vector3.zero, SndId.SND_SABER_ON);
				}
				turnSabers = true;
				currentState.Attack();
			}
			if (PlayerSession.IsLoaded())
			{
				if (combo || combo2 || combo4 || combo3)
				{
					dashDirection = Vector3.zero;
					if (combo)
					{
						dashDirection.x = -1f;
					}
					else if (combo2)
					{
						dashDirection.x = 1f;
					}
					if (combo4)
					{
						dashDirection.z = -1f;
					}
					else if (combo3)
					{
						dashDirection.z = 1f;
					}
					turnTimer = maxSaberTimer;
					if (!turnSabers)
					{
						SoundManager.PlaySound(Vector3.zero, SndId.SND_SABER_ON);
					}
					turnSabers = true;
					currentState.DashAttack();
				}
			}
			else if (combo || combo2 || combo4 || combo3)
			{
				dashDirection = Vector3.zero;
				if (combo)
				{
					dashDirection.x = -1f;
				}
				else if (combo2)
				{
					dashDirection.x = 1f;
				}
				if (combo4)
				{
					dashDirection.z = -1f;
				}
				else if (combo3)
				{
					dashDirection.z = 1f;
				}
				turnTimer = maxSaberTimer;
				if (!turnSabers)
				{
					SoundManager.PlaySound(Vector3.zero, SndId.SND_SABER_ON);
				}
				turnSabers = true;
				currentState.DashAttack();
			}
		}
		if (_stunned)
		{
			_stunned = false;
			currentState.Stunned();
		}
		if (currentState.Name == 6 && lives >= 0)
		{
			Refill();
		}
		if (currentState.Name != 5 && lifeEnergy == 0)
		{
			currentState.Death();
		}
		else if (hitted)
		{
			Hitted();
		}
		currentState.Move(BaseState.direction);
		if (LevelData.missionComplete)
		{
			LevelData.missionComplete = false;
			Options.optionsEnabled = false;
			GuiMaster.instance.SetActiveTopHud(active: false);
			SceneMasterFG.LoadMissionComplete();
		}
		if (Input.GetAxisRaw("Jump") != 0f && Input.GetAxisRaw("Jump") != lastJumpInput)
		{
			lastJumpTime = Time.realtimeSinceStartup;
		}
		if (Input.GetAxisRaw("Attack") != 0f && Input.GetAxisRaw("Attack") != lastAttackInput)
		{
			lastAttackTime = Time.realtimeSinceStartup;
		}
		lastAttackInput = Input.GetAxisRaw("Attack");
		lastJumpInput = Input.GetAxisRaw("Jump");
		if (Input.GetAxis("Jump") == 0f || Input.GetAxis("Attack") == 0f)
		{
			if (_doingForce && currentState.Name != 5 && currentState.Name != 6)
			{
				SwapStates(0);
			}
			_doingForce = false;
		}
		turnTimer -= Time.deltaTime;
		if (turnTimer < 0f)
		{
			turnTimer = 0f;
			if (turnSabers)
			{
				SoundManager.PlaySound(Vector3.zero, SndId.SND_SABER_OFF);
			}
			turnSabers = false;
		}
	}

	public float GetMaxEnergy()
	{
		return _maxEnergy;
	}

	public void HudHack()
	{
		if (GuiMaster.instance != null && GuiMaster.instance.TopHud != null)
		{
			GuiMaster.instance.TopHud.hudInit(lives, lifeEnergy, ScoreManager.GetTotalItemsHudScore());
			GuiMaster.instance.TopHud.showHud();
		}
	}

	public void ShowTime()
	{
		if (GuiMaster.instance != null)
		{
			GuiMaster.instance.TopHud.showTime();
		}
		inputLocked = false;
	}

	public void OnLevelStart()
	{
		Debug.Log("OnLevelStart");
		LevelData.missionComplete = false;
		LevelData.objectiveComplete = false;
		if (GuiMaster.instance != null)
		{
			GuiMaster.instance.TopHud.hideTime();
			GuiMaster.instance.TopHud.hideHud();
		}
		pitFall = false;
		damageMultiplier = 1;
		currentState.SwapState(0);
		SwapStates(0);
		_controller.Move(Vector3.zero);
		if (PlayerSession.characterPrg != null && PlayerSession.characterPrg[1] != null)
		{
			if (PlayerSession.characterPrg[1].levelProgress[0].levelScore == 0 && PlayerSession.characterPrg[1].levelProgress[1].levelScore == 0 && PlayerSession.characterPrg[2].levelProgress[0].levelScore == 0 && PlayerSession.characterPrg[2].levelProgress[1].levelScore == 0)
			{
				GuiTutorial.instance.showTutorial(OnTutorialClose);
			}
			else
			{
				OnTutorialClose();
			}
			hidePlatinumBrick();
		}
		playBackgroundMusic();
	}

	public void PreventStillDying()
	{
		lifeEnergy = _maxEnergy;
		inputLocked = true;
	}

	private void playBackgroundMusic()
	{
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Contains("_sp"))
		{
			SoundManager.PlayBackground(SndId.SND_SHIP_INTERIOR_LOOP);
		}
		else
		{
			SoundManager.PlayBackground(SndId.SND_PLANET_INTERIOR_LOOP);
		}
	}

	public void OnTutorialClose()
	{
		DoTaunt();
		ScoreManager.PauseTimer(val: false);
	}

	public void OnRoomStart()
	{
		Debug.Log("OnRoomStart");
		inputLocked = false;
		hidePlatinumBrick();
		playBackgroundMusic();
	}

	private void hidePlatinumBrick()
	{
		if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].levelProgress[PlayerSession.currentPlayingLevel].brickTaken)
		{
			GameObject gameObject = GameObject.Find("platinum_brick");
			if (gameObject != null)
			{
				gameObject.SetActiveRecursively(state: false);
			}
		}
	}

	private void ReadyToPlay()
	{
		lives = _maxLives;
		lifeEnergy = _maxEnergy;
		if (currentState != null)
		{
			currentState.Taunt();
		}
		if (team == Team.REPUBLIC)
		{
			SoundManager.PlayMusic(SndId.SND_MUSIC_EXPLORATION_BRIGHT_SIDE_V2);
		}
		else
		{
			SoundManager.PlayMusic(SndId.SND_MUSIC_EXPLORATION_DARK_SIDE);
		}
		_triggerMusicAccumTime = 0f;
		Options.optionsEnabled = true;
		if (PlayerSession.IsLoaded())
		{
			_maxEnergy = _upgradeStats.lifeEnergy[PlayerSession.characterPrg[PlayerSession.selectedCharacter].lifeEnergyUpgrades];
		}
		else
		{
			_maxEnergy = 100;
		}
		lifeEnergy = _maxEnergy;
		Invoke("HudHack", 0.5f);
		Invoke("ShowTime", 2f);
	}

	public void RefreshStates()
	{
		List<BaseState>.Enumerator enumerator = states.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				BaseState current = enumerator.Current;
				if (current.cooldown > 0f)
				{
					current.cooldown -= Time.deltaTime;
				}
				else if (current.MustSwap)
				{
					SwapStates(current.SwapTo);
				}
			}
		}
		finally
		{
			enumerator.Dispose();
		}
	}

	private void SwapStates(int nextState)
	{
		BaseState baseState = null;
		BaseState baseState2 = null;
		List<BaseState>.Enumerator enumerator = states.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				BaseState current = enumerator.Current;
				if (current.Name == nextState)
				{
					if (current.cooldown > 0f)
					{
						return;
					}
					baseState = current;
					break;
				}
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		currentState.Sleep();
		baseState2 = currentState;
		currentState = baseState;
		currentState.LastState = baseState2;
		currentState.Wake();
	}

	private void LookForward()
	{
		try
		{
			if (_controller.velocity.x != 0f || _controller.velocity.z != 0f)
			{
				Vector3 velocity = _controller.velocity;
				velocity.y = 0f;
				base.transform.rotation = Quaternion.Lerp(base.transform.rotation, Quaternion.LookRotation(velocity), 0.2f);
			}
		}
		catch
		{
		}
	}

	public void Hitted()
	{
		hittedCooldown -= Time.deltaTime;
		hittedSwitch -= Time.deltaTime;
		if (hittedSwitch <= 0f)
		{
			_hittedOnce = !_hittedOnce;
			if (_body.material.HasProperty("_Color"))
			{
				_body.material.color = ((!_hittedOnce) ? Color.white : hittedBodyColor);
			}
			if (_wig != null && _wig.material.HasProperty("_Color"))
			{
				_wig.material.color = ((!_hittedOnce) ? _baseWigColor : hittedWigColor);
			}
			hittedSwitch = _switchMax;
		}
		if (hittedCooldown <= 0f)
		{
			hitted = false;
			hittedCooldown = _cooldownMax;
			if (_body.material.HasProperty("_Color"))
			{
				_body.material.color = Color.white;
			}
			if (_wig != null && _wig.material.HasProperty("_Color"))
			{
				_wig.material.color = _baseWigColor;
			}
		}
	}

	public void Refill()
	{
		lifeEnergy = _maxEnergy;
		if (GuiMaster.instance != null && GuiMaster.instance.TopHud != null)
		{
			GuiMaster.instance.TopHud.energyTo(lifeEnergy);
		}
	}

	public void Hit(GameObject goFrom, float damage)
	{
		if (hitted)
		{
			return;
		}
		if (!ConfigParams.godMode)
		{
			lifeEnergy = Mathf.Clamp(lifeEnergy - Convert.ToInt32(damage), 0, _maxEnergy);
			if (GuiMaster.instance != null && GuiMaster.instance.TopHud != null)
			{
				GuiMaster.instance.TopHud.energyTo(lifeEnergy);
				GuiMaster.instance.TopHud.shakeAvatar();
			}
		}
		if (lifeEnergy > 0)
		{
			hitted = true;
			if (goFrom.name == "Laser_column_small2")
			{
				_stunned = true;
			}
			SoundManager.PlaySound(base.gameObject.transform.position, SndId.SND_LASER_HIT_HUMAN);
		}
	}

	public int GetEnergy()
	{
		return lifeEnergy;
	}

	public void HitToEnemy(GameObject go)
	{
		base.gameObject.transform.LookAt(go.transform.position);
		Transform obj = base.gameObject.transform;
		Vector3 eulerAngles = new Vector3(0f, base.gameObject.transform.eulerAngles.y, 0f);
		obj.eulerAngles = eulerAngles;
	}

	public void OnControllerColliderHit(ControllerColliderHit hit)
	{
		if (hit.rigidbody != null)
		{
			hit.rigidbody.AddForce(hit.moveDirection * 10f, ForceMode.Force);
		}
		_airCount = 0f;
		_grounded = true;
	}

	public void OnTriggerEnter(Collider trigger)
	{
		if (trigger.gameObject.name == "PitTrigger")
		{
			SoundManager.PlaySound(base.gameObject.transform.position, SndId.SND_AVATAR_FALLS);
			pitFall = true;
			currentState.Death();
			RefreshStates();
		}
	}

	public void OnTriggerExit(Collider trigger)
	{
		if (trigger.gameObject.GetComponent(typeof(SuperGravitationalFloorHoleElevator)) != null && currentState.Name == 12)
		{
			((Hover)currentState).TriggerExit();
		}
	}

	public bool IsDead()
	{
		return lifeEnergy == 0;
	}

	public void EnableStarsFun(bool val)
	{
		if (!(starsFun != null))
		{
			return;
		}
		starsFun.SetActiveRecursively(val);
		if (val)
		{
			MeshRenderer meshRenderer = starsFun.GetComponentInChildren(typeof(MeshRenderer)) as MeshRenderer;
			if (meshRenderer != null)
			{
				meshRenderer.enabled = true;
			}
		}
	}
}
