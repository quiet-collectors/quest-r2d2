using UnityEngine;

public class AnimEnergyBarSize : Tweenable
{
	public int fullSize;

	public int emptySize;

	public int alertSize;

	private GuiObject obj;

	private float animDuration = 0.3f;

	private bool energyAlert;

	private void Awake()
	{
		obj = (GuiObject)base.gameObject.GetComponent("GuiObject");
		t = new Tween(this);
		energySet(100);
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
		if (value <= (float)alertSize && !energyAlert)
		{
			energyAlert = true;
			SendMessageUpwards("startEnergyAlertGlow");
		}
		if (value > (float)alertSize && energyAlert)
		{
			energyAlert = false;
			SendMessageUpwards("stopEnergyAlertGlow");
		}
	}

	public void energyResizeTo(int perc)
	{
		float num = emptySize + (int)Mathf.Round(perc * (fullSize - emptySize) / 100);
		t.continueTo(num, t.duration);
	}

	public void energySet(int perc)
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
