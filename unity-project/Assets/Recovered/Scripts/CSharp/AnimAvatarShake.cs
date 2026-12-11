public class AnimAvatarShake : Tweenable
{
	public float fromRotation = 30f;

	public float toRotation;

	public float rotationDuration = 1f;

	private GuiObject obj;

	private void Awake()
	{
		obj = (GuiObject)base.gameObject.GetComponent("GuiObject");
		t = new Tween(this);
		t.duration = rotationDuration;
		t.func = Elastic.easeOut;
	}

	private void Update()
	{
		update();
		obj.rotation = value;
	}

	public void avatarShake()
	{
		t.begin = fromRotation;
		t.finish = toRotation;
		t.duration = rotationDuration;
		start();
	}
}
