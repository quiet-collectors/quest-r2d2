using UnityEngine;

public class DashCollide : MonoBehaviour
{
	private GameObject _mo;

	private LegoCharacterProps _lcp;

	private PlayerStateMaster _psm;

	public static event DashCollideHandler DashOnCollide;

	private void OnTriggerEnter(Collider c)
	{
		if (DashCollide.DashOnCollide != null)
		{
			DashCollide.DashOnCollide(c);
		}
	}
}
