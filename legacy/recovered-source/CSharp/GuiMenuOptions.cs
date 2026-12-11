public class GuiMenuOptions : GuiObjectContainer
{
	public GuiMenuOptions instance;

	private void Awake()
	{
		instance = this;
	}

	protected override void Start()
	{
		base.Start();
	}
}
