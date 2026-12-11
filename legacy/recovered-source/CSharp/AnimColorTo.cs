using UnityEngine;

public class AnimColorTo : Tweenable
{
	public Color colorTo = Color.white;

	public float animDurationTo = 0.5f;

	public float animDurationFrom = 0.5f;

	public easings easingTo;

	public easings easingFrom;

	public bool yoyoLoop;

	public bool playOnStart;

	private Color originalColor;

	private Color currentColor;

	private Color startColor;

	private Color endColor;

	private GuiObject obj;

	private void Start()
	{
		obj = (GuiObject)base.gameObject.GetComponent(typeof(GuiObject));
		originalColor = obj.color;
		t = new Tween(this);
		startColor = (endColor = (currentColor = originalColor));
		t.duration = animDurationTo;
		t.func = getEasingFunction((int)easingTo);
		t.rewind();
		if (playOnStart)
		{
			goToColor(base.name);
		}
	}

	private void Update()
	{
		update();
		currentColor = Color.Lerp(startColor, endColor, value);
		obj.color = currentColor;
	}

	public void goToColor(string id)
	{
		if (t != null && base.name == id)
		{
			t.begin = 0f;
			t.finish = 1f;
			t.duration = animDurationTo;
			t.func = getEasingFunction((int)easingTo);
			startColor = originalColor;
			endColor = colorTo;
			start();
		}
	}

	public void resetFromColor()
	{
		originalColor = obj.color;
		goToColor(base.name);
	}

	public void comeFromColor(string id)
	{
		if (base.name == id)
		{
			t.begin = 0f;
			t.finish = 1f;
			t.duration = animDurationFrom;
			t.func = getEasingFunction((int)easingFrom);
			startColor = colorTo;
			endColor = originalColor;
			start();
		}
	}

	public override void onMotionFinished(Tween tween)
	{
		if (yoyoLoop)
		{
			t.yoyo();
		}
	}
}
