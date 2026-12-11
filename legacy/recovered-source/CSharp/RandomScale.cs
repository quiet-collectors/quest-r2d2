using UnityEngine;

public class RandomScale : MonoBehaviour
{
	public Vector3 scale1;

	public Vector3 scale2;

	public float minInterpolationVariation;

	public float maxInterpolationVariation;

	public int timeToInterpolate = 1000;

	public int timeInterpolationVariation;

	private bool goingUp;

	private int lastTimetoInterpolate;

	private float lastMinInterpolation;

	private float lastMaxInterpolation;

	private float remainingTime;

	private void Update()
	{
		if (remainingTime <= 0f)
		{
			SwitchDirection();
		}
		else
		{
			remainingTime -= Time.deltaTime * 1000f;
		}
		float num = 100f - remainingTime * 100f / (float)lastTimetoInterpolate;
		num /= 100f;
		if (goingUp)
		{
			base.transform.localScale = Vector3.Lerp(scale1, scale2, num);
		}
		else
		{
			base.transform.localScale = Vector3.Lerp(scale2, scale1, num);
		}
	}

	private void SwitchDirection()
	{
		goingUp = !goingUp;
		lastMinInterpolation = Random.RandomRange(0f, minInterpolationVariation);
		lastMaxInterpolation = Random.RandomRange(0f, maxInterpolationVariation);
		remainingTime = timeToInterpolate - Random.RandomRange(0, timeInterpolationVariation);
		if (goingUp)
		{
			remainingTime *= 1f - Random.RandomRange(0f, lastMaxInterpolation);
		}
		else
		{
			remainingTime *= 1f - Random.RandomRange(0f, lastMinInterpolation);
		}
		lastTimetoInterpolate = (int)remainingTime;
	}
}
