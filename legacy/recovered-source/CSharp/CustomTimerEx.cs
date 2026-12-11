using System;

public class CustomTimerEx
{
	private float callbackTime;

	private float startTime;

	private bool loop;

	private int param;

	public event TimerElapsedEx OnTimerEvent;

	public CustomTimerEx(int p)
	{
		param = p;
	}

	public void Wake(float timeAtStart, float waitTime, TimerElapsedEx callback)
	{
		startTime = timeAtStart;
		callbackTime = waitTime;
		this.OnTimerEvent = (TimerElapsedEx)Delegate.Combine(this.OnTimerEvent, callback);
	}

	public void Wake(float timeAtStart, float waitTime, TimerElapsedEx callback, bool doLoop)
	{
		startTime = timeAtStart;
		callbackTime = waitTime;
		loop = doLoop;
		this.OnTimerEvent = (TimerElapsedEx)Delegate.Combine(this.OnTimerEvent, callback);
	}

	public void Sleep()
	{
		this.OnTimerEvent = null;
	}

	public void UpdateTimer(float currentTime)
	{
		if (currentTime - startTime > callbackTime && this.OnTimerEvent != null)
		{
			this.OnTimerEvent(this, param);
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
