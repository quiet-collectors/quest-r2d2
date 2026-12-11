using UnityEngine;

public class LightFlicker : MonoBehaviour
{
	private Color startColor;

	private Color currentColor;

	public Color endColor;

	public float time;

	public bool loopEnd;

	private LightState state;

	private float currentVal;

	private float currentValVel;

	private void Start()
	{
		currentVal = 0f;
		state = LightState.Up;
		if (base.light != null)
		{
			startColor = base.light.color;
		}
	}

	private void Update()
	{
		if (base.light == null)
		{
			return;
		}
		if (state == LightState.Up)
		{
			currentVal = Mathf.SmoothDamp(currentVal, 1f, ref currentValVel, time);
			if (currentVal > 0.98f)
			{
				state = LightState.Down;
			}
		}
		if (state == LightState.Down)
		{
			currentVal = Mathf.SmoothDamp(currentVal, 0f, ref currentValVel, time);
			if (currentVal < 0.02f)
			{
				state = LightState.Up;
			}
		}
		currentColor = Color.Lerp(startColor, endColor, currentVal);
		base.light.color = currentColor;
	}
}
