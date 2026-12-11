using UnityEngine;

public class AnimPositionFromTo : Tweenable
{
	public Vector3 positionTo;

	public Vector3 positionFrom;

	public float positionToDuration;

	public float positionFromDuration;

	public easings easingTo;

	public easings easingFrom;

	public bool modifiedOnStart;

	public bool playOnStart;

	public bool yoyoLoop;

	private Vector3 positionStart;

	private Vector3 positionEnd;

	private Vector3 positionOriginal;

	private GuiObject obj;

	public bool tweening;

	public AnimPositionFromTo()
	{
		ref Vector3 reference = ref positionTo;
		reference = new Vector3(0f, 0f, 0f);
		positionTo = positionTo;
		ref Vector3 reference2 = ref positionFrom;
		reference2 = new Vector3(0f, 0f, 0f);
		positionFrom = positionFrom;
		positionToDuration = 0.5f;
		positionFromDuration = 0.5f;
		modifiedOnStart = true;
		base._002Ector();
	}

	private void Awake()
	{
		tweening = false;
		obj = (GuiObject)base.gameObject.GetComponent(typeof(GuiObject));
		t = new Tween(this);
		ref Vector3 reference = ref positionOriginal;
		reference = new Vector3(obj.x, obj.y, 0f);
		if (modifiedOnStart)
		{
			positionStart = (positionEnd = positionFrom);
			obj.x = (int)positionStart.x;
			obj.y = (int)positionStart.y;
		}
		else
		{
			positionStart = (positionEnd = positionOriginal);
		}
		t.duration = positionToDuration;
		t.func = getEasingFunction((int)easingTo);
		t.rewind();
		if (playOnStart)
		{
			goToPosition(base.name);
		}
	}

	private void Update()
	{
		if (tweening)
		{
			update();
			Vector3 vector = Vector3.Lerp(positionStart, positionEnd, value);
			obj.x = (int)vector.x;
			obj.y = (int)vector.y;
		}
	}

	public void returnToPosition()
	{
		goToPosition(base.name);
	}

	public void goToPosition(string id)
	{
		if (base.name == id)
		{
			tweening = true;
			t.begin = 0f;
			t.finish = 1f;
			t.duration = positionToDuration;
			t.func = getEasingFunction((int)easingTo);
			positionStart = positionFrom;
			positionEnd = positionTo;
			start();
			if (yoyoLoop)
			{
				Invoke("returnFromPosition", positionToDuration);
			}
		}
	}

	public void setPosition(string id)
	{
		if (base.name == id)
		{
			goToPosition(id);
			t.fforward();
		}
	}

	public void returnFromPosition()
	{
		comeFromPosition(base.name);
	}

	public void comeFromPosition(string id)
	{
		if (!(base.name == id))
		{
			return;
		}
		tweening = true;
		if (t == null)
		{
			Debug.Log("Warning t is null. Prevent a browser crash.");
			return;
		}
		t.begin = 0f;
		t.finish = 1f;
		t.duration = positionFromDuration;
		t.func = getEasingFunction((int)easingFrom);
		positionStart = positionTo;
		positionEnd = positionFrom;
		start();
		if (yoyoLoop)
		{
			Invoke("returnToPosition", positionFromDuration);
		}
	}

	public void setPositionTo(string id)
	{
		if (base.name == id)
		{
			goToPosition(id);
			t.fforward();
		}
	}

	public void setPositionFrom(string id)
	{
		if (base.name == id)
		{
			comeFromPosition(id);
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
