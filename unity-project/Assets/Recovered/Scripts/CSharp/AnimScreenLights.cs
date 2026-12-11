using UnityEngine;

public class AnimScreenLights : Tweenable
{
	public Color minColor = Color.white;

	public Color maxColor = Color.white;

	public float animDuration = 0.5f;

	private Color normalColor;

	private Color currentColor;

	private Color startColor;

	private Color endColor;

	private GuiObject obj;

	private void Awake()
	{
		obj = (GuiObject)base.gameObject.GetComponent("GuiObject");
		t = new Tween(this);
		startColor = (endColor = obj.color);
		t.duration = animDuration;
		t.rewind();
		screenLightsGlow();
	}

	private void Update()
	{
		update();
		currentColor = Color.Lerp(startColor, endColor, value);
		obj.color = currentColor;
	}

	private void screenLightsGlow()
	{
		t.begin = 0f;
		t.finish = 1f;
		t.duration = animDuration;
		startColor = maxColor;
		endColor = minColor;
		start();
	}

	public override void onMotionFinished(Tween tween)
	{
		t.yoyo();
	}
}
