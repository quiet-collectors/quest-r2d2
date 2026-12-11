using UnityEngine;

public class AnimColorFromTo : Tweenable
{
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

	private Color currentColor;

	private Color startColor;

	private Color endColor;

	private GuiObject obj;

	[HideInInspector]
	public bool tweening;

	private void Awake()
	{
		tweening = false;
		obj = (GuiObject)base.gameObject.GetComponent(typeof(GuiObject));
		t = new Tween(this);
		if (modifiedOnStart)
		{
			startColor = (endColor = (currentColor = colorFrom));
			obj.color = startColor;
		}
		else
		{
			startColor = (endColor = (currentColor = obj.color));
		}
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
		if (tweening)
		{
			update();
			currentColor = Color.Lerp(startColor, endColor, value);
			obj.color = currentColor;
		}
	}

	public void goToColor(string id)
	{
		if (base.name == id)
		{
			tweening = true;
			t.begin = 0f;
			t.finish = 1f;
			t.duration = animDurationTo;
			t.func = getEasingFunction((int)easingTo);
			startColor = colorFrom;
			endColor = colorTo;
			start();
		}
	}

	public void comeFromColor(string id)
	{
		if (base.name == id)
		{
			tweening = true;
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
	}

	public void setColor(string id)
	{
		setColorTo(id);
	}

	public void setColorTo(string id)
	{
		if (base.name == id)
		{
			goToColor(id);
			t.fforward();
		}
	}

	public void setColorFrom(string id)
	{
		if (base.name == id)
		{
			comeFromColor(id);
			t.fforward();
		}
	}

	public override void onMotionFinished(Tween tween)
	{
		if (yoyoLoop)
		{
			t.yoyo();
		}
		else
		{
			tweening = false;
		}
	}
}
