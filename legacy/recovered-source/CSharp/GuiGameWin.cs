public class GuiGameWin : GuiObjectContainer
{
	public static GuiGameWin instance;

	public AnimPositionFromTo titleAnim;

	public AnimPositionFromTo textAnim;

	public AnimColorFromTo animColorIcon1;

	public AnimColorFromTo animColorIcon2;

	public AnimColorFromTo animColorIcon3;

	public AnimColorFromTo animColorIcon4;

	private AnimPositionFromTo animPosIcon1;

	private AnimPositionFromTo animPosIcon2;

	private AnimPositionFromTo animPosIcon3;

	private AnimPositionFromTo animPosIcon4;

	private void Awake()
	{
		instance = this;
		animPosIcon1 = (AnimPositionFromTo)animColorIcon1.gameObject.GetComponent(typeof(AnimPositionFromTo));
		animPosIcon2 = (AnimPositionFromTo)animColorIcon2.gameObject.GetComponent(typeof(AnimPositionFromTo));
		animPosIcon3 = (AnimPositionFromTo)animColorIcon3.gameObject.GetComponent(typeof(AnimPositionFromTo));
		animPosIcon4 = (AnimPositionFromTo)animColorIcon4.gameObject.GetComponent(typeof(AnimPositionFromTo));
		visible = false;
	}

	public void Show(object sender, int num)
	{
		Show();
	}

	public void Show()
	{
		visible = true;
		titleAnim.goToPosition(titleAnim.name);
		Invoke("showText", 1f);
	}

	private void showText()
	{
		textAnim.goToPosition(textAnim.name);
		Invoke("showIcons", 0.5f);
	}

	private void showIcons()
	{
		animColorIcon1.goToColor(animColorIcon1.name);
		animColorIcon2.goToColor(animColorIcon2.name);
		animColorIcon3.goToColor(animColorIcon3.name);
		animColorIcon4.goToColor(animColorIcon4.name);
		Invoke("moveIcons", animColorIcon1.duration + 1f);
	}

	private void moveIcons()
	{
		animPosIcon1.goToPosition(animPosIcon1.name);
		animPosIcon2.goToPosition(animPosIcon2.name);
		animPosIcon3.goToPosition(animPosIcon3.name);
		animPosIcon4.goToPosition(animPosIcon4.name);
		Invoke("hideIcons", animPosIcon1.duration);
	}

	private void hideIcons()
	{
		animColorIcon1.comeFromColor(animColorIcon1.name);
		animColorIcon2.comeFromColor(animColorIcon2.name);
		animColorIcon3.comeFromColor(animColorIcon3.name);
		animColorIcon4.comeFromColor(animColorIcon4.name);
		Invoke("showShip", 0.6f);
	}

	private void showShip()
	{
		GuiLevelGridManager.instance.GridLevels[1].setVisible(visible: true);
		GuiLevelGridManager.instance.GridLevels[1].goToSelected();
		Invoke("HideContents", 4f);
	}

	public void HideContents()
	{
		titleAnim.comeFromPosition(titleAnim.name);
		textAnim.comeFromPosition(textAnim.name);
		GuiLevelGridManager.instance.GridLevels[1].comeFromSelected();
		Invoke("OnHidden", titleAnim.positionFromDuration);
	}

	private void OnHidden()
	{
		visible = false;
		GuiMainMenuManager.instance.goToSection(1);
	}
}
