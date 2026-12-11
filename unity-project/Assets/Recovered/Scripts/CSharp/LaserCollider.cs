using UnityEngine;

public class LaserCollider : MonoBehaviour
{
	private void OnTriggerEnter(Collider c)
	{
		LaserMover laserMover = base.gameObject.transform.parent.parent.parent.GetComponent(typeof(LaserMover)) as LaserMover;
		if (laserMover != null)
		{
			laserMover.HitCharacter();
		}
	}
}
