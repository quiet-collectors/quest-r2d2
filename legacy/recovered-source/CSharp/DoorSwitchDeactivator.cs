using UnityEngine;

public class DoorSwitchDeactivator : MonoBehaviour
{
	public DoorSwitchHub switchHub;

	public Material materialForActive;

	public Material materialForInactive;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider c)
	{
		if (!(switchHub != null))
		{
			return;
		}
		if (switchHub.activeOnlyForTeam)
		{
			LegoCharacterProps legoCharacterProps = c.gameObject.GetComponent(typeof(LegoCharacterProps)) as LegoCharacterProps;
			if (legoCharacterProps != null && legoCharacterProps.team == switchHub.activeOnlyFor)
			{
				switchHub.DeactivateAll();
			}
		}
		else
		{
			switchHub.DeactivateAll();
		}
		base.gameObject.renderer.sharedMaterial = materialForActive;
	}

	private void OnTriggerExit(Collider c)
	{
		if (switchHub != null)
		{
			base.gameObject.renderer.sharedMaterial = materialForInactive;
		}
	}
}
