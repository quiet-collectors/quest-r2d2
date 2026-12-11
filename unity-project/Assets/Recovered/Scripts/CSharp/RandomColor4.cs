using UnityEngine;

public class RandomColor4 : MonoBehaviour
{
	public Color color1 = Color.white;

	public Color color2 = Color.white;

	public float minInterpolationVariation;

	public float maxInterpolationVariation;

	public int timeToInterpolate = 1000;

	public int timeInterpolationVariation;

	public string colorToSet = "_Color";

	public int preSetColor1 = -1;

	public int preSetColor2 = -1;

	private Color[] colorArr;

	private bool goingUp;

	private int lastTimetoInterpolate;

	private float lastMinInterpolation;

	private float lastMaxInterpolation;

	private float remainingTime;

	private void Start()
	{
		colorArr = new Color[4];
		ref Color reference = ref colorArr[0];
		reference = new Color(0.96862745f, 0.050980393f, 0.050980393f, 10f / 51f);
		ref Color reference2 = ref colorArr[1];
		reference2 = new Color(0.5294118f, 0.03137255f, 0.7137255f, 0.23921569f);
		ref Color reference3 = ref colorArr[2];
		reference3 = new Color(0f, 1f, 7f / 51f, 10f / 51f);
		ref Color reference4 = ref colorArr[3];
		reference4 = new Color(8f / 85f, 0.29411766f, 1f, 10f / 51f);
		if (preSetColor1 != -1)
		{
			color1 = colorArr[preSetColor1];
		}
		if (preSetColor2 != -1)
		{
			color2 = colorArr[preSetColor2];
		}
	}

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
			base.GetComponent<Renderer>().material.SetColor(colorToSet, Color.Lerp(color1, color2, num));
		}
		else
		{
			base.GetComponent<Renderer>().material.SetColor(colorToSet, Color.Lerp(color2, color1, num));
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
