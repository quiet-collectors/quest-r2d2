using UnityEngine;

public class AnimStarLight : Tweenable
{
	private GuiObject obj;

	private void Awake()
	{
		obj = (GuiObject)base.gameObject.GetComponent("GuiObject");
		t = new Tween(this);
	}

	private void Update()
	{
		update();
		ref Color color = ref obj.color;
		color = new Color(1f, 1f, 1f, Random.Range(0f, 1f));
	}
}
