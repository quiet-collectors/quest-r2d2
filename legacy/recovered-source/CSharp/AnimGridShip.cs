using UnityEngine;

public class AnimGridShip : MonoBehaviour
{
	private float randomRange = 360f;

	private float speed = 3f;

	private float range = 0.012f;

	private Vector3 direction = Vector3.up;

	private Vector3 _startPosition;

	private float _angle;

	private float _iniAngle;

	private void Start()
	{
		_startPosition = base.transform.localPosition;
		_iniAngle = Random.RandomRange(0f, randomRange);
	}

	private void Update()
	{
		_angle += Time.deltaTime * speed;
		base.transform.localPosition = _startPosition + direction * Mathf.Cos(_angle + _iniAngle) * range;
	}
}
