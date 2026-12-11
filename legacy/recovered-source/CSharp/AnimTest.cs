public class AnimTest : Tweenable
{
	public float fromRotation;

	public float toRotation;

	public float animDuration = 2f;

	public GuiTexture R2D2Obj;

	public GuiTexture R2D2LightObj;

	private void Start()
	{
		t = new Tween(this);
		Swing();
	}

	private void Update()
	{
		update();
		float rotation = value;
		R2D2LightObj.rotation = rotation;
		R2D2Obj.rotation = rotation;
	}

	private void Swing()
	{
		t.func = Regular.easeInOut;
		t.duration = animDuration;
		t.begin = fromRotation;
		t.finish = toRotation;
		start();
	}

	public override void onMotionFinished(Tween tween)
	{
		t.yoyo();
	}
}
