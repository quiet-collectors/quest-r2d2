using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ActionMatcher : MonoBehaviour
{
	public Caps matchCaps;

	public Animation avatarAnimation;

	public string currentAnimName;

	private IAvatar avatar;

	private CharacterController _chrCtrl;

	private float _speed;

	private float _relDirection;

	public bool debug;

	[HideInInspector]
	public Action _currentAction;

	public void Awake()
	{
		avatar = base.gameObject.GetComponent(typeof(IAvatar)) as IAvatar;
		_chrCtrl = base.gameObject.GetComponent(typeof(CharacterController)) as CharacterController;
		matchCaps = new Caps();
		currentAnimName = string.Empty;
		_chrCtrl.SimpleMove(Vector3.zero);
	}

	public void Update()
	{
		_speed = _chrCtrl.velocity.magnitude;
		float angle = Mathf.Atan2(_chrCtrl.velocity.x, _chrCtrl.velocity.z) * 57.29578f;
		angle = clampAngle(angle, -180f, 180f);
		if (_chrCtrl.velocity.magnitude == 0f)
		{
			_relDirection = 0f;
		}
		else
		{
			_relDirection = angle - _chrCtrl.transform.eulerAngles.y;
			_relDirection = clampAngle(_relDirection, -180f, 180f);
		}
		try
		{
			int actionCount = avatar.GetActionCount();
			for (int i = 0; i < actionCount; i++)
			{
				_currentAction = avatar.GetAction(i);
				if (checkMatchCaps(_currentAction) && _currentAction.speedMin <= _speed && _speed <= _currentAction.speedMax && ((_currentAction.dirMin <= _relDirection && !(_relDirection > _currentAction.dirMax)) || (_currentAction.dirMin2 <= _relDirection && _relDirection <= _currentAction.dirMax2)))
				{
					avatarAnimation.wrapMode = _currentAction.wrapMode;
					try
					{
						avatarAnimation.Play(_currentAction.animName);
					}
					catch (Exception ex)
					{
						Debug.Log($"Err: {ex.Message} Anim: {_currentAction.animName}");
					}
					if (_currentAction.playInReverse)
					{
						avatarAnimation[_currentAction.animName].speed = _currentAction.playSpeed * -1f;
					}
					currentAnimName = _currentAction.animName;
					break;
				}
			}
		}
		catch (Exception ex2)
		{
			Debug.Log(ex2.Message);
		}
	}

	public void RewindCurrentAction()
	{
		avatarAnimation.Rewind(currentAnimName);
	}

	private bool checkMatchCaps(Action action)
	{
		return matchCaps.ArePresent(action.capsOn) && matchCaps.AreNotPresent(action.capsOff);
	}

	private float clampAngle(float angle, float min, float max)
	{
		if (angle > 180f)
		{
			angle -= 360f;
		}
		else if (angle < -180f)
		{
			angle += 360f;
		}
		return Mathf.Clamp(angle, min, max);
	}
}
