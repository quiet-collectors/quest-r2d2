public class Bounce
{
	public static float easeIn(float t, float b, float c, float d)
	{
		if ((t /= d) < 0.36363637f)
		{
			return c * (7.5625f * t * t) + b;
		}
		if (t < 0.72727275f)
		{
			return c * (7.5625f * (t -= 0.54545456f) * t + 0.75f) + b;
		}
		if (t < 0.90909094f)
		{
			return c * (7.5625f * (t -= 0.8181818f) * t + 0.9375f) + b;
		}
		return c * (7.5625f * (t -= 21f / 22f) * t + 63f / 64f) + b;
	}

	public static float easeOut(float t, float b, float c, float d)
	{
		return c - easeOut(d - t, 0f, c, d) + b;
	}

	public static float easeInOut(float t, float b, float c, float d)
	{
		if (t < d / 2f)
		{
			return easeIn(t * 2f, 0f, c, d) * 0.5f + b;
		}
		return easeOut(t * 2f - d, 0f, c, d) * 0.5f + c * 0.5f + b;
	}
}
