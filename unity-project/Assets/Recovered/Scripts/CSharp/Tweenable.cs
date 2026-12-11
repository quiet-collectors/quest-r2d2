using UnityEngine;

public class Tweenable : MonoBehaviour
{
	public enum easings
	{
		None,
		RegularEaseIn,
		RegularEaseOut,
		RegularEaseInOut,
		StrongEaseIn,
		StrongEaseOut,
		StrongEaseInOut,
		BackEaseIn,
		BackEaseOut,
		BackEaseInOut,
		ElasticEaseIn,
		ElasticEaseOut,
		ElasticEaseInOut,
		BounceEaseIn,
		BounceEaseOut,
		BounceEaseInOut
	}

	[HideInInspector]
	public float value;

	public Tween t;

	public easing easingFunc = None.easeNone;

	[HideInInspector]
	public float begin;

	[HideInInspector]
	public float finish = 1f;

	[HideInInspector]
	public float duration = 1f;

	[HideInInspector]
	public bool useSeconds = true;

	protected void start()
	{
		if (t != null)
		{
			t.start();
		}
	}

	protected void update()
	{
		if (t != null)
		{
			t.updateTween();
		}
	}

	protected easing getEasingFunction(int easingValue)
	{
		switch (easingValue)
		{
		case 0:
			return None.easeNone;
		case 1:
			return Regular.easeIn;
		case 2:
			return Regular.easeOut;
		case 3:
			return Regular.easeInOut;
		case 4:
			return Strong.easeIn;
		case 5:
			return Strong.easeOut;
		case 6:
			return Strong.easeInOut;
		case 7:
			return Back.easeIn;
		case 8:
			return Back.easeOut;
		case 9:
			return Back.easeInOut;
		case 10:
			return Elastic.easeIn;
		case 11:
			return Elastic.easeOut;
		case 12:
			return Elastic.easeInOut;
		case 13:
			return Bounce.easeIn;
		case 14:
			return Bounce.easeOut;
		case 15:
			return Bounce.easeInOut;
		default:
			return None.easeNone;
		}
	}

	public virtual void onMotionFinished(Tween tween)
	{
	}

	public virtual void onMotionLooped(Tween tween)
	{
	}

	public virtual void onMotionChanged(Tween tween)
	{
	}

	public virtual void onMotionStarted(Tween tween)
	{
	}

	public virtual void onMotionStopped(Tween tween)
	{
	}

	public virtual void onMotionResumed(Tween tween)
	{
	}
}
