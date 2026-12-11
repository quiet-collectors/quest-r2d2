using UnityEngine;

public class LaserWallCollider : MonoBehaviour
{
	private void OnTriggerEnter(Collider c)
	{
		LaserWallSwitch laserWallSwitch = base.gameObject.transform.parent.parent.GetComponent(typeof(LaserWallSwitch)) as LaserWallSwitch;
		if (laserWallSwitch != null)
		{
			laserWallSwitch.HitCharacter();
		}
	}
}
