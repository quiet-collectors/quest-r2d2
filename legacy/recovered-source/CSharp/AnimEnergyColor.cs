using UnityEngine;

public class AnimEnergyColor : Tweenable
{
	public Color normalColor = Color.white;

	public Color alertColor = Color.white;

	public Color gainColor = Color.white;

	public float alertDuration = 0.15f;

	public float gainDuration = 0.5f;

	public float lossDuration = 0.3f;

	private bool alertGlowing;

	private bool energyGainGlowing;

	private Color currentColor;

	private Color startColor;

	private Color endColor;

	private GuiObject obj;

	private void Awake()
	{
		obj = (GuiObject)base.gameObject.GetComponent("GuiObject");
		t = new Tween(this);
		startColor = (endColor = normalColor);
		t.duration = alertDuration;
		t.rewind();
	}

	private void Update()
	{
		update();
		currentColor = Color.Lerp(startColor, endColor, value);
		obj.color = currentColor;
	}

	public void startEnergyAlertGlow()
	{
		alertGlowing = true;
		if (!energyGainGlowing)
		{
			t.duration = alertDuration;
			t.begin = 0f;
			t.finish = 1f;
			startColor = normalColor;
			endColor = alertColor;
			start();
		}
	}

	public void stopEnergyAlertGlow()
	{
		alertGlowing = false;
		if (!energyGainGlowing)
		{
			startColor = normalColor;
			endColor = alertColor;
			t.continueTo(0f, alertDuration);
		}
	}

	public void startEnergyGainGlow()
	{
		energyGainGlowing = true;
		t.duration = gainDuration;
		t.begin = 0f;
		t.finish = 1f;
		startColor = normalColor;
		endColor = gainColor;
		start();
	}

	public void stopEnergyGainGlow()
	{
		energyGainGlowing = false;
		if (alertGlowing)
		{
			startEnergyAlertGlow();
			return;
		}
		startColor = normalColor;
		endColor = gainColor;
		t.continueTo(0f, gainDuration);
	}

	public override void onMotionFinished(Tween tween)
	{
		if (energyGainGlowing)
		{
			t.yoyo();
			startColor = normalColor;
			endColor = gainColor;
		}
		else if (alertGlowing)
		{
			t.yoyo();
			startColor = normalColor;
			endColor = alertColor;
		}
	}
}
