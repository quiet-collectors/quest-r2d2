using UnityEngine;

public class MovingCube : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		Transform obj = base.gameObject.transform;
		Vector3 position = new Vector3(base.gameObject.transform.position.x, base.gameObject.transform.position.y + 0.1f, base.gameObject.transform.position.z);
		obj.position = position;
	}
}
