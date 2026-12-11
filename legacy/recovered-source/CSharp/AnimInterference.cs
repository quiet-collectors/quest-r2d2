using UnityEngine;

public class AnimInterference : Tweenable
{
	public float slideDuration = 1f;

	private Vector3 startPosition;

	private Vector3 endPosition;

	private Vector3 currentPosition;

	private GuiTexture obj;

	private void Awake()
	{
		obj = (GuiTexture)base.gameObject.GetComponent("GuiTexture");
		t = new Tween(this);
		Vector3 vector = new Vector3(0f, 0f, 0f);
		startPosition = (endPosition = vector);
	}

	private void Start()
	{
		startInterference();
	}

	private void Update()
	{
		update();
		currentPosition = Vector3.Lerp(startPosition, endPosition, value);
		obj.x = (int)(GuiParameters.scaleFactorX * currentPosition.x);
		obj.y = (int)(GuiParameters.scaleFactorY * currentPosition.y);
	}

	private void startInterference()
	{
		ref Vector3 reference = ref startPosition;
		reference = new Vector3(0f, 0f, 0f);
		ref Vector3 reference2 = ref endPosition;
		reference2 = new Vector3(0f, obj.texture.height, 0f);
		t.func = None.easeNone;
		t.duration = slideDuration;
		start();
	}

	public override void onMotionFinished(Tween tween)
	{
		startInterference();
	}
}
