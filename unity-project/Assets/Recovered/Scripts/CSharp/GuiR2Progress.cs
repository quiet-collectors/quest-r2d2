using UnityEngine;

public class GuiR2Progress : GuiObjectContainer
{
	public GuiObject ProgressBar;

	public GuiObject BluePrint;

	public GuiObject ProgressIcon;

	public AnimColorFromTo arrowAnim;

	public int minProgressWidth = 12;

	public int maxProgressWidth = 130;

	public int characterNum = -1;

	private bool gameCompleted;

	private GuiR2Progress progressObj;

	protected override void Start()
	{
		base.Start();
		progressObj = (GuiR2Progress)base.gameObject.GetComponent(typeof(GuiR2Progress));
		progressObj.MouseEvent += progressHandle;
	}

	public void setR2D2Progress(float value)
	{
		setR2D2Progress(value, hascharacterJustWon: false);
	}

	public void setR2D2Progress(float value, bool hascharacterJustWon)
	{
		float num = minProgressWidth + (int)Mathf.Round(value * (float)(maxProgressWidth - minProgressWidth));
		ProgressBar.width = (int)num;
		if (!hascharacterJustWon)
		{
			if (value == 1f)
			{
				setBlueprint();
			}
			else
			{
				hideBlueprint();
			}
		}
		else
		{
			Invoke("showBlueprint", 1f);
		}
	}

	public void showBlueprint()
	{
		switch (GuiMainMenuManager.instance.characterJustWon)
		{
		case 0:
			GuiCharSelManager.instance.particlesObiwan.Emit();
			break;
		case 1:
			GuiCharSelManager.instance.particlesAnakin.Emit();
			break;
		case 2:
			GuiCharSelManager.instance.particlesAsajj.Emit();
			break;
		case 3:
			GuiCharSelManager.instance.particlesDooku.Emit();
			break;
		}
		setBlueprint();
		GuiMainMenuManager.instance.characterJustWon = -1;
	}

	private void hideArrow()
	{
		arrowAnim.goToColor(arrowAnim.name);
	}

	private void setBlueprint()
	{
		gameCompleted = true;
		ProgressIcon.visible = false;
		BluePrint.visible = true;
		Invoke("hideArrow", 3f);
	}

	private void hideBlueprint()
	{
		gameCompleted = false;
		ProgressIcon.visible = true;
		BluePrint.visible = false;
		Invoke("hideArrow", 0f);
	}

	private void progressHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			if (gameCompleted)
			{
				if (characterNum == 1 || characterNum == 3)
				{
					GuiTooltip.instance.showTooltip(Strings.Get(StringConsts.BLUEPRINT_DESC), rightFromCursor: false);
				}
				else
				{
					GuiTooltip.instance.showTooltip(Strings.Get(StringConsts.BLUEPRINT_DESC), rightFromCursor: true);
				}
			}
			else if (characterNum == 1 || characterNum == 3)
			{
				GuiTooltip.instance.showTooltip(Strings.Get(StringConsts.PROGRESS_DESC), rightFromCursor: false);
			}
			else
			{
				GuiTooltip.instance.showTooltip(Strings.Get(StringConsts.PROGRESS_DESC), rightFromCursor: true);
			}
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			GuiTooltip.instance.hideTooltip();
			break;
		case MouseInteraction.MouseUp:
			if (gameCompleted)
			{
				switch (characterNum)
				{
				case 0:
					Application.OpenURL(ConfigParams.ObiWanDataPage);
					break;
				case 1:
					Application.OpenURL(ConfigParams.AnakinDataPage);
					break;
				case 2:
					Application.OpenURL(ConfigParams.AsajjDataPage);
					break;
				case 3:
					Application.OpenURL(ConfigParams.DookuDataPage);
					break;
				}
			}
			break;
		}
	}
}
