using System.Collections.Generic;
using UnityEngine;

public class SuperGravitationalFloorHoleElevator : MonoBehaviour
{
	private float _v0;

	private bool _onTrigger;

	private Transform _playerTransform;

	private float _holeYPos;

	private int _soundId;

	private float _accumTime;

	private void OnTriggerEnter(Collider collider)
	{
		if (!(collider.gameObject.tag == "Player"))
		{
			return;
		}
		PlayerStateMaster playerStateMaster = collider.gameObject.GetComponent(typeof(PlayerStateMaster)) as PlayerStateMaster;
		List<BaseState>.Enumerator enumerator = playerStateMaster.States.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				BaseState current = enumerator.Current;
				if (current.Name == 12)
				{
					((Hover)current).currentCollider = base.gameObject.GetComponent<Collider>();
				}
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		playerStateMaster.currentState.SwapState(12);
	}

	private void OnTriggerStay(Collider collider)
	{
		if (!_onTrigger)
		{
		}
	}

	private void OnTriggerExit(Collider collider)
	{
	}
}
