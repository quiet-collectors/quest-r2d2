public class AnimLivesShake : Tweenable
{
	public float fromRotation = 30f;

	public float toRotation;

	public float rotationDuration = 1f;

	private GuiLabel obj;

	private void Awake()
	{
		obj = (GuiLabel)base.gameObject.GetComponent("GuiLabel");
		t = new Tween(this);
		t.duration = rotationDuration;
		t.func = Elastic.easeOut;
	}

	private void Update()
	{
		update();
		obj.rotation = value;
	}

	public void livesShake()
	{
		t.begin = fromRotation;
		t.finish = toRotation;
		t.duration = rotationDuration;
		start();
	}
}
