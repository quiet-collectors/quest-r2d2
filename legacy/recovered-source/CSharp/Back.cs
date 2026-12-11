public class Back
{
	public static float easeIn(float t, float b, float c, float d)
	{
		float num = 1.70158f;
		return c * (t /= d) * t * ((num + 1f) * t - num) + b;
	}

	public static float easeOut(float t, float b, float c, float d)
	{
		float num = 1.70158f;
		return c * ((t = t / d - 1f) * t * ((num + 1f) * t + num) + 1f) + b;
	}

	public static float easeInOut(float t, float b, float c, float d)
	{
		float num = 1.70158f;
		if ((t /= d / 2f) < 1f)
		{
			return c / 2f * (t * t * (((num *= 1.525f) + 1f) * t - num)) + b;
		}
		return c / 2f * ((t -= 2f) * t * (((num *= 1.525f) + 1f) * t + num) + 2f) + b;
	}
}
