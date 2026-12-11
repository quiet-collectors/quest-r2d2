using UnityEngine;

[ExecuteInEditMode]
public class DoorSwitchActivator : MonoBehaviour
{
	public DoorSwitchHub switchHub;

	public int order;

	public Material materialForActive;

	public Material materialForInactive;

	private bool _prevActiveState;

	private void Start()
	{
		_prevActiveState = false;
	}

	private void Update()
	{
		if (switchHub != null)
		{
			Debug.DrawLine(base.transform.position, switchHub.gameObject.transform.position, Color.yellow);
		}
	}

	private void LateUpdate()
	{
		if (!(switchHub != null))
		{
			return;
		}
		bool flag = switchHub.IsActive(order);
		if (flag != _prevActiveState)
		{
			if (base.gameObject.GetComponent<Renderer>() != null)
			{
				base.gameObject.GetComponent<Renderer>().sharedMaterial = ((!flag) ? materialForInactive : materialForActive);
			}
			_prevActiveState = flag;
		}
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
			if (legoCharacterProps != null && legoCharacterProps.team != switchHub.activeOnlyFor)
			{
				return;
			}
		}
		switchHub.SecondarySwitchNotify(order, state: true);
	}

	private void OnTriggerExit(Collider c)
	{
		if (switchHub != null)
		{
			switchHub.SecondarySwitchNotify(order, state: false);
		}
	}
}
