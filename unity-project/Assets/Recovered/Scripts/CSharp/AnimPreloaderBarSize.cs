using UnityEngine;

public class AnimPreloaderBarSize : Tweenable
{
	public int fullSize;

	public int emptySize;

	private GuiObject obj;

	private float animDuration = 0.3f;

	private void Awake()
	{
		obj = (GuiObject)base.gameObject.GetComponent("GuiObject");
		t = new Tween(this);
		preloaderSet(0);
	}

	private void Update()
	{
		update();
		obj.width = (int)value;
		if (value <= (float)emptySize)
		{
			obj.visible = false;
		}
		else
		{
			obj.visible = true;
		}
	}

	private void preloaderResizeTo(int perc)
	{
		float num = emptySize + (int)Mathf.Round(perc * (fullSize - emptySize) / 100);
		t.continueTo(num, t.duration);
	}

	private void preloaderSet(int perc)
	{
		int num = emptySize + (int)Mathf.Round(perc * (fullSize - emptySize) / 100);
		float num2 = num;
		t.finish = num2;
		t.begin = num2;
		t.func = Regular.easeOut;
		t.duration = animDuration;
		t.rewind();
	}
}
