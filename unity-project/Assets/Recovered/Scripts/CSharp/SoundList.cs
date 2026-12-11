using System;
using System.Collections;
using System.Xml;
using UnityEngine;

public class SoundList : MonoBehaviour
{
	private SoundProp[] sounds = new SoundProp[103]
	{
		new SoundProp(SndId.SND_FALL_DROID, "DroidFallV2", 1, 60),
		new SoundProp(SndId.SND_FALL_TROOPER, "TrooperFall", 2, 50),
		new SoundProp(SndId.SND_LASER_FIRE, "Laser_Fire", 1, 60),
		new SoundProp(SndId.SND_LASER_HIT_HUMAN, "Laser_Hit", 2, 70),
		new SoundProp(SndId.SND_LS_HIT_DROID, "LS_hit_droid", 1, 70),
		new SoundProp(SndId.SND_LS_HIT_LASER_1, "LS_Rebote1", 2, 60),
		new SoundProp(SndId.SND_PICK_RED_CRYSTAL, "CrBlue", 1, 30),
		new SoundProp(SndId.SND_LS_HIT_LASER_3, "LS_Rebote3", 2, 70),
		new SoundProp(SndId.SND_DUMMY_4, "CrBlue", 1, 0),
		new SoundProp(SndId.SND_LS_MOTION_2, "Saber_A2", 1, 70),
		new SoundProp(SndId.SND_DUMMY_5, "CrBlue", 1, 0),
		new SoundProp(SndId.SND_PICK_ITEM, "CrPurple", 1, 60),
		new SoundProp(SndId.SND_DUMMY_3, "CrBlue", 1, 0),
		new SoundProp(SndId.SND_BLUE_CRYSTAL_PICK, "BlueCrystalV3", 1, 70),
		new SoundProp(SndId.SND_DUMMY_6, "CrBlue", 1, 0),
		new SoundProp(SndId.SND_DASH_ATTACK, "DashAttackV2", 1, 70),
		new SoundProp(SndId.SND_DUMMY_7, "CrBlue", 1, 0),
		new SoundProp(SndId.SND_DUMMY_8, "CrBlue", 1, 0),
		new SoundProp(SndId.SND_FORCE_BLOWING_UP, "ForceBlowingUp", 1, 70),
		new SoundProp(SndId.SND_FORCE_END, "ForceEnd", 1, 70),
		new SoundProp(SndId.SND_FORCE_LOOP, "ForceLoop", 1, 70),
		new SoundProp(SndId.SND_FORCE_START, "ForceStart", 1, 70),
		new SoundProp(SndId.SND_DUMMY_2, "CrBlue", 1, 0),
		new SoundProp(SndId.SND_DUMMY_9, "CrBlue", 1, 0),
		new SoundProp(SndId.SND_SABER_A1, "Saber A1v2", 1, 70),
		new SoundProp(SndId.SND_SABER_A2, "Saber A2v2", 1, 70),
		new SoundProp(SndId.SND_SABER_A3, "Saber A3v2", 1, 70),
		new SoundProp(SndId.SND_SABER_B1, "Saber B1", 1, 70),
		new SoundProp(SndId.SND_SABER_B2, "Saber B2", 1, 70),
		new SoundProp(SndId.SND_SABER_B3, "Saber B3", 1, 70),
		new SoundProp(SndId.SND_SABER_C1, "Saber C1", 1, 70),
		new SoundProp(SndId.SND_SABER_C2, "Saber C2", 1, 70),
		new SoundProp(SndId.SND_SABER_C3, "Saber C3", 1, 70),
		new SoundProp(SndId.SND_SABER_OFF, "SaberOffj", 1, 55),
		new SoundProp(SndId.SND_SABER_ON, "SaberOnj", 1, 55),
		new SoundProp(SndId.SND_MUSIC_COMBAT_V3LM, "MusicCombatV3LM", 1, playInLoop: false, SndType.SND_MUSIC, 70),
		new SoundProp(SndId.SND_MUSIC_EXPLORATION_BRIGHT_SIDE_V2, "MusicExplorationBrightSideV3", 1, playInLoop: false, SndType.SND_MUSIC, 70),
		new SoundProp(SndId.SND_MUSIC_EXPLORATION_DARK_SIDE, "MusicExplorationDarkSide", 1, playInLoop: false, SndType.SND_MUSIC, 70),
		new SoundProp(SndId.SND_AVATAR_FALLS, "AvatarFalls", 1, 70),
		new SoundProp(SndId.SND_DUMMY_10, "CrBlue", 1, 0),
		new SoundProp(SndId.SND_CHARACTER_FALL, "CharacterFall", 1, 70),
		new SoundProp(SndId.SND_DOOR_CLOSES, "DoorCloses", 1, 70),
		new SoundProp(SndId.SND_DOOR_LOCK_OPENS, "DoorLockOpens", 1, 70),
		new SoundProp(SndId.SND_DOOR_LOCKS, "DoorLocks", 1, 70),
		new SoundProp(SndId.SND_DOOR_OPENS, "DoorOpens", 1, 70),
		new SoundProp(SndId.SND_DUMMY_11, "CrBlue", 1, 0),
		new SoundProp(SndId.SND_DUMMY_12, "CrBlue", 1, 0),
		new SoundProp(SndId.SND_DUMMY_13, "CrBlue", 1, 0),
		new SoundProp(SndId.SND_DUMMY_14, "CrBlue", 1, 0),
		new SoundProp(SndId.SND_DUMMY_15, "CrBlue", 1, 70),
		new SoundProp(SndId.SND_EXPLOSION_MEDIUM, "ExplosionMed", 1, 100),
		new SoundProp(SndId.SND_EXPLOSION_SMALL, "ExplosionSmall", 1, 70),
		new SoundProp(SndId.SND_JUMP, "Jump", 1, 45),
		new SoundProp(SndId.SND_JUMP_DOUBLE, "JumpDouble", 1, 45),
		new SoundProp(SndId.SND_DUMMY_16, "CrBlue", 1, 0),
		new SoundProp(SndId.SND_SHIP_INTERIOR_LOOP, "ShipInteriorLoop", 1, playInLoop: true, SndType.SND_MUSIC, 20),
		new SoundProp(SndId.SND_TROOPER_FIRE, "TrooperFire", 1, 70),
		new SoundProp(SndId.SND_DUMMY_17, "CrBlue", 1, 0),
		new SoundProp(SndId.SND_DUMMY_18, "CrBlue", 1, 0),
		new SoundProp(SndId.SND_DUMMY_19, "CrBlue", 1, 0),
		new SoundProp(SndId.SND_MUSIC_OBJECTIVE, "ObjectiveV2", 1, 100),
		new SoundProp(SndId.SND_ENERGY_CHARGER_LOOP, "EnergyChargeLoopV2", 1, playInLoop: true, SndType.SND_FX, 70),
		new SoundProp(SndId.SND_ANAKIN_SELECTED, "AnakinV3", 1, playInLoop: false, SndType.SND_FX, 70),
		new SoundProp(SndId.SND_ASSAJ_SELECTED, "Assaj", 1, playInLoop: false, SndType.SND_FX, 70),
		new SoundProp(SndId.SND_DOOKU_SELECTED, "Dooku", 1, playInLoop: false, SndType.SND_FX, 70),
		new SoundProp(SndId.SND_PLASMA_ELEVATOR_LOOP, "PlasmaElevatorLoop", 1, playInLoop: true, SndType.SND_FX, 60),
		new SoundProp(SndId.SND_SABER_HIT_1, "SaberHit1", 1, 70),
		new SoundProp(SndId.SND_SABER_HIT_2, "SaberHit2", 1, 70),
		new SoundProp(SndId.SND_TRIVIA_MOUSE_OVER, "CrBlue", 1, 70),
		new SoundProp(SndId.SND_TRIVIA_RIGHT, "CrBlue", 1, 70),
		new SoundProp(SndId.SND_TRIVIA_WRONG, "CrBlue", 1, 70),
		new SoundProp(SndId.SND_TURRET_DOWN, "TurretDown", 1, 50),
		new SoundProp(SndId.SND_TURRET_FIRE, "TurretFire", 1, 50),
		new SoundProp(SndId.SND_TURRET_UP, "TurretUp", 1, 50),
		new SoundProp(SndId.SND_FULL_RETREAT, "FullRetreat", 1, 90),
		new SoundProp(SndId.SND_LOOK_SIR, "LookSir", 1, 90),
		new SoundProp(SndId.SND_ROGER_ROGER, "RogerRoger", 1, 90),
		new SoundProp(SndId.SND_UH_OH, "UhOh", 1, 90),
		new SoundProp(SndId.SND_YES_SIR, "YesSir", 1, 90),
		new SoundProp(SndId.SND_ENEMY_CRYSTAL, "EnemyCrystal", 1, 0),
		new SoundProp(SndId.SND_LOBBY_LOOP, "LobbyLoop", 1, playInLoop: true, SndType.SND_MUSIC, 20),
		new SoundProp(SndId.SND_BLUE_CRYSTAL, "Game_Blue Crystal", 1, 70),
		new SoundProp(SndId.SND_BRIDGE, "Game_Bridge", 1, 70),
		new SoundProp(SndId.SND_OVER_CHARACTER, "GUI_Over Characters", 1, 70),
		new SoundProp(SndId.SND_DUMMY_20, "CrBlue", 1, 0),
		new SoundProp(SndId.SND_OBI_WAN_SELECTED, "GUI_Obi-Wan_I Have a bad feeling", 1, playInLoop: false, SndType.SND_FX, 70),
		new SoundProp(SndId.SND_GUI_MOUSE_OVER, "GUI_Mouse Over", 1, 70),
		new SoundProp(SndId.SND_GUI_MOUSE_CLICK, "GUI_Mouse Click", 1, 70),
		new SoundProp(SndId.SND_GUI_PAN_LEFT_RITE, "GUI_Pan_LR", 1, 70),
		new SoundProp(SndId.SND_GUI_PAN_IN_OUT, "GUI_Pan_InOut", 1, 100),
		new SoundProp(SndId.SND_SCORE_DISPLAY, "ScoreDisplay", 1, 50),
		new SoundProp(SndId.SND_SPLASH, "splash_music", 1, playInLoop: false, SndType.SND_MUSIC, 70),
		new SoundProp(SndId.SND_MISSION_COMPLETE, "VictoryCorto", 1, playInLoop: false, SndType.SND_MUSIC, 100),
		new SoundProp(SndId.SND_MISSION_FAIL, "Mission Failed", 1, playInLoop: false, SndType.SND_MUSIC, 100),
		new SoundProp(SndId.SND_MISSION_COMPLETE_DARK, "Victory Dark Side", 1, playInLoop: false, SndType.SND_MUSIC, 90),
		new SoundProp(SndId.SND_GALAXY_MISSION_SELECT, "GUI_Galaxy_MisionSelect", 1, 70),
		new SoundProp(SndId.SND_GALAXY_POPUP, "GUI_Galaxy_Popup", 1, 100),
		new SoundProp(SndId.SND_GALAXY_SHIPUP, "GUI_Galaxy_Shipup", 1, 80),
		new SoundProp(SndId.SND_GALAXY_STARTGAME, "GUI_Galaxy_StartGame", 1, 80),
		new SoundProp(SndId.SND_MISSION_1, "GUI_Mission1", 1, 80),
		new SoundProp(SndId.SND_MISSION_2_LIFE, "GUI_Mission2_Life", 1, 80),
		new SoundProp(SndId.SND_MISSION_3_TOTAL, "GUI_Mission3_Total", 1, 80),
		new SoundProp(SndId.SND_PLANET_INTERIOR_LOOP, "WorldAmbienceLoop", 1, playInLoop: true, SndType.SND_MUSIC, 40)
	};

	public AudioClip[] soundClips;

	private bool _reloadingSounds;

	private float _startTime;

	private void Start()
	{
		for (int i = 0; i < soundClips.Length; i++)
		{
			SoundProp soundPropByName = getSoundPropByName(soundClips[i].name);
			if (soundPropByName != null)
			{
				soundPropByName.audioClip = soundClips[i];
			}
			else
			{
				Debug.LogWarning($"Cannot find the sound {soundClips[i].name} on the array list of sounds.");
			}
		}
		if (Application.platform == RuntimePlatform.OSXPlayer)
		{
			parseXMLSoundList();
		}
	}

	private void Update()
	{
		if (Input.GetKeyUp(KeyCode.R))
		{
			_reloadingSounds = true;
			_startTime = Time.realtimeSinceStartup;
			parseXMLSoundList();
		}
	}

	private void OnGUI()
	{
		if (_reloadingSounds)
		{
			if (Time.realtimeSinceStartup - _startTime < 2f)
			{
				Rect position = new Rect(Screen.width - 200, 20f, 200f, 22f);
				GUI.Label(position, "Sound clips volumes were updated");
			}
			else
			{
				_reloadingSounds = false;
			}
		}
	}

	private void parseXMLSoundList()
	{
		string path = Application.isEditor
			? System.IO.Path.Combine(Application.dataPath, "../Deploy/soundlist.xml")
			: "soundlist.xml";
		if (!System.IO.File.Exists(path))
		{
			_reloadingSounds = false;
			return;
		}
		XmlTextReader xmlTextReader = new XmlTextReader(path);
		Hashtable hashtable = new Hashtable();
		while (xmlTextReader.Read())
		{
			string text = xmlTextReader.Name;
			XmlNodeType nodeType = xmlTextReader.NodeType;
			if (nodeType != XmlNodeType.Element)
			{
				continue;
			}
			string text2 = text;
			if (text2 == null)
			{
				continue;
			}
			text2 = string.IsInterned(text2);
			if ((object)text2 != "soundclip")
			{
				continue;
			}
			if (xmlTextReader.HasAttributes)
			{
				hashtable.Clear();
				for (int i = 0; i < xmlTextReader.AttributeCount; i++)
				{
					xmlTextReader.MoveToAttribute(i);
					hashtable.Add(xmlTextReader.Name, xmlTextReader.Value);
				}
			}
			setVolumeToClip(hashtable["name"].ToString(), Convert.ToInt32(hashtable["volume"]));
		}
		xmlTextReader.Close();
	}

	private void setVolumeToClip(string clipName, int volume)
	{
		for (int i = 0; i < sounds.Length; i++)
		{
			if (string.Compare(sounds[i].name, clipName, ignoreCase: true) == 0)
			{
				sounds[i].volume = volume;
				return;
			}
		}
		Debug.Log("Sound Clip Not Found. clipName: " + clipName);
	}

	public SoundProp getSoundPropByName(string name)
	{
		for (int i = 0; i < sounds.Length; i++)
		{
			if (string.Compare(name, sounds[i].name, ignoreCase: true) == 0)
			{
				return sounds[i];
			}
		}
		return null;
	}

	public SoundProp GetSoundProp(SndId sndId)
	{
		return sounds[(int)sndId];
	}
}
