using UnityEngine;

public class Wink : BaseState
{
	public override void Awake()
	{
		base.Awake();
		_name = 9;
	}

	public override void Wake()
	{
		_actionMatcher.matchCaps.Add(27L);
		BaseState.direction = Vector3.zero;
	}

	public override void Sleep()
	{
		base.Sleep();
		_actionMatcher.matchCaps.Remove(27L);
	}

	public override void Falling()
	{
	}

	public override void LateUpdate()
	{
		float length = _actionMatcher.avatarAnimation["complicity02"].length;
		float time = _actionMatcher.avatarAnimation["complicity02"].time;
		if (time > length)
		{
			SwapState(0);
		}
	}
}
