using UnityEngine;

public class SwitcherTriggerActivator : MonoBehaviour
{
	public Switcher switcher;

	public Collider trigger;

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			Object.Destroy(trigger);
			switcher.Play();
			Object.Destroy(this);
		}
	}
}
