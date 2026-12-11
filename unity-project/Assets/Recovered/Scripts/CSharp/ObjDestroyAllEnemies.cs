using UnityEngine;

public class ObjDestroyAllEnemies : MonoBehaviour, ILevelObjective
{
	private const float checkAtEverySecs = 1f;

	public Team sideToCheckDeathOfNPC;

	public StringConsts tipAtDone;

	private float _accumTime;

	private bool _playOnce;

	private void Start()
	{
		_accumTime = 0f;
		_playOnce = false;
	}

	private void Update()
	{
		_accumTime += Time.deltaTime;
		if (!(_accumTime >= 1f) || _playOnce)
		{
			return;
		}
		if (CharacterManager.AreAllDeath(sideToCheckDeathOfNPC))
		{
			LevelData.objectiveComplete = true;
			if (!_playOnce)
			{
				SoundManager.FadeOutMusic(1f, OnAllSoundsStopped);
				_playOnce = true;
			}
			if (tipAtDone != StringConsts.NOT_DEF)
			{
				GuiHudTooltip.instance.showTooltip(Strings.Get(tipAtDone));
			}
		}
		_accumTime = 0f;
	}

	public void OnAllSoundsStopped()
	{
		SoundManager.PlaySound(base.transform.position, SndId.SND_MUSIC_OBJECTIVE);
	}

	public ObjectiveType GetObjectiveType()
	{
		return ObjectiveType.KILLEM_ALL;
	}

	public bool IsObjectiveDone()
	{
		return LevelData.objectiveComplete;
	}
}
