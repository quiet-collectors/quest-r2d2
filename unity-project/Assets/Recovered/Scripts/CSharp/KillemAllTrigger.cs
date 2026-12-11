using UnityEngine;

public class KillemAllTrigger : MonoBehaviour
{
	public float triggerOneTimeEvery = 10f;

	public StringConsts strToTrigger;

	public float duration;

	private float _timePrevEnter;

	private ILevelObjective _lvlObjective;

	public Team stopTipWhenThisTeamIsDead;

	private void Start()
	{
		_timePrevEnter = 0f;
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider c)
	{
		if (!(c.gameObject.tag != "Player") && (_timePrevEnter == 0f || Time.realtimeSinceStartup - _timePrevEnter >= triggerOneTimeEvery) && !CharacterManager.AreAllDeath(stopTipWhenThisTeamIsDead))
		{
			GuiHudTooltip.instance.showTooltip(Strings.Get(strToTrigger), duration);
			_timePrevEnter = Time.realtimeSinceStartup;
		}
	}
}
