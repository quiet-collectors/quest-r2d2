using UnityEngine;

public class AnimR2D2Position : Tweenable
{
	public float journeyDuration = 10f;

	public float waitBetween = 2f;

	[HideInInspector]
	public Vector3 startPosition;

	[HideInInspector]
	public Vector3 endPosition;

	[HideInInspector]
	public Vector3 currentPosition;

	private bool right2left;

	private GuiObject obj;

	private int originalWidth;

	private void Awake()
	{
		obj = (GuiObject)base.gameObject.GetComponent("GuiObject");
		t = new Tween(this);
		originalWidth = (int)obj.finalRect.width;
		Vector3 vector = new Vector3(-obj.width * 2, -obj.height * 2);
		startPosition = (currentPosition = (endPosition = vector));
	}

	private void Update()
	{
		update();
		currentPosition = Vector3.Lerp(startPosition, endPosition, value);
		obj.x = (int)currentPosition.x;
		obj.y = (int)currentPosition.y;
	}

	private void startR2Journey()
	{
		right2left = Mathf.Round(Random.value) == 1f;
		int num;
		int num2;
		if (right2left)
		{
			num = (int)((float)GuiParameters.nativeScreenWidth * GuiParameters.scaleFactorX + (float)(originalWidth * 2));
			num2 = -originalWidth * 2;
		}
		else
		{
			num = -originalWidth * 2;
			num2 = (int)((float)GuiParameters.nativeScreenWidth * GuiParameters.scaleFactorX + (float)(originalWidth * 2));
		}
		int num3 = (int)(Random.value * (float)GuiParameters.nativeScreenHeight * GuiParameters.scaleFactorY);
		int num4 = (int)(Random.value * (float)GuiParameters.nativeScreenHeight);
		ref Vector3 reference = ref startPosition;
		reference = new Vector3(num, num3);
		ref Vector3 reference2 = ref endPosition;
		reference2 = new Vector3(num2, num4);
		t.func = None.easeNone;
		t.duration = journeyDuration;
		start();
	}

	public override void onMotionFinished(Tween tween)
	{
		Invoke("sendStartR2Journey", waitBetween);
	}

	private void sendStartR2Journey()
	{
		SendMessage("startR2Journey", SendMessageOptions.DontRequireReceiver);
	}
}
