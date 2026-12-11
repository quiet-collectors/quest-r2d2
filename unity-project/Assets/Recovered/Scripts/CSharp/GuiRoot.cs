public class GuiRoot : GuiObjectContainer
{
	public override void OnEnable()
	{
		width = GuiParameters.nativeScreenWidth;
		height = GuiParameters.nativeScreenHeight;
		ProportionalPosition = ProportionalPos.Both;
		ProportionalScale = ProportionalSca.Both;
	}
}
