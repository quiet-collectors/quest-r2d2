public class GuiCredits : GuiObjectContainer
{
	public static GuiCredits instance;

	public AnimColorFromTo animBlack;

	public AnimPositionFromTo animCredits;

	public AnimColorFromTo animLogos;

	private void Awake()
	{
		instance = this;
		visible = false;
	}

	private void reset()
	{
		visible = false;
		animBlack.setColorFrom(animBlack.name);
		animCredits.setPositionFrom(animCredits.name);
		animLogos.setColorFrom(animLogos.name);
	}

	public void Show(object sender, int num)
	{
		Show();
	}

	public void Show()
	{
		reset();
		visible = true;
		animBlack.goToColor(animBlack.name);
		Invoke("showCredits", animBlack.animDurationTo);
	}

	private void showCredits()
	{
		animCredits.goToPosition(animCredits.name);
		Invoke("showLogos", animCredits.positionToDuration - 0.5f);
	}

	private void showLogos()
	{
		animLogos.goToColor(animLogos.name);
		Invoke("hideLogos", 6f);
	}

	private void hideLogos()
	{
		animLogos.comeFromColor(animLogos.name);
		Invoke("hideBlack", animLogos.animDurationFrom);
	}

	private void hideBlack()
	{
		animBlack.comeFromColor(animBlack.name);
		Invoke("OnHidden", animBlack.animDurationFrom);
	}

	private void OnHidden()
	{
		visible = false;
		if (GuiMainMenuManager.instance.gameJustWon)
		{
			GuiMainMenuManager.instance.goToSection(15);
		}
		else
		{
			GuiMainMenuManager.instance.goToSection(1);
		}
	}

	public void skip()
	{
		CancelInvoke();
		animBlack.tweening = false;
		animCredits.tweening = false;
		animLogos.tweening = false;
		reset();
		OnHidden();
	}
}
