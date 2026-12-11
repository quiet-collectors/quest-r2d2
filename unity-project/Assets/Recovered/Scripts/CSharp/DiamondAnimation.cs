using UnityEngine;

public class DiamondAnimation : MonoBehaviour
{
	public float randomRange = 20f;

	public float speed = 1f;

	public float range = 1f;

	public Vector3 direction = Vector3.up;

	private Vector3 _startPosition;

	private float _angle;

	private Transform transf;

	private void Start()
	{
		_startPosition = base.transform.position;
		_angle = Random.RandomRange(0f, randomRange);
		transf = base.gameObject.transform;
	}

	private void Update()
	{
		_angle += Time.deltaTime * speed;
		transf.position = _startPosition + direction * Mathf.Cos(_angle) * range;
	}
}
