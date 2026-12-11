public class GuiLevelScore : GuiObjectContainer
{
	public GuiLabel score;

	public GuiObject aim;

	public GuiLabel count;

	public GuiLabel title;

	public AnimColorFromTo colorAnim;

	public AnimSizeFromTo aimSizeAnim;

	protected override void Start()
	{
		base.Start();
	}

	public void playAnimIn()
	{
		colorAnim.goToColor(colorAnim.name);
		aimSizeAnim.goToSize(aimSizeAnim.name);
	}
}
