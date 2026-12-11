using UnityEngine;

public class AnimAlpha : Tweenable
{
	public Color fromColor;

	public Color toColor;

	public float animDuration;

	private GuiObject obj;

	public AnimAlpha()
	{
		ref Color reference = ref fromColor;
		reference = new Color(1f, 1f, 1f, 0f);
		fromColor = fromColor;
		toColor = Color.white;
		animDuration = 0.75f;
		base._002Ector();
	}

	private void Awake()
	{
		obj = (GuiObject)base.gameObject.GetComponent(typeof(GuiObject));
		t = new Tween(this);
		t.func = None.easeNone;
		value = 0f;
	}

	private void Update()
	{
		update();
		obj.color = Color.Lerp(fromColor, toColor, value);
	}

	public void alphaIn(string id)
	{
		if (base.transform.name == id)
		{
			t.begin = 0f;
			t.finish = 1f;
			t.duration = animDuration;
			start();
		}
	}

	public void alphaOut(string id)
	{
		if (base.transform.name == id)
		{
			t.begin = 1f;
			t.finish = 0f;
			t.duration = animDuration;
			start();
		}
	}
}
