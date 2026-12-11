using UnityEngine;

public class LaserTrigger : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider c)
	{
		Debug.Log("Laser Being Hitted");
	}
}
