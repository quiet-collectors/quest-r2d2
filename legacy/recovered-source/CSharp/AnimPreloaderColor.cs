using UnityEngine;

public class AnimPreloaderColor : Tweenable
{
	public float animDuration = 1f;

	private Color shownColor;

	private Color hiddenColor;

	private Color currentColor;

	private Color startColor;

	private Color endColor;

	private GuiObject obj;

	private bool preloaderGone;

	public AnimPreloaderColor()
	{
		ref Color reference = ref shownColor;
		reference = new Color(1f, 1f, 1f, 1f);
		shownColor = shownColor;
		ref Color reference2 = ref hiddenColor;
		reference2 = new Color(1f, 1f, 1f, 0f);
		hiddenColor = hiddenColor;
		base._002Ector();
	}

	private void Awake()
	{
		obj = (GuiObject)base.gameObject.GetComponent("GuiObject");
		t = new Tween(this);
		startColor = (endColor = hiddenColor);
		t.duration = animDuration;
		t.rewind();
	}

	private void Update()
	{
		update();
		currentColor = Color.Lerp(startColor, endColor, value);
		obj.color = currentColor;
	}

	private void preloaderBarFadeIn()
	{
		t.begin = 0f;
		t.finish = 1f;
		t.duration = animDuration;
		startColor = hiddenColor;
		endColor = shownColor;
		start();
	}

	private void preloaderBarFadeOut()
	{
		t.begin = 0f;
		t.finish = 1f;
		t.duration = animDuration;
		startColor = shownColor;
		endColor = hiddenColor;
		start();
	}

	public override void onMotionFinished(Tween tween)
	{
		if (preloaderGone)
		{
			SendMessageUpwards("onPreloaderAnimFinished");
		}
	}
}
