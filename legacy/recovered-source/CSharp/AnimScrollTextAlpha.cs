using UnityEngine;

public class AnimScrollTextAlpha : Tweenable
{
	public float animDurationTo = 0.5f;

	public float delay = 20f;

	private Color colorTo;

	private Color originalColor;

	private Color currentColor;

	private Color startColor;

	private Color endColor;

	public AnimScrollTextAlpha()
	{
		ref Color reference = ref colorTo;
		reference = new Color(1f, 1f, 1f, 0f);
		colorTo = colorTo;
		ref Color reference2 = ref originalColor;
		reference2 = new Color(1f, 1f, 1f, 1f);
		originalColor = originalColor;
		base._002Ector();
	}

	private void Start()
	{
		t = new Tween(this);
		startColor = (endColor = (currentColor = originalColor));
		t.duration = animDurationTo;
		t.func = None.easeNone;
		t.rewind();
		Invoke("hideScrollText", delay);
	}

	private void Update()
	{
		update();
		currentColor = Color.Lerp(startColor, endColor, value);
		base.renderer.material.color = currentColor;
	}

	public void hideScrollText()
	{
		t.begin = 0f;
		t.finish = 1f;
		t.duration = animDurationTo;
		t.func = None.easeNone;
		startColor = originalColor;
		endColor = colorTo;
		start();
	}
}
