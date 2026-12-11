using UnityEngine;

public class AnimTopHudPosition : Tweenable
{
	public Vector2 shownPosition;

	public Vector2 hiddenPosition;

	public float slideDuration = 1.5f;

	private Vector3 startPosition;

	private Vector3 endPosition;

	private Vector3 currentPosition;

	private GuiObject obj;

	private void Awake()
	{
		obj = (GuiObject)base.gameObject.GetComponent("GuiObject");
		t = new Tween(this);
		TopHudHidden();
	}

	private void Update()
	{
		update();
		currentPosition = Vector3.Lerp(startPosition, endPosition, value);
		obj.x = (int)currentPosition.x;
		obj.y = (int)currentPosition.y;
	}

	public void TopHudShow()
	{
		startPosition = currentPosition;
		endPosition = shownPosition;
		t.func = Strong.easeOut;
		t.duration = slideDuration;
		start();
	}

	public void TopHudShown()
	{
		Vector2 vector = shownPosition;
		startPosition = (endPosition = vector);
	}

	public void TopHudHide()
	{
		startPosition = currentPosition;
		endPosition = hiddenPosition;
		t.func = Strong.easeOut;
		t.duration = 1f;
		start();
	}

	public void TopHudHidden()
	{
		Vector2 vector = hiddenPosition;
		startPosition = (endPosition = vector);
	}
}
