using System;
using UnityEngine;

public class FloatingObject : MonoBehaviour
{
	public float deltaHeight = 0.01f;

	public float deltaHeightFreq = 2f;

	public float deltaRotationX = 2f;

	public float speedRotX = 2f;

	public float deltaRotationY = 2f;

	public float speedRotY = 3f;

	private float accumTime;

	private Vector3 initialPosition;

	private Vector3 initialRotation;

	private void Start()
	{
		accumTime = 0f;
		initialPosition = base.gameObject.transform.position;
		initialRotation = base.gameObject.transform.localEulerAngles;
	}

	private void Update()
	{
		accumTime += Time.deltaTime;
		float f = accumTime % deltaHeightFreq * 2f * (float)Math.PI / deltaHeightFreq;
		Transform obj = base.gameObject.transform;
		Vector3 position = new Vector3(initialPosition.x, initialPosition.y + deltaHeight * Mathf.Sin(f), initialPosition.z);
		obj.position = position;
		float f2 = accumTime % speedRotX * 2f * (float)Math.PI / speedRotX;
		float f3 = accumTime % speedRotY * 2f * (float)Math.PI / speedRotY;
		Transform obj2 = base.gameObject.transform;
		Vector3 localEulerAngles = new Vector3(initialRotation.x + deltaRotationX * Mathf.Sin(f2), initialRotation.y + deltaRotationY * Mathf.Sin(f3), initialRotation.z);
		obj2.localEulerAngles = localEulerAngles;
	}
}
