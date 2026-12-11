using UnityEngine;

public class SoundProp
{
	public SndId id;

	public SndType type;

	public string name;

	public int priority;

	public AudioClip audioClip;

	public bool loop;

	public int volume;

	public SoundProp(SndId pId, string pName, int pPriority)
	{
		id = pId;
		name = pName;
		priority = pPriority;
		type = SndType.SND_FX;
		loop = false;
		volume = 100;
	}

	public SoundProp(SndId pId, string pName, int pPriority, int vol)
	{
		id = pId;
		name = pName;
		priority = pPriority;
		type = SndType.SND_FX;
		loop = false;
		volume = vol;
	}

	public SoundProp(SndId pId, string pName, int pPriority, bool playInLoop, SndType pType)
	{
		id = pId;
		name = pName;
		priority = pPriority;
		type = pType;
		loop = playInLoop;
		volume = 100;
	}

	public SoundProp(SndId pId, string pName, int pPriority, bool playInLoop, SndType pType, int vol)
	{
		id = pId;
		name = pName;
		priority = pPriority;
		type = pType;
		loop = playInLoop;
		volume = vol;
	}
}
