using UnityEngine;

public class AnimSizeFromTo : Tweenable
{
	public Vector2 scaleTo;

	public Vector2 scaleFrom;

	public float scaleToDuration;

	public float scaleFromDuration;

	public easings easingTo;

	public easings easingFrom;

	public bool modifiedOnStart;

	public bool playOnStart;

	public bool yoyoLoop;

	private float xScaleOriginal;

	private float xScaleStart;

	private float xScaleEnd;

	private float yScaleOriginal;

	private float yScaleStart;

	private float yScaleEnd;

	private int originalWidth;

	private int originalHeight;

	private GuiObject obj;

	public bool tweening;

	public AnimSizeFromTo()
	{
		ref Vector2 reference = ref scaleTo;
		reference = new Vector2(1f, 1f);
		scaleTo = scaleTo;
		ref Vector2 reference2 = ref scaleFrom;
		reference2 = new Vector2(1f, 1f);
		scaleFrom = scaleFrom;
		scaleToDuration = 0.5f;
		scaleFromDuration = 0.5f;
		modifiedOnStart = true;
		xScaleOriginal = 1f;
		yScaleOriginal = 1f;
	}

	private void Awake()
	{
		tweening = false;
		obj = (GuiObject)base.gameObject.GetComponent(typeof(GuiObject));
		t = new Tween(this);
		if (obj is GuiTexture image) image.EnsureInitialSize();
		originalWidth = obj.width;
		originalHeight = obj.height;
		if (modifiedOnStart)
		{
			xScaleStart = (xScaleEnd = scaleFrom.x);
			yScaleStart = (yScaleEnd = scaleFrom.y);
			obj.width = (int)((float)originalWidth * (xScaleStart + value * (xScaleEnd - xScaleStart)));
			obj.height = (int)((float)originalHeight * (yScaleStart + value * (yScaleEnd - yScaleStart)));
		}
		else
		{
			xScaleStart = (xScaleEnd = xScaleOriginal);
			yScaleStart = (yScaleEnd = yScaleOriginal);
		}
		t.duration = scaleToDuration;
		t.func = getEasingFunction((int)easingTo);
		t.rewind();
		if (playOnStart)
		{
			goToSize(base.name);
		}
	}

	private void Update()
	{
		if (tweening)
		{
			update();
			obj.width = (int)((float)originalWidth * (xScaleStart + value * (xScaleEnd - xScaleStart)));
			obj.height = (int)((float)originalHeight * (yScaleStart + value * (yScaleEnd - yScaleStart)));
		}
	}

	public void returnToSize()
	{
		goToSize(base.name);
	}

	public void goToSize(string id)
	{
		if (t == null)
		{
			Debug.Log("Warning t is null at AnimSizeFrom.goToSize");
		}
		else if (base.name == id)
		{
			tweening = true;
			t.begin = 0f;
			t.finish = 1f;
			t.duration = scaleToDuration;
			t.func = getEasingFunction((int)easingTo);
			xScaleStart = scaleFrom.x;
			xScaleEnd = scaleTo.x;
			yScaleStart = scaleFrom.y;
			yScaleEnd = scaleTo.y;
			start();
			if (yoyoLoop)
			{
				Invoke("returnFromSize", scaleToDuration);
			}
		}
	}

	public void returnFromSize()
	{
		comeFromSize(base.name);
	}

	public void comeFromSize(string id)
	{
		if (base.name == id)
		{
			tweening = true;
			t.begin = 0f;
			t.finish = 1f;
			t.duration = scaleFromDuration;
			t.func = getEasingFunction((int)easingFrom);
			xScaleStart = scaleTo.x;
			xScaleEnd = scaleFrom.x;
			yScaleStart = scaleTo.y;
			yScaleEnd = scaleFrom.y;
			start();
			if (yoyoLoop)
			{
				Invoke("returnToSize", scaleFromDuration);
			}
		}
	}

	public void setSize(string id)
	{
		if (base.name == id)
		{
			goToSize(id);
			t.fforward();
		}
	}

	public override void onMotionFinished(Tween tween)
	{
		if (!yoyoLoop)
		{
			tweening = false;
		}
	}
}
