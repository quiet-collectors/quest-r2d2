using UnityEngine;

public class PitTrigger : MonoBehaviour
{
	private void Start()
	{
	}

	public void OnTriggerEnter(Collider c)
	{
		BattleDroid battleDroid = c.gameObject.GetComponent(typeof(BattleDroid)) as BattleDroid;
		if (battleDroid != null)
		{
			DroidStateMaster stateMaster = battleDroid.GetStateMaster();
			stateMaster.Die();
		}
	}
}
