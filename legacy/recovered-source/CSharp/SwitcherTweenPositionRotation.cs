using UnityEngine;

public class SwitcherTweenPositionRotation : Tweenable, IStage
{
	public GameObject[] activateBegin;

	public GameObject[] deactivateEnd;

	public bool activateRecursively;

	public bool deactivateRecursively;

	public GameObject target;

	public GameObject endTarget;

	private bool finished;

	public easings easing;

	public float tweenDuration;

	public bool tweenUseSeconds = true;

	private Vector3 initPos;

	private Quaternion initRot;

	public bool isFinished => finished;

	public new void begin()
	{
		finished = false;
		duration = tweenDuration;
		useSeconds = tweenUseSeconds;
		for (int i = 0; i < activateBegin.Length; i++)
		{
			if (activateRecursively)
			{
				activateBegin[i].SetActiveRecursively(state: true);
			}
			else
			{
				activateBegin[i].active = true;
			}
		}
		initPos = target.transform.position;
		initRot = target.transform.rotation;
		t = new Tween(this, getEasingFunction((int)easing), 0f, 1f, duration, useSeconds);
		start();
	}

	public void operate()
	{
		update();
		target.transform.position = Vector3.Lerp(initPos, endTarget.transform.position, value);
		if (initRot != endTarget.transform.rotation)
		{
			target.transform.rotation = Quaternion.Lerp(initRot, endTarget.transform.rotation, value);
		}
	}

	public void end()
	{
		for (int i = 0; i < deactivateEnd.Length; i++)
		{
			if (deactivateRecursively)
			{
				deactivateEnd[i].SetActiveRecursively(state: false);
			}
			else
			{
				deactivateEnd[i].active = false;
			}
		}
	}

	public override void onMotionFinished(Tween tween)
	{
		finished = true;
	}
}
