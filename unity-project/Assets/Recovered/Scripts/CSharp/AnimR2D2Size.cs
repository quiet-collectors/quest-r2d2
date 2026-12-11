using UnityEngine;

public class AnimR2D2Size : Tweenable
{
	public AnimR2D2Position animPositionObj;

	public float minScale = 0.5f;

	private GuiObject obj;

	private float journeyDuration;

	private int originalWidth;

	private int originalHeight;

	private void Start()
	{
		obj = base.gameObject.GetComponent(typeof(GuiObject)) as GuiObject;
		t = new Tween(this);
		originalWidth = obj.width;
		originalHeight = obj.height;
	}

	private void Update()
	{
		update();
		obj.width = (int)((float)originalWidth * value);
		obj.height = (int)((float)originalHeight * value);
	}

	private void startR2Journey()
	{
		t.begin = Random.Range(minScale, 1f);
		t.finish = Random.Range(minScale, 1f);
		t.func = None.easeNone;
		t.duration = animPositionObj.journeyDuration;
		start();
	}
}
