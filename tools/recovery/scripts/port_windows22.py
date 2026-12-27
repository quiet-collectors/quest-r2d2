"""Apply verified Windows ver. 0.22 edits to the recovered game scripts."""
from port_windows19 import once


def port_windows22(name, source):
    if name == "BattleDroid":
        source = once(source, r"""		return _hitPoint2;
	}

	public bool IsDead()
	{
		return (float)_lifeEnergy == 0f;
""", r"""		return _hitPoint2;
	}

	internal void MarkDead()
	{
		_lifeEnergy = 0;
	}

	public bool IsDead()
	{
		return (float)_lifeEnergy == 0f;
""")
        return source
    if name == "BulletManager":
        source = once(source, r"""		{
			if (array[i].IsOnAir() && Vector3.Distance(pos, array[i].GetBulletPos()) < distance)
			{
				float num = Vector2Util.GetAngleBetweenVectors(v, array[i].GetBulletDirXZ()) - 180f;
				if (num <= angle)
				{
					bulletOwnerT = array[i].GetOwnerTransform();
					Vector3 pos2 = bulletOwnerT.position - pos;
					pos2 = Vector3Util.ApplyRandonOnAngleY(pos2, 45, 1f - hitProb);
					pos2.Normalize();
""", r"""		{
			if (array[i].IsOnAir() && Vector3.Distance(pos, array[i].GetBulletPos()) < distance)
			{
				// The shot travels towards the player. Compare its reverse bearing
				// with the facing direction, allowing roundoff at the edge of the cone.
				Vector2 incoming = -array[i].GetBulletDirXZ();
				Transform owner = array[i].GetOwnerTransform();
				if (owner && v.sqrMagnitude > 0f && incoming.sqrMagnitude > 0f
					&& Vector2.Angle(v, incoming) <= angle + 0.001f)
				{
					bulletOwnerT = owner;
					Vector3 pos2 = bulletOwnerT.position - pos;
					pos2 = Vector3Util.ApplyRandonOnAngleY(pos2, 45, 1f - hitProb);
					pos2.Normalize();
""")
        return source
    if name == "DroidStateMaster":
        source = once(source, r"""		}
		if (GetState() != "Death")
		{
			ChangeState("Death");
		}
	}
""", r"""		}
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
""")
        return source
    if name == "EnergyCharger":
        source = once(source, r"""
	private PlayerStateMaster _psm;

	private float _initialEnergyLeft;

	private float _initialLifeEnergy;

	private GuiHudManager _hudManager;

""", r"""
	private PlayerStateMaster _psm;

	private Collider _occupant;

	private GuiHudManager _hudManager;

""")
        source = once(source, r"""	{
		_insideCharger = false;
		_eneryLeft = eneryCharge;
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		if (gameObject != null)
		{
			_psm = gameObject.GetComponent(typeof(PlayerStateMaster)) as PlayerStateMaster;
		}
		if (marker != null)
		{
			marker.SetActiveRecursively(state: true);
""", r"""	{
		_insideCharger = false;
		_eneryLeft = eneryCharge;
		if (marker != null)
		{
			marker.SetActiveRecursively(state: true);
""")
        source = once(source, r"""		{
			return;
		}
		if (_psm == null)
		{
			GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
			if (gameObject != null)
			{
				_psm = gameObject.GetComponent(typeof(PlayerStateMaster)) as PlayerStateMaster;
			}
		}
		if (_psm == null)
		{
			return;
		}
		float num = Time.deltaTime * 100f / totalChargeInSecs;
		_eneryLeft -= num;
		energyChargerProg.SetChargerLevel(_eneryLeft, eneryCharge);
		_psm.lifeEnergy = (int)Mathf.Floor(_initialLifeEnergy + (_initialEnergyLeft - _eneryLeft));
		_psm.lifeEnergy = (int)Mathf.Clamp(_psm.lifeEnergy, 0f, _psm.GetMaxEnergy());
		energyTo(_psm.lifeEnergy);
		if ((float)_psm.lifeEnergy == _psm.GetMaxEnergy())
		{
			_insideCharger = false;
			chargerOn.SetActiveRecursively(state: false);
			if (_eneryLeft <= 0f)
			{
				marker.SetActiveRecursively(state: false);
			}
			stopEnergyGain();
			SoundManager.StopSound(_soundChannelIdx);
		}
		else if (_eneryLeft <= 0f)
		{
			_eneryLeft = 0f;
			energyChargerProg.SetChargerLevel(_eneryLeft, eneryCharge);
			_insideCharger = false;
			chargerOn.SetActiveRecursively(state: false);
			chargerOff.SetActiveRecursively(state: false);
			marker.SetActiveRecursively(state: false);
			SoundManager.StopSound(_soundChannelIdx);
			stopEnergyGain();
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		if (c.gameObject.tag != "Player" || !(_eneryLeft > 0f))
		{
			return;
		}
		if (_psm == null)
		{
			GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
			if (gameObject != null)
			{
				_psm = gameObject.GetComponent(typeof(PlayerStateMaster)) as PlayerStateMaster;
			}
		}
		if (_psm != null && (float)_psm.lifeEnergy < _psm.GetMaxEnergy())
		{
			chargerOff.SetActiveRecursively(state: false);
			chargerOn.SetActiveRecursively(state: true);
			_insideCharger = true;
			_initialEnergyLeft = _eneryLeft;
			_initialLifeEnergy = _psm.lifeEnergy;
			_soundChannelIdx = SoundManager.PlaySound(_psm.gameObject.transform.position, SndId.SND_ENERGY_CHARGER_LOOP);
			startEnergyGain();
		}
	}

	private void OnTriggerExit(Collider c)
	{
		_insideCharger = false;
		chargerOn.SetActiveRecursively(state: false);
		if (_eneryLeft > 0f)
		{
			chargerOff.SetActiveRecursively(state: true);
		}
		stopEnergyGain();
		SoundManager.StopSound(_soundChannelIdx);
	}

	private GuiHudManager getGuiHudManager()
""", r"""		{
			return;
		}
		if (!_occupant || !_psm || _psm.IsDead() || _psm.lifeEnergy >= _psm.GetMaxEnergy())
		{
			StopCharging();
			return;
		}
		if (Options.OnPause || Time.deltaTime <= 0f)
		{
			return;
		}

		// Only transfer whole points crossed this frame. The station keeps
		// fractional progress, and hits and pickups still affect current health.
		int remaining = Mathf.CeilToInt(_eneryLeft);
		int missing = (int)_psm.GetMaxEnergy() - _psm.lifeEnergy;
		float step = totalChargeInSecs > 0f ? Time.deltaTime * 100f / totalChargeInSecs : _eneryLeft;
		int reserve = Mathf.Max(0, remaining - missing);
		_eneryLeft = Mathf.Max(reserve, _eneryLeft - step);
		int gained = remaining - Mathf.CeilToInt(_eneryLeft);
		if (gained > 0)
		{
			_psm.lifeEnergy += gained;
			energyTo(_psm.lifeEnergy);
		}
		energyChargerProg.SetChargerLevel(_eneryLeft, eneryCharge);
		if (_eneryLeft <= 0f || _psm.lifeEnergy >= _psm.GetMaxEnergy())
		{
			StopCharging();
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		if (_insideCharger || _eneryLeft <= 0f || !c.CompareTag("Player")
			|| !c.TryGetComponent(out PlayerStateMaster player) || player.IsDead()
			|| player.lifeEnergy >= player.GetMaxEnergy())
		{
			return;
		}
		_psm = player;
		_occupant = c;
		_insideCharger = true;
		chargerOff.SetActiveRecursively(state: false);
		chargerOn.SetActiveRecursively(state: true);
		_soundChannelIdx = SoundManager.PlaySound(player.transform.position, SndId.SND_ENERGY_CHARGER_LOOP);
		startEnergyGain();
	}

	private void OnTriggerExit(Collider c)
	{
		if (_insideCharger && c == _occupant)
		{
			StopCharging();
		}
	}

	private void StopCharging()
	{
		_insideCharger = false;
		_occupant = null;
		_psm = null;
		chargerOn.SetActiveRecursively(state: false);
		chargerOff.SetActiveRecursively(state: _eneryLeft > 0f);
		if (_eneryLeft <= 0f && marker != null)
		{
			marker.SetActiveRecursively(state: false);
		}
		stopEnergyGain();
		SoundManager.StopSound(_soundChannelIdx);
		_soundChannelIdx = -1;
	}

	private GuiHudManager getGuiHudManager()
""")
        return source
    if name == "EnergyChargerProgress":
        source = once(source, r"""	{
		if (lights != null)
		{
			int num = Convert.ToInt32(energy * (float)lights.Length / maxEnergy);
			for (int i = 0; i < num; i++)
			{
				lights[i].GetComponent<Renderer>().material.color = lightOn;
""", r"""	{
		if (lights != null)
		{
			float fraction = maxEnergy > 0f ? Mathf.Clamp01(energy / maxEnergy) : 0f;
			int num = Convert.ToInt32(fraction * lights.Length);
			for (int i = 0; i < num; i++)
			{
				lights[i].GetComponent<Renderer>().material.color = lightOn;
""")
        return source
    if name == "GuiPauseManager":
        source = once(source, r"""using System;
using UnityEngine;

public class GuiPauseManager : MonoBehaviour
""", r"""using UnityEngine;

public class GuiPauseManager : MonoBehaviour
""")
        source = once(source, r"""
	public bool pAvailable;

	private int resetCheatsId;

	private int hideCheatsId;

	private GameObject gameCamera;

""", r"""
	public bool pAvailable;

	// Feedback belongs to the current code panel. Closing it cancels both actions.
	private float cheatFeedbackUntil = float.PositiveInfinity;

	private bool closeAfterFeedback;

	private GameObject gameCamera;

""")
        source = once(source, r"""		}
	}

	public void resetCheatsField(object sender, EventArgs args)
	{
		resetCheatsField();
		Interval.ClearInterval(resetCheatsId);
	}

	public void resetCheatsField()
	{
		cheatsMessage.text = "";
		cheatInputField.text = "";
		cheatsInputButton.MouseEnabled = true;
""", r"""		}
	}

	public void resetCheatsField()
	{
		cheatFeedbackUntil = float.PositiveInfinity;
		cheatsMessage.text = "";
		cheatInputField.text = "";
		cheatsInputButton.MouseEnabled = true;
""")
        source = once(source, r"""	{
		SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_CLICK);
		BroadcastMessage("comeFromColor", cheatsInputButton.name, SendMessageOptions.DontRequireReceiver);
		resetCheatsId = Interval.SetInterval(1.5f, resetCheatsField);
		bool accepted = CheatMaster.instance.CheckCheat(cheatInputField.text, out bool healLimitReached);
		if (accepted || healLimitReached)
		{
			cheatsMessage.text = healLimitReached ? "REHEAL LIMIT REACHED" : Strings.Get(StringConsts.CHEATCODE_ACTIVATED);
			hideCheatsId = Interval.SetInterval(1.5f, hideCheats);
		}
		else
		{
""", r"""	{
		SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_CLICK);
		BroadcastMessage("comeFromColor", cheatsInputButton.name, SendMessageOptions.DontRequireReceiver);
		cheatFeedbackUntil = Time.realtimeSinceStartup + 1.5f;
		bool accepted = CheatMaster.instance.CheckCheat(cheatInputField.text, out bool healLimitReached);
		closeAfterFeedback = accepted || healLimitReached;
		if (closeAfterFeedback)
		{
			cheatsMessage.text = healLimitReached ? "REHEAL LIMIT REACHED" : Strings.Get(StringConsts.CHEATCODE_ACTIVATED);
		}
		else
		{
""")
        source = once(source, r"""
	private void hideCheats()
	{
		cheatsButton.visible = true;
		cheatsPanel.visible = false;
		GuiParameters.allowFullScreen = true;
		pAvailable = true;
	}

	private void hideCheats(object sender, EventArgs args)
	{
		Interval.ClearInterval(hideCheatsId);
		hideCheats();
	}

	public void showPause()
""", r"""
	private void hideCheats()
	{
		cheatFeedbackUntil = float.PositiveInfinity;
		cheatsButton.visible = true;
		cheatsPanel.visible = false;
		GuiParameters.allowFullScreen = true;
		pAvailable = true;
	}

	public void showPause()
""")
        source = once(source, r"""
	public void hidePause()
	{
		Black.visible = false;
		Title.visible = false;
		Mission.visible = false;
""", r"""
	public void hidePause()
	{
		hideCheats();
		Black.visible = false;
		Title.visible = false;
		Mission.visible = false;
""")
        source = once(source, r"""
	private void Update()
	{
		if (cheatsPanel.visible && cheatsInputButton.MouseEnabled && Input.GetKeyDown(KeyCode.Return))
		{
			insertCheatcode();
""", r"""
	private void Update()
	{
		if (Time.realtimeSinceStartup >= cheatFeedbackUntil)
		{
			resetCheatsField();
			if (closeAfterFeedback) hideCheats();
		}
		if (cheatsPanel.visible && cheatsInputButton.MouseEnabled && Input.GetKeyDown(KeyCode.Return))
		{
			insertCheatcode();
""")
        return source
    if name == "GuiR2Progress":
        source = once(source, r"""		Invoke("hideArrow", 0f);
	}

	private void progressHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			if (gameCompleted)
			{
				if (characterNum == 1 || characterNum == 3)
				{
					GuiTooltip.instance.showTooltip(Strings.Get(StringConsts.BLUEPRINT_DESC), rightFromCursor: false);
				}
				else
				{
					GuiTooltip.instance.showTooltip(Strings.Get(StringConsts.BLUEPRINT_DESC), rightFromCursor: true);
				}
			}
			else if (characterNum == 1 || characterNum == 3)
			{
				GuiTooltip.instance.showTooltip(Strings.Get(StringConsts.PROGRESS_DESC), rightFromCursor: false);
			}
			else
			{
				GuiTooltip.instance.showTooltip(Strings.Get(StringConsts.PROGRESS_DESC), rightFromCursor: true);
			}
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			GuiTooltip.instance.hideTooltip();
			break;
		case MouseInteraction.MouseUp:
			if (gameCompleted)
			{
				switch (characterNum)
				{
				case 0:
					Application.OpenURL(ConfigParams.ObiWanDataPage);
					break;
				case 1:
					Application.OpenURL(ConfigParams.AnakinDataPage);
					break;
				case 2:
					Application.OpenURL(ConfigParams.AsajjDataPage);
					break;
				case 3:
					Application.OpenURL(ConfigParams.DookuDataPage);
					break;
				}
			}
			break;
		}
""", r"""		Invoke("hideArrow", 0f);
	}

	// The offline launcher has no original data pages. Keep the completion
	// reward in the game and use only this character's saved results.
	private string GetMissionRecord()
	{
		CharacterProgress hero = PlayerSession.characterPrg[characterNum];
		int gold = 0;
		int score = 0;
		foreach (LevelProgress level in hero.levelProgress)
		{
			if (level.GetAchievementType() == AchievementType.GOLD)
			{
				gold++;
			}
			score += level.levelScore;
		}
		return $"{Characters.GetFirstName(characterNum)} {Characters.GetLastName(characterNum)}\n" +
			$"MISSIONS {hero.GetWonLevelCount()}/15\nGOLD {gold}/15\nSCORE {score}";
	}

	private void progressHandle(object sender, MouseEventArgs args)
	{
		bool right = characterNum == 0 || characterNum == 2;
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			GuiTooltip.instance.showTooltip(gameCompleted ? "CLICK TO VIEW MISSION RECORD" :
				Strings.Get(StringConsts.PROGRESS_DESC), right);
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			GuiTooltip.instance.hideTooltip();
			break;
		case MouseInteraction.MouseUp:
			if (gameCompleted && characterNum >= 0 && characterNum < PlayerSession.characterPrg.Length)
			{
				GuiTooltip.instance.showTooltip(GetMissionRecord(), right);
			}
			break;
		}
""")
        return source
    if name == "GuiResultsWinManager":
        source = once(source, r"""		CrystalScore.score.text = ScoreManager.GetTotalItemsFinalScore().ToString();
		TimeScore.count.text = ScoreManager.GetTimer();
		TimeScore.score.text = ScoreManager.GetTimeScore().ToString();
		float accuracy = PlayerSession.characterPrg[PlayerSession.selectedCharacter].levelProgress[PlayerSession.currentPlayingLevel].GetAccuracy(ScoreManager.GetTotalItemsCount(), ScoreManager.GetTotalEnemiesKilledCount());
		AchievementType achievementType = PlayerSession.characterPrg[PlayerSession.selectedCharacter].levelProgress[PlayerSession.currentPlayingLevel].GetAchievementType(accuracy);
		int num = Convert.ToInt32(accuracy * 100f);
		if (num > 100)
		{
			num = 100;
		}
		AccuracyLabel.text = $"{num} %";
		MultiplierLabel.text = "x" + PlayerSession.characterPrg[PlayerSession.selectedCharacter].levelProgress[PlayerSession.currentPlayingLevel].GetMultiplier(achievementType);
		switch (achievementType)
		{
		default:
""", r"""		CrystalScore.score.text = ScoreManager.GetTotalItemsFinalScore().ToString();
		TimeScore.count.text = ScoreManager.GetTimer();
		TimeScore.score.text = ScoreManager.GetTimeScore().ToString();
		var level = PlayerSession.characterPrg[PlayerSession.selectedCharacter].levelProgress[PlayerSession.currentPlayingLevel];
		int items = ScoreManager.GetTotalItemsCount();
		int enemies = ScoreManager.GetTotalEnemiesKilledCount();
		AchievementType achievementType = level.GetAchievementType(level.GetAccuracy(items, enemies));
		AccuracyLabel.text = $"{level.GetAccuracyPercent(items, enemies)} %";
		MultiplierLabel.text = "x" + level.GetMultiplier(achievementType);
		switch (achievementType)
		{
		default:
""")
        return source
    if name == "LevelProgress":
        source = once(source, r"""		return (GetItemsAccuracy() + GetEnemiesAccuracy()) / 2f;
	}

	public float GetMultiplier()
	{
		switch (GetAchievementType())
""", r"""		return (GetItemsAccuracy() + GetEnemiesAccuracy()) / 2f;
	}

	// Count whole percentage points exactly. Rounding up can advertise an
	// unearned medal, while flooring a float can drop a whole point at 23%.
	public int GetAccuracyPercent(int items, int enemies)
	{
		var rooms = team == Team.REPUBLIC ? Levels.RoomsRep[levelIdx] : Levels.RoomsSep[levelIdx];
		long itemTotal = 0, enemyTotal = 0;
		foreach (var room in rooms)
		{
			itemTotal += room.totalNumberOfItems;
			enemyTotal += room.totalNumberOfEnemies;
		}
		if (itemTotal == 0 || enemyTotal == 0) return 0;
		long percent = 50 * (items * enemyTotal + enemies * itemTotal) / (itemTotal * enemyTotal);
		return (int)Math.Min(100, percent);
	}

	public float GetMultiplier()
	{
		switch (GetAchievementType())
""")
        source = once(source, r"""		{
			PlayerSession.SetUnlockFlag(0);
			levelScore = levelTotalScore;
			itemsCollected = ScoreManager.GetTotalItemsCount();
			enemiesKilled = ScoreManager.GetTotalEnemiesKilledCount();
			Debug.Log("[Lvl Progress] New highscore!");
		}
		else
""", r"""		{
			PlayerSession.SetUnlockFlag(0);
			levelScore = levelTotalScore;
			Debug.Log("[Lvl Progress] New highscore!");
		}
		else
""")
        source = once(source, r"""		for (int j = 0; j < 4; j++)
		{
			array2[j] = PlayerSession.IsCharacterAvailable(j);
		}
		won = true;
		bool[] array3 = new bool[15];
""", r"""		for (int j = 0; j < 4; j++)
		{
			array2[j] = PlayerSession.IsCharacterAvailable(j);
		}
		// Keep the best winning pair apart from the points record. Update it
		// after the rank snapshot so a replay that earns gold can promote us.
		int items = ScoreManager.GetTotalItemsCount();
		int enemies = ScoreManager.GetTotalEnemiesKilledCount();
		if (!won || GetAccuracy(items, enemies) > GetAccuracy())
		{
			itemsCollected = items;
			enemiesKilled = enemies;
		}
		won = true;
		bool[] array3 = new bool[15];
""")
        return source
    if name == "SoundManager":
        source = once(source, r"""
	private static SoundManager _instance;

	private static AudioSource[] _fx;

	private static AudioSource _music;

""", r"""
	private static SoundManager _instance;

	// The menu can still click even with all seven gameplay sources paused.
	private const int PauseMenuChannel = CHANNELS;

	private static AudioSource[] _fx;

	private static float[] _fxLevel;

	private static bool[] _pausedFx;

	private static AudioSource _music;

""")
        source = once(source, r"""	private static float _backgroundLevel = 1f;

	private static SoundProp _pendingMusic;

	private static void ApplyMusicVolume()
	{
""", r"""	private static float _backgroundLevel = 1f;

	private static SoundProp _pendingMusic;

	// Store authored gain including fade progress independently of both sliders.
	private static void SetFxLevel(int index, float level)
	{
		_fxLevel[index] = level;
		_fx[index].volume = level * FxVolume * MasterVolume;
	}

	private static void ApplyFxVolume()
	{
		if (_fx == null) return;
		for (int i = 0; i < _fx.Length; i++)
		{
			if (_fx[i]) SetFxLevel(i, _fxLevel[i]);
		}
	}

	private static void ApplyMusicVolume()
	{
""")
        source = once(source, r"""		}
		else
		{
			fade.audioSrc.volume = level;
		}
	}

""", r"""		}
		else
		{
			int index = Array.IndexOf(_fx, fade.audioSrc);
			if (index >= 0) SetFxLevel(index, level);
		}
	}

""")
        source = once(source, r"""		set
		{
			ConfigParams.masterVolume = value;
			ApplyMusicVolume();
			ApplyBackgroundVolume();
		}
""", r"""		set
		{
			ConfigParams.masterVolume = value;
			ApplyFxVolume();
			ApplyMusicVolume();
			ApplyBackgroundVolume();
		}
""")
        source = once(source, r"""		set
		{
			ConfigParams.fxVolume = value;
			for (int i = 0; i < 7; i++)
			{
				_fx[i].volume = value * MasterVolume;
			}
		}
	}

""", r"""		set
		{
			ConfigParams.fxVolume = value;
			ApplyFxVolume();
		}
	}

""")
        source = once(source, r"""		_music.playOnAwake = false;
		_background = base.gameObject.AddComponent(typeof(AudioSource)) as AudioSource;
		_background.playOnAwake = false;
		_fx = new AudioSource[7];
		for (int i = 0; i < 7; i++)
		{
			_fx[i] = base.gameObject.AddComponent(typeof(AudioSource)) as AudioSource;
			_fx[i].playOnAwake = false;
""", r"""		_music.playOnAwake = false;
		_background = base.gameObject.AddComponent(typeof(AudioSource)) as AudioSource;
		_background.playOnAwake = false;
		_fx = new AudioSource[CHANNELS + 1];
		_fxLevel = new float[_fx.Length];
		_pausedFx = new bool[CHANNELS];
		for (int i = 0; i < _fx.Length; i++)
		{
			_fx[i] = base.gameObject.AddComponent(typeof(AudioSource)) as AudioSource;
			_fx[i].playOnAwake = false;
""")
        source = once(source, r"""		{
			_background.Pause();
			_music.Pause();
			foreach (AudioSource fx in _fx) fx.Pause();
			return;
		}

""", r"""		{
			_background.Pause();
			_music.Pause();
			for (int i = 0; i < CHANNELS; i++)
			{
				// isPlaying becomes false on pause. Keep those channels reserved.
				_pausedFx[i] = _fx[i].isPlaying;
				if (_pausedFx[i]) _fx[i].Pause();
			}
			return;
		}

""")
        source = once(source, r"""		}
		_background.UnPause();
		_music.UnPause();
		foreach (AudioSource fx in _fx) fx.UnPause();
	}

	public static void PlayBackground(SndId sndId)
""", r"""		}
		_background.UnPause();
		_music.UnPause();
		for (int i = 0; i < CHANNELS; i++)
		{
			if (_pausedFx[i]) _fx[i].UnPause();
			_pausedFx[i] = false;
		}
	}

	public static void PlayBackground(SndId sndId)
""")
        source = once(source, r"""
	public static int PlaySound(SndId sndId)
	{
		if (Camera.current != null)
		{
			return PlaySound(Camera.current.transform.position, sndId);
		}
		return -1;
	}

	public static int PlaySound(Vector3 pos, SndId sndId)
""", r"""
	public static int PlaySound(SndId sndId)
	{
		// Map selection runs in Update, outside the rendering callback.
		if (!_instance) return -1;
		Camera camera = Camera.current ? Camera.current : Camera.main;
		return PlaySound(camera ? camera.transform.position : _instance.transform.position, sndId);
	}

	public static int PlaySound(Vector3 pos, SndId sndId)
""")
        source = once(source, r"""		return -1;
	}

	private static void playThisSoundOnSource(int idx, SoundProp sp, Vector3 pos)
	{
		_fx[idx].Stop();
		_fx[idx].clip = sp.audioClip;
		_fx[idx].loop = sp.loop;
		_fx[idx].volume = FxVolume * MasterVolume * ((float)sp.volume / 100f);
		_fx[idx].transform.position = pos;
		_fx[idx].Play();
	}

	private static int getChannelIdx(SoundProp sp)
	{
		for (int i = 0; i < 7; i++)
		{
			if (_fx[i].clip != null)
			{
				if (!_fx[i].isPlaying && _fx[i].clip != sp.audioClip)
				{
					return i;
				}
				continue;
			}
			return i;
		}
		for (int j = 0; j < 7; j++)
		{
			SoundProp soundPropByName = _soundList.getSoundPropByName(_fx[j].clip.name);
			if (sp.priority > soundPropByName.priority)
			{
				return j;
			}
		}
		for (int k = 0; k < 7; k++)
		{
			SoundProp soundPropByName2 = _soundList.getSoundPropByName(_fx[k].clip.name);
			if (sp.priority == soundPropByName2.priority)
			{
				return k;
			}
		}
		return -1;
	}

	public static void StopSound(int channelIdx)
	{
		if (channelIdx != -1 && channelIdx < 7 && _fx[channelIdx] != null && _fx[channelIdx].clip != null)
		{
			_fx[channelIdx].Stop();
		}
	}

""", r"""		return -1;
	}

	private static void playThisSoundOnSource(int idx, SoundProp sp, Vector3 pos, float level = 1f)
	{
		StopSound(idx);
		_fx[idx].clip = sp.audioClip;
		_fx[idx].loop = sp.loop;
		SetFxLevel(idx, level * sp.volume / 100f);
		_fx[idx].transform.position = pos;
		_fx[idx].Play();
	}

	private static int getChannelIdx(SoundProp sp)
	{
		if (_paused && (sp.id == SndId.SND_GUI_MOUSE_CLICK || sp.id == SndId.SND_GUI_MOUSE_OVER))
		{
			return PauseMenuChannel;
		}

		int lowerPriority = -1;
		int equalPriority = -1;
		for (int i = 0; i < CHANNELS; i++)
		{
			if (_pausedFx[i]) continue;
			if (!_fx[i].isPlaying || !_fx[i].clip) return i;
			SoundProp current = _soundList.getSoundPropByName(_fx[i].clip.name);
			if (current == null) continue;
			if (sp.priority > current.priority && lowerPriority < 0) lowerPriority = i;
			if (sp.priority == current.priority && equalPriority < 0) equalPriority = i;
		}
		return lowerPriority >= 0 ? lowerPriority : equalPriority;
	}

	public static void StopSound(int channelIdx)
	{
		if (_fx == null || channelIdx < 0 || channelIdx >= _fx.Length || !_fx[channelIdx]) return;
		if (channelIdx < CHANNELS) _pausedFx[channelIdx] = false;
		_fx[channelIdx].Stop();
		// A fade for an old clip must never silence a new occupant of the same slot.
		for (int i = _asFades.Count - 1; i >= 0; i--)
		{
			if (((FadeAudioSource)_asFades[i]).audioSrc == _fx[channelIdx]) _asFades.RemoveAt(i);
		}
	}

""")
        source = once(source, r"""		FadeAudioSource fadeAudioSource = new FadeAudioSource();
		fadeAudioSource.initialTime = Time.realtimeSinceStartup;
		fadeAudioSource.accumTime = 0f;
		fadeAudioSource.initialVolume = _fx[channelIdx].volume;
		fadeAudioSource.targetVolume = 0f;
		fadeAudioSource.audioSrc = _fx[channelIdx];
		fadeAudioSource.fadeInSecs = inSecs;
""", r"""		FadeAudioSource fadeAudioSource = new FadeAudioSource();
		fadeAudioSource.initialTime = Time.realtimeSinceStartup;
		fadeAudioSource.accumTime = 0f;
		fadeAudioSource.initialVolume = _fxLevel[channelIdx];
		fadeAudioSource.targetVolume = 0f;
		fadeAudioSource.audioSrc = _fx[channelIdx];
		fadeAudioSource.fadeInSecs = inSecs;
""")
        source = once(source, r"""		int channelIdx = getChannelIdx(soundProp);
		if (channelIdx != -1)
		{
			if (Camera.current != null)
			{
				_fx[channelIdx].transform.position = Camera.current.transform.position;
			}
			_fx[channelIdx].clip = soundProp.audioClip;
			_fx[channelIdx].loop = soundProp.loop;
			_fx[channelIdx].volume = 0f;
			_fx[channelIdx].Play();
			FadeAudioSource fadeAudioSource = new FadeAudioSource();
			fadeAudioSource.initialTime = Time.realtimeSinceStartup;
			fadeAudioSource.accumTime = 0f;
			fadeAudioSource.initialVolume = 0f;
			fadeAudioSource.targetVolume = FxVolume * MasterVolume * ((float)soundProp.volume / 100f);
			fadeAudioSource.audioSrc = _fx[channelIdx];
			fadeAudioSource.fadeInSecs = inSecs;
			if (cbfn != null)
""", r"""		int channelIdx = getChannelIdx(soundProp);
		if (channelIdx != -1)
		{
			Vector3 position = Camera.current ? Camera.current.transform.position : _instance.transform.position;
			playThisSoundOnSource(channelIdx, soundProp, position, 0f);
			FadeAudioSource fadeAudioSource = new FadeAudioSource();
			fadeAudioSource.initialTime = Time.realtimeSinceStartup;
			fadeAudioSource.accumTime = 0f;
			fadeAudioSource.initialVolume = 0f;
			fadeAudioSource.targetVolume = soundProp.volume / 100f;
			fadeAudioSource.audioSrc = _fx[channelIdx];
			fadeAudioSource.fadeInSecs = inSecs;
			if (cbfn != null)
""")
        source = once(source, r"""	{
		StopMusic();
		StopBackground();
		_asFades.Clear();
		_fadeOutAllSoundsCallback = null;
		_fadingAllSounds = false;
""", r"""	{
		StopMusic();
		StopBackground();
		for (int i = 0; i < CHANNELS; i++) StopSound(i);
		_asFades.Clear();
		_fadeOutAllSoundsCallback = null;
		_fadingAllSounds = false;
""")
        source = once(source, r"""		{
			_music.Stop();
		}
		for (int i = 0; i < 7; i++)
		{
			if (_fx != null && _fx[i] != null)
			{
				_fx[i].Stop();
			}
		}
	}

""", r"""		{
			_music.Stop();
		}
		if (_fx != null)
		{
			for (int i = 0; i < _fx.Length; i++) StopSound(i);
		}
	}

""")
        source = once(source, r"""		_asFades.Clear();
		FadeOutMusic(inSecs, null);
		FadeOutBackground(inSecs, null);
		for (int i = 0; i < 7; i++)
		{
			if (_fx[i].isPlaying)
			{
""", r"""		_asFades.Clear();
		FadeOutMusic(inSecs, null);
		FadeOutBackground(inSecs, null);
		for (int i = 0; i < _fx.Length; i++)
		{
			if (_fx[i].isPlaying)
			{
""")
        return source
    return source
