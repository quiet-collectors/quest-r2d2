using UnityEngine;

public class AnimItemsColor : Tweenable
{
	public Color gainColor = Color.white;

	public float animDuration = 0.5f;

	private Color normalColor;

	private Color currentColor;

	private Color startColor;

	private Color endColor;

	private GuiObject obj;

	private void Awake()
	{
		obj = (GuiObject)base.gameObject.GetComponent("GuiObject");
		normalColor = obj.color;
		t = new Tween(this);
		startColor = (endColor = normalColor);
		t.duration = animDuration;
		t.rewind();
	}

	private void Update()
	{
		update();
		currentColor = Color.Lerp(startColor, endColor, value);
		obj.color = currentColor;
	}

	public void itemGainGlow()
	{
		t.begin = 0f;
		t.finish = 1f;
		t.duration = animDuration;
		startColor = gainColor;
		endColor = normalColor;
		start();
	}
}
