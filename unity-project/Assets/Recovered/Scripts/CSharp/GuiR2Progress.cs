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

	// The offline launcher has no original data pages. Keep the completion
	// reward in the game and use only this character's saved results.
	private string GetMissionRecord()
	{
		CharacterProgress hero = PlayerSession.characterPrg[characterNum];
		int gold = 0;
		int score = 0;
		foreach (LevelProgress level in hero.levelProgress)
		{
			if (level.GetAchievementType() == AchievementType.GOLD)
			{
				gold++;
			}
			score += level.levelScore;
		}
		return $"{Characters.GetFirstName(characterNum)} {Characters.GetLastName(characterNum)}\n" +
			$"MISSIONS {hero.GetWonLevelCount()}/15\nGOLD {gold}/15\nSCORE {score}";
	}

	private void progressHandle(object sender, MouseEventArgs args)
	{
		bool right = characterNum == 0 || characterNum == 2;
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			GuiTooltip.instance.showTooltip(gameCompleted ? "CLICK TO VIEW MISSION RECORD" :
				Strings.Get(StringConsts.PROGRESS_DESC), right);
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			GuiTooltip.instance.hideTooltip();
			break;
		case MouseInteraction.MouseUp:
			if (gameCompleted && characterNum >= 0 && characterNum < PlayerSession.characterPrg.Length)
			{
				GuiTooltip.instance.showTooltip(GetMissionRecord(), right);
			}
			break;
		}
	}
}
