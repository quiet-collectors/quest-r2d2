using UnityEngine;

public class AnimItemsPosition : Tweenable
{
	public Vector2 shownPosition;

	public Vector2 hiddenPosition;

	private Vector3 startPosition;

	private Vector3 endPosition;

	private Vector3 currentPosition;

	private GuiObject obj;

	private void Awake()
	{
		obj = (GuiObject)base.gameObject.GetComponent("GuiObject");
		t = new Tween(this);
	}

	private void Update()
	{
		update();
		currentPosition = Vector3.Lerp(startPosition, endPosition, value);
		obj.x = (int)currentPosition.x;
		obj.y = (int)currentPosition.y;
	}

	public void ItemsShow()
	{
		startPosition = currentPosition;
		endPosition = shownPosition;
		t.func = Strong.easeOut;
		t.duration = 1.5f;
		start();
	}

	public void ItemsShown()
	{
		Vector2 vector = shownPosition;
		startPosition = (endPosition = vector);
	}

	public void ItemsHide()
	{
		startPosition = currentPosition;
		endPosition = hiddenPosition;
		t.func = Strong.easeOut;
		t.duration = 1f;
		start();
	}

	public void ItemsHidden()
	{
		Vector2 vector = hiddenPosition;
		startPosition = (endPosition = vector);
	}
}
