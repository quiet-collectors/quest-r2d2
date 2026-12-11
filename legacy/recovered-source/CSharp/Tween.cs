using System;
using System.Reflection;
using UnityEngine;

public class Tween
{
	public bool isPlaying;

	private Tweenable obj;

	public easing func;

	public float begin;

	private float change;

	public bool useSeconds;

	public bool looping;

	private float _duration;

	private float _time;

	private float _fps;

	private float _position;

	private float _startTime;

	private float _finish;

	private bool running;

	private Type objType;

	private MemberInfo objMember;

	public float time
	{
		get
		{
			return _time;
		}
		set
		{
			if (value > duration)
			{
				if (looping)
				{
					rewind(value - _duration);
					update();
					obj.onMotionLooped(this);
					return;
				}
				if (useSeconds)
				{
					_time = _duration;
					update();
				}
				stop();
				obj.onMotionFinished(this);
			}
			else if (value < 0f)
			{
				rewind();
				update();
			}
			else
			{
				_time = value;
				update();
			}
		}
	}

	public float duration
	{
		get
		{
			return _duration;
		}
		set
		{
			_duration = ((!(value <= 0f)) ? value : float.PositiveInfinity);
		}
	}

	public float FPS
	{
		get
		{
			return _fps;
		}
		set
		{
			bool flag = isPlaying;
			stopTween();
			_fps = value;
			if (flag)
			{
				startTween();
			}
		}
	}

	public float position
	{
		get
		{
			return getPosition();
		}
		set
		{
			setPosition(value);
		}
	}

	public float finish
	{
		get
		{
			return begin + change;
		}
		set
		{
			change = value - begin;
		}
	}

	public Tween(Tweenable obj, easing func, float begin, float finish, float duration, bool useSeconds)
	{
		init(obj, func, begin, finish, duration, useSeconds);
	}

	public Tween(Tweenable obj)
	{
		init(obj, None.easeNone, 0f, 1f, 1f, useSeconds: true);
	}

	private void setPosition(float p)
	{
		obj.value = p;
		obj.onMotionChanged(this);
	}

	public float getPosition()
	{
		return getPosition(0f);
	}

	public float getPosition(float t)
	{
		if (t == 0f)
		{
			t = _time;
		}
		return func(t, begin, change, _duration);
	}

	private void init(Tweenable obj, easing func, float begin, float finish, float duration, bool useSeconds)
	{
		_startTime = getTimer();
		this.obj = obj;
		this.func = func;
		this.begin = begin;
		this.finish = finish;
		this.duration = duration;
		this.useSeconds = useSeconds;
	}

	public void continueTo(float finish, float duration)
	{
		begin = position;
		this.finish = finish;
		if (duration != 0f)
		{
			this.duration = duration;
		}
		start();
	}

	public void yoyo()
	{
		continueTo(begin, time);
	}

	public void start()
	{
		rewind();
		startTween();
		obj.onMotionStarted(this);
	}

	public void stop()
	{
		stopTween();
		obj.onMotionStopped(this);
	}

	public void resume()
	{
		fixTime();
		startTween();
		obj.onMotionResumed(this);
	}

	public void rewind()
	{
		rewind(0f);
	}

	public void rewind(float t)
	{
		_time = t;
		fixTime();
		update();
	}

	public void fforward()
	{
		time = _duration;
		fixTime();
	}

	public void nextFrame()
	{
		if (useSeconds)
		{
			time = getTimer() - _startTime;
		}
		else
		{
			time = _time + 1f;
		}
	}

	public void prevFrame()
	{
		if (!useSeconds)
		{
			time = _time - 1f;
		}
	}

	private void fixTime()
	{
		if (useSeconds)
		{
			_startTime = getTimer() - _time;
		}
	}

	private void update()
	{
		position = getPosition(_time);
	}

	private float getTimer()
	{
		return Time.realtimeSinceStartup;
	}

	private void stopTween()
	{
		running = false;
		isPlaying = false;
	}

	private void startTween()
	{
		running = true;
		isPlaying = true;
	}

	public void updateTween()
	{
		if (running)
		{
			nextFrame();
		}
	}
}
