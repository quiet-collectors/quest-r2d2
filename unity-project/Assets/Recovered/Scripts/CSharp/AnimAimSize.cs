public class AnimAimSize : Tweenable
{
	public float fromScale = 200f;

	public float toScale = 100f;

	public float scaleDuration = 1f;

	private GuiObject obj;

	private float originalScale = 100f;

	private int originalWidth;

	private int originalHeight;

	private void Awake()
	{
		obj = (GuiObject)base.gameObject.GetComponent("GuiObject");
		t = new Tween(this);
		t.func = Strong.easeOut;
		originalWidth = obj.width;
		originalHeight = obj.height;
		value = originalScale;
	}

	private void Update()
	{
		update();
		obj.width = (int)((float)originalWidth * value / 100f);
		obj.height = (int)((float)originalHeight * value / 100f);
	}

	private void aimIn(string id)
	{
		if (base.transform.name == id)
		{
			t.begin = fromScale;
			t.finish = toScale;
			t.duration = scaleDuration;
			start();
		}
	}
}
