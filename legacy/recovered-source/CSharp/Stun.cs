using UnityEngine;

public class Stun : BaseState
{
	private MoveStats _ms;

	public override void Awake()
	{
		base.Awake();
		lookForward = false;
		_ms = player.GetComponent(typeof(MoveStats)) as MoveStats;
	}

	public override void Start()
	{
		_name = 4;
	}

	public override void Falling()
	{
	}

	public override void Stunned()
	{
	}

	public override void Wake()
	{
		BaseState.direction = player.transform.forward * (0f - _ms.stunSpeed);
		BaseState.direction.y = 0f;
		_actionMatcher.matchCaps.Add(22L);
	}

	public override void Sleep()
	{
		base.Sleep();
		_actionMatcher.matchCaps.Clear();
	}

	public override void LateUpdate()
	{
		float length = _actionMatcher.avatarAnimation[_actionMatcher.currentAnimName].length;
		float time = _actionMatcher.avatarAnimation[_actionMatcher.currentAnimName].time;
		if (time > length)
		{
			if (_actionMatcher.matchCaps.Contains(22L))
			{
				_actionMatcher.matchCaps.Remove(22L);
				_actionMatcher.matchCaps.Add(23L);
				BaseState.direction = Vector3.zero;
			}
			else
			{
				SwapState(0);
			}
		}
	}
}
