using System;
using System.Collections;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
	public const int CHANNELS = 7;

	private static SoundManager _instance;

	private static AudioSource[] _fx;

	private static AudioSource _music;

	private static AudioSource _background;

	private static SoundList _soundList;

	private static float _fxVolume;

	private static float _backgroundVolume;

	private static float _masterVolume;

	private static float _musicVolume;

	private static SoundManagerCallback _fadeOutAllSoundsCallback;

	private static bool _fadingAllSounds;

	private static ArrayList _asFades = new ArrayList();

	private static SoundProp _currentBackgroundSndProp = null;

	private static SoundProp _currentMusicSndProp = null;

	public static float MasterVolume
	{
		get
		{
			return ConfigParams.masterVolume;
		}
		set
		{
			ConfigParams.masterVolume = value;
		}
	}

	public static float BackgroundVolume
	{
		get
		{
			return ConfigParams.backgroundVolume;
		}
		set
		{
			ConfigParams.backgroundVolume = value;
			_background.volume = value * MasterVolume * ((_currentBackgroundSndProp == null) ? 1f : ((float)_currentBackgroundSndProp.volume / 100f));
		}
	}

	public static float MusicVolume
	{
		get
		{
			return ConfigParams.musicVolume;
		}
		set
		{
			ConfigParams.musicVolume = value;
			_music.volume = value * MasterVolume * ((_currentMusicSndProp == null) ? 1f : ((float)_currentMusicSndProp.volume / 100f));
		}
	}

	public static float FxVolume
	{
		get
		{
			return ConfigParams.fxVolume;
		}
		set
		{
			ConfigParams.fxVolume = value;
			for (int i = 0; i < 7; i++)
			{
				_fx[i].volume = value * MasterVolume;
			}
		}
	}

	private void Awake()
	{
		_instance = this;
		_soundList = GetComponent(typeof(SoundList)) as SoundList;
	}

	private void Start()
	{
		_music = base.gameObject.AddComponent(typeof(AudioSource)) as AudioSource;
		_music.playOnAwake = false;
		_background = base.gameObject.AddComponent(typeof(AudioSource)) as AudioSource;
		_background.playOnAwake = false;
		_fx = new AudioSource[7];
		for (int i = 0; i < 7; i++)
		{
			_fx[i] = base.gameObject.AddComponent(typeof(AudioSource)) as AudioSource;
			_fx[i].playOnAwake = false;
		}
		MasterVolume = 1f;
		BackgroundVolume = 1f;
		MusicVolume = 1f;
		FxVolume = 1f;
		_music.volume = ConfigParams.musicVolume * MasterVolume;
		_background.volume = ConfigParams.backgroundVolume * MasterVolume;
		_fadingAllSounds = false;
	}

	private void OnEnable()
	{
		_instance = this;
	}

	private void OnDisable()
	{
		StopAll();
	}

	private void Update()
	{
		if (_soundList == null)
		{
			_soundList = base.gameObject.GetComponent(typeof(SoundList)) as SoundList;
		}
		if (Camera.current != null)
		{
			_music.transform.position = Camera.current.transform.position;
			_background.transform.position = Camera.current.transform.position;
		}
		foreach (FadeAudioSource asFade in _asFades)
		{
			asFade.accumTime = Time.realtimeSinceStartup - asFade.initialTime;
			float num = asFade.targetVolume - asFade.initialVolume;
			float num2 = num * (asFade.accumTime / asFade.fadeInSecs);
			asFade.audioSrc.volume = asFade.initialVolume + num2;
			if (asFade.accumTime >= asFade.fadeInSecs)
			{
				asFade.audioSrc.volume = asFade.targetVolume;
				if (asFade.fnCb != null)
				{
					asFade.fnCb();
				}
				_asFades.Remove(asFade);
				return;
			}
		}
		if (_fadingAllSounds && _asFades.Count == 0 && _fadeOutAllSoundsCallback != null)
		{
			_fadeOutAllSoundsCallback();
			_fadeOutAllSoundsCallback = null;
		}
	}

	public static void PauseAll(bool pauseThem)
	{
		if (pauseThem)
		{
			_background.Pause();
			_music.Pause();
			for (int i = 0; i < 7; i++)
			{
				_fx[i].Pause();
			}
			foreach (FadeAudioSource asFade in _asFades)
			{
				asFade.audioSrc.volume = asFade.targetVolume;
			}
			_asFades.Clear();
			return;
		}
		if (_background.time > 0f)
		{
			_background.Play();
		}
		if (_music.time > 0f)
		{
			_music.Play();
		}
		for (int j = 0; j < 7; j++)
		{
			if (_fx[j].time > 0f)
			{
				_fx[j].Play();
			}
		}
	}

	public static void PlayBackground(SndId sndId)
	{
		SoundProp soundProp = _soundList.GetSoundProp(sndId);
		if (soundProp != null)
		{
			_currentBackgroundSndProp = soundProp;
			if (Camera.current != null)
			{
				_background.transform.position = Camera.current.transform.position;
			}
			_background.clip = soundProp.audioClip;
			_background.loop = soundProp.loop;
			_background.volume = BackgroundVolume * MasterVolume * ((float)soundProp.volume / 100f);
			_background.Play();
		}
	}

	public static void StopBackground()
	{
		_background.Stop();
	}

	public static void PlayMusic(SndId sndId)
	{
		PlayMusic(sndId, fadeOutCurrent: false);
	}

	public static void PlayMusic(SndId sndId, bool fadeOutCurrent)
	{
		if (_instance == null)
		{
			return;
		}
		SoundProp soundProp = _soundList.GetSoundProp(sndId);
		if (soundProp != null)
		{
			_currentMusicSndProp = soundProp;
			if (fadeOutCurrent && _music.isPlaying)
			{
				FadeOutMusic(1f, playMusicAfterFadeOut);
			}
			else
			{
				playMusicAfterFadeOut();
			}
		}
	}

	public static bool IsPlayingMusic(SndId sound)
	{
		return _music && _music.isPlaying && _currentMusicSndProp != null && _currentMusicSndProp.id == sound;
	}

	public static bool IsPlayingMusic()
	{
		return _music.isPlaying;
	}

	private static void playMusicAfterFadeOut()
	{
		if (Camera.current != null)
		{
			_music.transform.position = Camera.current.transform.position;
		}
		_music.clip = _currentMusicSndProp.audioClip;
		_music.loop = _currentMusicSndProp.loop;
		_music.volume = MusicVolume * MasterVolume * ((float)_currentMusicSndProp.volume / 100f);
		_music.Play();
	}

	public static void StopMusic()
	{
		_music.Stop();
	}

	public static void FadeOutMusic(float inSecs, SoundManagerCallback cbfn)
	{
		FadeAudioSource fadeAudioSource = new FadeAudioSource();
		fadeAudioSource.initialTime = Time.realtimeSinceStartup;
		fadeAudioSource.accumTime = 0f;
		fadeAudioSource.initialVolume = _music.volume;
		fadeAudioSource.targetVolume = 0f;
		fadeAudioSource.audioSrc = _music;
		fadeAudioSource.fadeInSecs = inSecs;
		fadeAudioSource.fnCb = (SoundManagerCallback)Delegate.Combine(fadeAudioSource.fnCb, cbfn);
		_asFades.Add(fadeAudioSource);
	}

	public static void FadeInMusic(SndId sndId, float inSecs, SoundManagerCallback cbfn)
	{
		SoundProp soundProp = _soundList.GetSoundProp(sndId);
		if (soundProp != null)
		{
			_currentMusicSndProp = soundProp;
			if (Camera.current != null)
			{
				_music.transform.position = Camera.current.transform.position;
			}
			_music.clip = soundProp.audioClip;
			_music.loop = soundProp.loop;
			_music.volume = 0f;
			_music.Play();
			FadeAudioSource fadeAudioSource = new FadeAudioSource();
			fadeAudioSource.initialTime = Time.realtimeSinceStartup;
			fadeAudioSource.accumTime = 0f;
			fadeAudioSource.initialVolume = 0f;
			fadeAudioSource.targetVolume = MusicVolume * MasterVolume * ((float)soundProp.volume / 100f);
			fadeAudioSource.audioSrc = _music;
			fadeAudioSource.fadeInSecs = inSecs;
			if (cbfn != null)
			{
				fadeAudioSource.fnCb = (SoundManagerCallback)Delegate.Combine(fadeAudioSource.fnCb, cbfn);
			}
			else
			{
				fadeAudioSource.fnCb = null;
			}
			_asFades.Add(fadeAudioSource);
		}
	}

	public static void FadeOutBackground(float inSecs, SoundManagerCallback cbfn)
	{
		FadeAudioSource fadeAudioSource = new FadeAudioSource();
		fadeAudioSource.initialTime = Time.realtimeSinceStartup;
		fadeAudioSource.accumTime = 0f;
		fadeAudioSource.initialVolume = _background.volume;
		fadeAudioSource.targetVolume = 0f;
		fadeAudioSource.audioSrc = _background;
		fadeAudioSource.fadeInSecs = inSecs;
		fadeAudioSource.fnCb = (SoundManagerCallback)Delegate.Combine(fadeAudioSource.fnCb, cbfn);
		_asFades.Add(fadeAudioSource);
	}

	public static int PlaySound(SndId sndId)
	{
		if (Camera.current != null)
		{
			return PlaySound(Camera.current.transform.position, sndId);
		}
		return -1;
	}

	public static int PlaySound(Vector3 pos, SndId sndId)
	{
		if (_fx == null)
		{
			return -1;
		}
		SoundProp soundProp = _soundList.GetSoundProp(sndId);
		if (soundProp != null)
		{
			if (soundProp.type == SndType.SND_FX)
			{
				int channelIdx = getChannelIdx(soundProp);
				if (channelIdx != -1)
				{
					playThisSoundOnSource(channelIdx, soundProp, pos);
					return channelIdx;
				}
				Debug.Log("All audiosource are busy. Cannot play sound: " + soundProp.name);
			}
			else
			{
				Debug.Log($"Trying to play a sound that is not a FX ({soundProp.name})");
			}
		}
		return -1;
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

	public static void FadeOutSound(int channelIdx, float inSecs, SoundManagerCallback cbfn)
	{
		FadeAudioSource fadeAudioSource = new FadeAudioSource();
		fadeAudioSource.initialTime = Time.realtimeSinceStartup;
		fadeAudioSource.accumTime = 0f;
		fadeAudioSource.initialVolume = _fx[channelIdx].volume;
		fadeAudioSource.targetVolume = 0f;
		fadeAudioSource.audioSrc = _fx[channelIdx];
		fadeAudioSource.fadeInSecs = inSecs;
		fadeAudioSource.fnCb = (SoundManagerCallback)Delegate.Combine(fadeAudioSource.fnCb, cbfn);
		_asFades.Add(fadeAudioSource);
	}

	public static void FadeInSound(SndId sndId, float inSecs, SoundManagerCallback cbfn)
	{
		SoundProp soundProp = _soundList.GetSoundProp(sndId);
		if (soundProp == null)
		{
			return;
		}
		int channelIdx = getChannelIdx(soundProp);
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
			{
				fadeAudioSource.fnCb = (SoundManagerCallback)Delegate.Combine(fadeAudioSource.fnCb, cbfn);
			}
			else
			{
				fadeAudioSource.fnCb = null;
			}
			_asFades.Add(fadeAudioSource);
		}
	}

	public static void StopAll()
	{
		if ((bool)_background)
		{
			_background.Stop();
		}
		if ((bool)_music)
		{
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

	public static void FadeOutAll(float inSecs, SoundManagerCallback cbfn)
	{
		foreach (FadeAudioSource asFade in _asFades)
		{
			asFade.audioSrc.volume = asFade.targetVolume;
		}
		_asFades.Clear();
		FadeOutMusic(inSecs, null);
		FadeOutBackground(inSecs, null);
		for (int i = 0; i < 7; i++)
		{
			if (_fx[i].isPlaying)
			{
				FadeOutSound(i, inSecs, null);
			}
		}
		_fadingAllSounds = true;
		_fadeOutAllSoundsCallback = (SoundManagerCallback)Delegate.Combine(_fadeOutAllSoundsCallback, cbfn);
	}

	public static AudioSource GetChannelById(int id)
	{
		return _fx[id];
	}
}
