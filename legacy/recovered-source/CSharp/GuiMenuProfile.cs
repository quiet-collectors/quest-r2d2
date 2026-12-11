public class GuiMenuProfile : GuiObjectContainer
{
	public GuiMenuProfile instance;

	private void Awake()
	{
		instance = this;
	}

	protected override void Start()
	{
		base.Start();
	}
}
