using UnityEngine;

public class AnimFadeToBlack : Tweenable
{
	public float animDuration;

	public Color startColor;

	public Color endColor;

	private GuiObject obj;

	private void Start()
	{
		obj = (GuiObject)base.gameObject.GetComponent(typeof(GuiObject));
		t = new Tween(this);
		t.duration = animDuration;
		t.begin = 0f;
		t.finish = 1f;
		start();
		Invoke("ShowObjective", 1f);
	}

	private void Update()
	{
		update();
		obj.color = Color.Lerp(startColor, endColor, value);
	}

	public override void onMotionFinished(Tween tween)
	{
		Object.Destroy(base.gameObject);
	}

	private void ShowObjective()
	{
		GuiMaster.instance.ShowPopUp(PopUps.MISSION_OBJECTIVE);
	}
}
