using UnityEngine;

public class Relooper : MonoBehaviour
{
	public Vector3 start;

	public Vector3 end;

	public float speed;

	public float delay;

	public int repeatCount = 1;

	private Vector3 direction;

	private float magnitude;

	private float acum;

	private int count;

	private bool delayActive;

	private float time;

	private void Start()
	{
		base.transform.position = start;
		CalculateDirection();
	}

	private void CalculateDirection()
	{
		direction = end - start;
		magnitude = direction.magnitude;
		direction.Normalize();
		acum = 0f;
	}

	private void Update()
	{
		if (delayActive)
		{
			time += Time.deltaTime;
			if (time > delay)
			{
				time = 0f;
				delayActive = false;
			}
			return;
		}
		acum += speed * Time.deltaTime;
		base.transform.position += direction * speed * Time.deltaTime;
		if (acum > magnitude)
		{
			base.transform.position = start;
			CalculateDirection();
			count++;
			if (count >= repeatCount)
			{
				Object.Destroy(base.gameObject);
			}
			delayActive = true;
		}
	}
}
