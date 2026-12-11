using UnityEngine;

public class Interval : MonoBehaviour
{
	public const int MAX_COUNT = 128;

	private static int _timerCount;

	private static CustomTimer[] _timer;

	public void Awake()
	{
		_timerCount = 0;
		_timer = new CustomTimer[128];
	}

	public void Update()
	{
		if (_timerCount <= 0)
		{
			return;
		}
		for (int i = 0; i < 128; i++)
		{
			if (_timer[i] != null)
			{
				_timer[i].UpdateTimer(Time.realtimeSinceStartup);
				if (_timer[i] != null && _timer[i].ShouldRemove())
				{
					ClearInterval(i);
				}
			}
		}
	}

	public static int SetInterval(float timeSegs, TimerElapsed timerHnd)
	{
		for (int i = 0; i < 128; i++)
		{
			if (_timer[i] == null)
			{
				_timer[i] = new CustomTimer();
				_timer[i].Wake(Time.realtimeSinceStartup, timeSegs, timerHnd);
				_timerCount++;
				return i;
			}
		}
		return -1;
	}

	public static int SetInterval(float timeSegs, TimerElapsed timerHnd, bool loop)
	{
		if (_timer == null)
		{
			return -1;
		}
		for (int i = 0; i < 128; i++)
		{
			if (_timer[i] == null)
			{
				_timer[i] = new CustomTimer();
				_timer[i].Wake(Time.realtimeSinceStartup, timeSegs, timerHnd, loop);
				_timerCount++;
				return i;
			}
		}
		return -1;
	}

	public static void ClearInterval(int intervalId)
	{
		if (intervalId != -1 && _timer[intervalId] != null)
		{
			_timer[intervalId].Sleep();
			_timer[intervalId] = null;
			_timerCount--;
		}
	}

	public static void ClearAll()
	{
		for (int i = 0; i < 128; i++)
		{
			if (_timer[i] != null)
			{
				_timer[i].Sleep();
				_timer[i] = null;
			}
		}
		_timerCount = 0;
	}
}
