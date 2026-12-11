using UnityEngine;

public class CameraFacingBillboard : MonoBehaviour
{
	private void Update()
	{
		if (Camera.current != null)
		{
			base.transform.LookAt(Camera.current.transform.position);
		}
	}
}
