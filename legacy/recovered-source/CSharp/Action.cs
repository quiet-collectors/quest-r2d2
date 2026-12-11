using UnityEngine;

public class Action
{
	public string name = string.Empty;

	public string animName = string.Empty;

	public Caps capsOn;

	public Caps capsOff;

	public WrapMode wrapMode = WrapMode.Once;

	public float speedMin;

	public float speedMax = 255f;

	public float dirMin = -180f;

	public float dirMax = 180f;

	public float dirMin2 = 1f;

	public float dirMax2;

	public float crossFadeT = 0.3f;

	public bool followSteps = true;

	public bool lockBones;

	public bool playInReverse;

	public float playSpeed = 1f;

	public static Action None;

	public Action()
	{
		capsOn = new Caps();
		capsOff = new Caps();
	}

	public void Clear()
	{
		name = string.Empty;
		animName = string.Empty;
		capsOn.Clear();
		capsOff.Clear();
		wrapMode = WrapMode.Once;
		speedMin = 0f;
		speedMax = 0f;
		dirMin = -180f;
		dirMax = 180f;
		dirMin2 = 1f;
		dirMax2 = 0f;
		crossFadeT = 0.3f;
		followSteps = true;
		playInReverse = false;
		playSpeed = 1f;
	}
}
