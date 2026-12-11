using UnityEngine;

public class FakeEnemy : MonoBehaviour
{
	public void OnTriggerEnter()
	{
		CombatHandler.instance.activeEnemies.Add(base.gameObject.transform.parent.gameObject);
	}

	public void OnTriggerExit()
	{
		CombatHandler.instance.activeEnemies.Remove(base.gameObject.transform.parent.gameObject);
	}
}
