using UnityEngine;

public class TweenHudPosition : Tweenable
{
	public Vector3 startPosition;

	public Vector3 endPosition;

	private void Start()
	{
		easingFunc = Regular.easeOut;
		startPosition = base.transform.position;
		t = new Tween(this, easingFunc, begin, finish, duration, useSeconds);
		start();
	}

	private void Update()
	{
		update();
		base.transform.position = Vector3.Lerp(startPosition, endPosition, value);
	}

	public override void onMotionFinished(Tween tween)
	{
		Debug.Log("termno");
		t.yoyo();
	}

	public override void onMotionChanged(Tween tween)
	{
		if ((double)value > 0.5)
		{
			tween.stop();
		}
	}
}
