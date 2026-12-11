using System;

public class GuiCharacterWin : GuiObjectContainer
{
	public static GuiCharacterWin instance;

	public AnimPositionFromTo congratsAnim;

	public AnimPositionFromTo textAnim;

	private int showTextIntervalId = -1;

	private int hideContentsIntervalId = -1;

	private void Awake()
	{
		instance = this;
		visible = false;
	}

	public void Show(object sender, int num)
	{
		Show();
	}

	public void Show()
	{
		visible = true;
		congratsAnim.goToPosition(congratsAnim.name);
		Invoke("showText", 0.5f);
		Invoke("HideContents", 10f);
	}

	private void showText(object source, EventArgs e)
	{
		showText();
	}

	private void showText()
	{
		textAnim.goToPosition(textAnim.name);
	}

	public void HideContents(object source, EventArgs e)
	{
		HideContents();
	}

	public void HideContents()
	{
		congratsAnim.comeFromPosition(congratsAnim.name);
		textAnim.comeFromPosition(textAnim.name);
		Invoke("OnHidden", congratsAnim.positionFromDuration);
	}

	private void OnHidden()
	{
		visible = false;
		GuiCredits.instance.Show();
	}
}
