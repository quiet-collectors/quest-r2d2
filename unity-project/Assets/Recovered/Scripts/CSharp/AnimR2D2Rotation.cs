public class AnimR2D2Rotation : Tweenable
{
	private float fromRotation = 360f;

	private float toRotation;

	public float animDuration = 2f;

	private GuiObject obj;

	private void Start()
	{
		obj = base.gameObject.GetComponent(typeof(GuiObject)) as GuiObject;
		t = new Tween(this);
		startRotation();
	}

	private void Update()
	{
		update();
		obj.rotation = value;
	}

	private void startRotation()
	{
		t.func = None.easeNone;
		t.duration = animDuration;
		t.begin = fromRotation;
		t.finish = toRotation;
		start();
	}

	public override void onMotionFinished(Tween tween)
	{
		startRotation();
	}
}
