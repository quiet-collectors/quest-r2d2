using UnityEngine;

public class DiamondBounce : MonoBehaviour
{
	private float _floorYPos = 0.21f;

	private float _v0;

	private float _v;

	private int _bounceCounter;

	private bool _active;

	private void Start()
	{
		Vector3 position = base.transform.position;
		Vector3 direction = new Vector3(0f, -1f, 0f);
		if (Physics.Raycast(position, direction, out var hitInfo, 10f, 1048576))
		{
			_floorYPos = hitInfo.point.y + (base.gameObject.GetComponent<Renderer>().bounds.center.y - base.gameObject.GetComponent<Renderer>().bounds.min.y);
		}
		_v0 = 0f;
		_bounceCounter = 0;
		_active = true;
	}

	private void Update()
	{
		if (!_active)
		{
			return;
		}
		if (base.transform.position.y > _floorYPos)
		{
			float y = Physics.gravity.y;
			float num = _v0 * Time.deltaTime + y * Time.deltaTime * Time.deltaTime / 2f;
			Transform obj = base.transform;
			Vector3 position = new Vector3(base.transform.position.x, base.transform.position.y + num, base.transform.position.z);
			obj.position = position;
			_v0 += y * Time.deltaTime;
			return;
		}
		_bounceCounter++;
		_v0 = 3f / (float)_bounceCounter;
		Transform obj2 = base.transform;
		Vector3 position2 = new Vector3(base.transform.position.x, _floorYPos + 0.01f, base.transform.position.z);
		obj2.position = position2;
		if (_bounceCounter > 3)
		{
			_active = false;
		}
	}
}
