using UnityEngine;

public class AnimGridLevelShadows : Tweenable
{
	public Color colorTo = Color.white;

	public Color colorFrom = Color.white;

	public bool autoColorFrom;

	public float animDurationTo = 0.5f;

	public float animDurationFrom = 0.5f;

	public easings easingTo;

	public easings easingFrom;

	private Color currentColor;

	private Color startColor;

	private Color endColor;

	private bool tweening = true;

	private GameObject[] ShadowGameObjects;

	private void Awake()
	{
		ShadowGameObjects = GameObject.FindGameObjectsWithTag("GridLevelShadows");
		t = new Tween(this);
		startColor = (endColor = (currentColor = colorFrom));
		t.duration = animDurationTo;
		t.func = getEasingFunction((int)easingTo);
		t.rewind();
	}

	private void Update()
	{
		update();
		if (tweening)
		{
			currentColor = Color.Lerp(startColor, endColor, value);
			for (int i = 0; i < 15; i++)
			{
				ShadowGameObjects[i].GetComponent<Renderer>().material.color = currentColor;
			}
		}
	}

	public void showShadows()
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

	public void hideShadows()
	{
		tweening = true;
		t.begin = 0f;
		t.finish = 1f;
		t.duration = animDurationFrom;
		t.func = getEasingFunction((int)easingFrom);
		startColor = colorTo;
		endColor = colorFrom;
		start();
	}

	public void setVisible(bool visible)
	{
		if (visible)
		{
			showShadows();
		}
		else
		{
			hideShadows();
		}
		t.fforward();
	}

	public override void onMotionFinished(Tween tween)
	{
		tweening = false;
	}
}
