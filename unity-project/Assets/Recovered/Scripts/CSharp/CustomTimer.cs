using System;

public class CustomTimer
{
	private float callbackTime;

	private float startTime;

	private bool loop;

	public event TimerElapsed OnTimerEvent;

	public void Wake(float timeAtStart, float waitTime, TimerElapsed callback)
	{
		startTime = timeAtStart;
		callbackTime = waitTime;
		this.OnTimerEvent = (TimerElapsed)Delegate.Combine(this.OnTimerEvent, callback);
	}

	public void Wake(float timeAtStart, float waitTime, TimerElapsed callback, bool doLoop)
	{
		startTime = timeAtStart;
		callbackTime = waitTime;
		loop = doLoop;
		this.OnTimerEvent = (TimerElapsed)Delegate.Combine(this.OnTimerEvent, callback);
	}

	public void Sleep()
	{
		this.OnTimerEvent = null;
	}

	public void UpdateTimer(float currentTime)
	{
		if (currentTime - startTime > callbackTime && this.OnTimerEvent != null)
		{
			this.OnTimerEvent(this, null);
			if (loop)
			{
				startTime = currentTime;
			}
			else
			{
				callbackTime = float.PositiveInfinity;
			}
		}
	}

	public bool ShouldRemove()
	{
		return callbackTime == float.PositiveInfinity;
	}
}
