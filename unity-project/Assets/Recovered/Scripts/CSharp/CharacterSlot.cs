using UnityEngine;

public class CharacterSlot : Tweenable
{
	public GameObject hotspot;

	public GameObject light1;

	public GameObject light2;

	public Color colorTo = Color.white;

	public Color colorFrom = Color.white;

	public bool autoColorFrom;

	public float animDurationTo = 0.5f;

	public float animDurationFrom = 0.5f;

	public easings easingTo;

	public easings easingFrom;

	public bool yoyoLoop;

	public bool playOnStart;

	public bool modifiedOnStart = true;

	private Color originalColor;

	private Color currentColor;

	private Color startColor;

	private Color endColor;

	private void Awake()
	{
		t = new Tween(this);
		originalColor = light1.GetComponent<Renderer>().material.GetColor("_TintColor");
		if (modifiedOnStart)
		{
			startColor = (endColor = (currentColor = colorFrom));
		}
		else
		{
			startColor = (endColor = (currentColor = originalColor));
		}
		t.duration = animDurationTo;
		t.func = getEasingFunction((int)easingTo);
		t.rewind();
		if (playOnStart)
		{
			goToColor();
		}
	}

	private void Update()
	{
		update();
		currentColor = Color.Lerp(startColor, endColor, value);
		light1.GetComponent<Renderer>().material.SetColor("_TintColor", currentColor);
		light2.GetComponent<Renderer>().material.SetColor("_TintColor", currentColor);
	}

	public void goToColor()
	{
		t.begin = 0f;
		t.finish = 1f;
		t.duration = animDurationTo;
		t.func = getEasingFunction((int)easingTo);
		startColor = colorFrom;
		endColor = colorTo;
		start();
	}

	public void comeFromColor()
	{
		t.begin = 0f;
		t.finish = 1f;
		t.duration = animDurationFrom;
		t.func = getEasingFunction((int)easingFrom);
		startColor = colorTo;
		endColor = colorFrom;
		if (yoyoLoop)
		{
			yoyoLoop = false;
			startColor = currentColor;
		}
		start();
	}

	public void setColorTo()
	{
		goToColor();
		t.fforward();
	}

	public void setColorFrom()
	{
		goToColor();
		t.fforward();
	}

	public override void onMotionFinished(Tween tween)
	{
		if (yoyoLoop)
		{
			t.yoyo();
		}
	}
}
