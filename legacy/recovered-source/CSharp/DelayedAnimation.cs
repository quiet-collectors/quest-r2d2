using UnityEngine;

public class DelayedAnimation : MonoBehaviour
{
	public float duration;

	private float currentDuration;

	private bool doOnce;

	private void Update()
	{
		currentDuration += Time.deltaTime;
		if (!doOnce && currentDuration > duration)
		{
			StartAnim();
		}
	}

	private void StartAnim()
	{
		doOnce = true;
		base.animation["idleCharSel"].wrapMode = WrapMode.Loop;
		base.animation.Play("idleCharSel");
	}
}
