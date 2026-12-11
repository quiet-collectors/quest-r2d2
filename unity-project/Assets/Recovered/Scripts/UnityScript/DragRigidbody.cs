using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class DragRigidbody : MonoBehaviour
{
	public float spring;

	public float damper;

	public float drag;

	public float angularDrag;

	public float distance;

	public bool attachToCenterOfMass;

	private SpringJoint springJoint;

	public DragRigidbody()
	{
		spring = 50f;
		damper = 5f;
		drag = 10f;
		angularDrag = 5f;
		distance = 0.2f;
		attachToCenterOfMass = false;
	}

	public void Update()
	{
		if (!Input.GetMouseButtonDown(0))
		{
			return;
		}
		Camera camera = FindCamera();
		RaycastHit hitInfo = default(RaycastHit);
		if (Physics.Raycast(camera.ScreenPointToRay(Input.mousePosition), out hitInfo, 100f) && (bool)hitInfo.rigidbody && !hitInfo.rigidbody.isKinematic)
		{
			if (!springJoint)
			{
				GameObject gameObject = new GameObject("Rigidbody dragger");
				Rigidbody target = gameObject.AddComponent<Rigidbody>();
				springJoint = gameObject.AddComponent<SpringJoint>();
				target.isKinematic = true;
			}
			springJoint.transform.position = hitInfo.point;
			if (attachToCenterOfMass)
			{
				Vector3 position = transform.TransformDirection(hitInfo.rigidbody.centerOfMass) + hitInfo.rigidbody.transform.position;
				position = springJoint.transform.InverseTransformPoint(position);
				springJoint.anchor = position;
			}
			else
			{
				springJoint.anchor = Vector3.zero;
			}
			springJoint.spring = spring;
			springJoint.damper = damper;
			springJoint.maxDistance = distance;
			springJoint.connectedBody = hitInfo.rigidbody;
			StartCoroutine("DragObject", hitInfo.distance);
		}
	}

	public IEnumerator DragObject(float distance)
	{
		Rigidbody body = springJoint.connectedBody;
        float oldDrag = body.linearDamping;
        float oldAngularDrag = body.angularDamping;
        body.linearDamping = drag;
        body.angularDamping = angularDrag;
        Camera mainCamera = FindCamera();
        while (Input.GetMouseButton(0))
        {
            springJoint.transform.position = mainCamera.ScreenPointToRay(Input.mousePosition).GetPoint(distance);
            yield return null;
        }
        if (springJoint.connectedBody)
        {
            springJoint.connectedBody.linearDamping = oldDrag;
            springJoint.connectedBody.angularDamping = oldAngularDrag;
            springJoint.connectedBody = null;
        }
	}

	public Camera FindCamera()
	{
		if (GetComponent<Camera>())
		{
			return GetComponent<Camera>();
		}
		return Camera.main;
	}

	public void Main()
	{
	}
}
