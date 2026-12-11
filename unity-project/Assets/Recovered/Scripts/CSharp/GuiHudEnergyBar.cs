public class GuiHudEnergyBar : GuiObjectContainer
{
	public AnimEnergyBarSize animEnergyBarSize;

	public AnimEnergyColor animEnergyColor;

	public GuiObject energyBack0;

	public GuiObject energyBack1;

	public GuiObject energyBack2;

	public GuiObject arrows1;

	public GuiObject arrows2;

	public void setEnergyUpgrade(int num)
	{
		energyBack0.visible = false;
		energyBack1.visible = false;
		energyBack2.visible = false;
		arrows1.visible = false;
		arrows2.visible = false;
		switch (num)
		{
		default:
			energyBack0.visible = true;
			break;
		case 1:
			energyBack1.visible = true;
			arrows1.visible = true;
			break;
		case 2:
			energyBack2.visible = true;
			arrows1.visible = true;
			arrows2.visible = true;
			break;
		}
	}
}
