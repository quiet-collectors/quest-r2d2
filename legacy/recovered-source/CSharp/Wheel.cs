using UnityEngine;

public class Wheel : MonoBehaviour
{
	public bool drawRays = true;

	public float minDamperDistance = 0.2f;

	public float maxSpringDistance = 0.7f;

	private Vector3 wheelRayDirection;

	private Vector3 jointPoint;

	private Rigidbody connectedTo;

	public Wheel()
	{
		ref Vector3 reference = ref wheelRayDirection;
		reference = new Vector3(0f, -1f, 0f);
		wheelRayDirection = wheelRayDirection;
		base._002Ector();
	}

	private void Start()
	{
		Rigidbody rigidbody = base.gameObject.transform.parent.rigidbody;
		if (rigidbody != null)
		{
			connectedTo = rigidbody;
			Vector3 position = base.gameObject.transform.position;
			Vector3 direction = new Vector3(0f, 1f, 0f);
			if (Physics.Raycast(position, direction, out var hitInfo, float.PositiveInfinity))
			{
				jointPoint = hitInfo.point;
				return;
			}
			Debug.Log("Warning. No joint point found to the chasis. Using the wheel point");
			jointPoint = base.gameObject.transform.position;
		}
		else
		{
			Debug.Log("Error. RigidBody of the Vehicle not found.");
		}
	}

	private void FixedUpdate()
	{
		if (Physics.Raycast(base.gameObject.transform.position, wheelRayDirection, out var hitInfo, float.PositiveInfinity))
		{
			if (hitInfo.distance < minDamperDistance)
			{
				Rigidbody obj = connectedTo;
				Vector3 force = new Vector3(0f, 100f, 0f);
				obj.AddForceAtPosition(force, jointPoint);
				Debug.Log("Applying force");
			}
			if (hitInfo.distance > maxSpringDistance)
			{
				Rigidbody obj2 = connectedTo;
				Vector3 force2 = new Vector3(0f, -100f, 0f);
				obj2.AddForceAtPosition(force2, jointPoint);
			}
		}
		if (drawRays)
		{
			Debug.DrawLine(base.gameObject.transform.position, base.gameObject.transform.position + wheelRayDirection * 10f, Color.red);
		}
	}
}
