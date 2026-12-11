using UnityEngine;

public class AnimR2D2Light : Tweenable
{
	public float animDuration = 2f;

	public AudioSource beep;

	private Color fromColor;

	private Color toColor;

	private GuiObject obj;

	public AnimR2D2Light()
	{
		ref Color reference = ref fromColor;
		reference = new Color(1f, 1f, 1f, 1f);
		fromColor = fromColor;
		ref Color reference2 = ref toColor;
		reference2 = new Color(1f, 1f, 1f, 0f);
		toColor = toColor;
		base._002Ector();
	}

	private void Awake()
	{
		obj = (GuiObject)base.gameObject.GetComponent("GuiObject");
		t = new Tween(this);
	}

	private void Start()
	{
		startFlash();
	}

	private void Update()
	{
		update();
		obj.color = Color.Lerp(fromColor, toColor, value);
	}

	private void startFlash()
	{
		beep.Play();
		t.duration = animDuration;
		t.begin = 0f;
		t.finish = 1f;
		start();
	}

	public override void onMotionFinished(Tween tween)
	{
		startFlash();
	}
}
