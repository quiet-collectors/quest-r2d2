using UnityEngine;

public class Rotator : MonoBehaviour
{
	public Vector3 rot;

	private void Start()
	{
	}

	private void Update()
	{
		base.gameObject.transform.Rotate(rot.x * Time.deltaTime, rot.y * Time.deltaTime, rot.z * Time.deltaTime);
	}
}
