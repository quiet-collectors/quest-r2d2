using UnityEngine;

public class TipTrigger : MonoBehaviour
{
	public float triggerOneTimeEvery = 10f;

	public StringConsts strToTrigger;

	public float duration;

	public GameObject[] theseEnemiesShouldBeDead;

	private float _timePrevEnter;

	private ILevelObjective _lvlObjective;

	private void Start()
	{
		_timePrevEnter = 0f;
		GameObject gameObject = GameObject.FindGameObjectWithTag("Objective");
		if (gameObject != null)
		{
			_lvlObjective = gameObject.GetComponent(typeof(ILevelObjective)) as ILevelObjective;
		}
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider c)
	{
		if (c.gameObject.tag != "Player" || (_lvlObjective != null && _lvlObjective.IsObjectiveDone()))
		{
			return;
		}
		if (theseEnemiesShouldBeDead != null)
		{
			for (int i = 0; i < theseEnemiesShouldBeDead.Length; i++)
			{
				if (!CharacterManager.IsDead(theseEnemiesShouldBeDead[i]))
				{
					return;
				}
			}
		}
		if (_timePrevEnter == 0f || Time.realtimeSinceStartup - _timePrevEnter >= triggerOneTimeEvery)
		{
			GuiHudTooltip.instance.showTooltip(Strings.Get(strToTrigger), duration);
			_timePrevEnter = Time.realtimeSinceStartup;
		}
	}
}
