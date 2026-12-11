public class AnimAvatarSize : Tweenable
{
	public float fromScale = 150f;

	public float toScale = 100f;

	public float scaleDuration = 1f;

	private GuiTexture obj;

	private float originalScale = 100f;

	private int originalWidth;

	private int originalHeight;

	private void Awake()
	{
		obj = (GuiTexture)base.gameObject.GetComponent("GuiTexture");
		t = new Tween(this);
		t.func = Elastic.easeOut;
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

	public void avatarEnlarge()
	{
		t.begin = fromScale;
		t.finish = toScale;
		t.duration = scaleDuration;
		start();
	}
}
