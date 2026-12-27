using System;
using UnityEngine;

public class GuiLevelGridManager : MonoBehaviour
{
	private const int shownGuiDepth = 0;

	private const int hiddenGuiDepth = 10;

	public GameObject LevelContainer;

	public AnimGridLevelShadows AnimGridLevelShadows;

	public GuiSpecialButton BackButton;

	public GuiSpecialButtonExt HelpButton;

	public AnimColorFromTo HelpIndicatorAnim;

	public GuiLabel DsGlobalScore;

	public GuiLabel LsGlobalScore;

	public GuiLabel DsGlobalPerc;

	public GuiLabel LsGlobalPerc;

	public GuiLabel RoundHours;

	public GuiLabel RoundMins;

	public GuiLabel RoundDays;

	public AnimColorFromTo ContentsAnim;

	private GuiObject DsGlobalScoreGroup;

	private GuiObject LsGlobalScoreGroup;

	private GuiObject DsGlobalPercGroup;

	private GuiObject LsGlobalPercGroup;

	private GuiObject TimeGroup;

	private GuiObject obj;

	public GridLevel[] GridLevels;

	private bool hotspotsEnabled;

	public static GuiLevelGridManager instance;

	private BackEnd _be;

	private void Awake()
	{
		instance = this;
		GameObject gameObject = GameObject.Find("BackEnd");
		if (gameObject != null)
		{
			_be = gameObject.GetComponent(typeof(BackEnd)) as BackEnd;
		}
	}

	private void DsGlobalScoreHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			GuiTooltip.instance.showTooltip(Strings.Get(StringConsts.DS_GLOBAL_SCORE));
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			GuiTooltip.instance.hideTooltip();
			break;
		}
	}

	private void DsGlobalPercHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			GuiTooltip.instance.showTooltip(Strings.Get(StringConsts.DS_GLOBAL_PERC));
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			GuiTooltip.instance.hideTooltip();
			break;
		}
	}

	private void LsGlobalScoreHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			GuiTooltip.instance.showTooltip(Strings.Get(StringConsts.LS_GLOBAL_SCORE));
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			GuiTooltip.instance.hideTooltip();
			break;
		}
	}

	private void LsGlobalPercHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			GuiTooltip.instance.showTooltip(Strings.Get(StringConsts.LS_GLOBAL_PERC));
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			GuiTooltip.instance.hideTooltip();
			break;
		}
	}

	private void TimeGroupHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			GuiTooltip.instance.showTooltip(Strings.Get(StringConsts.ROUND_TIME));
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			GuiTooltip.instance.hideTooltip();
			break;
		}
	}

	private void Start()
	{
		obj = (GuiObject)base.gameObject.GetComponent(typeof(GuiObject));
		obj.visible = false;
		Component[] componentsInChildren = LevelContainer.GetComponentsInChildren(typeof(GridLevel));
		GridLevels = new GridLevel[componentsInChildren.Length];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			int num = Convert.ToInt32(componentsInChildren[i].name.Substring(5)) - 1;
			GridLevels[num] = componentsInChildren[i] as GridLevel;
			GridLevels[num].levelID = num + 1;
			GuiObjectContainer guiObjectContainer = GridLevels[num].gameObject.GetComponent(typeof(GuiObjectContainer)) as GuiObjectContainer;
			guiObjectContainer.depth = 10;
			GridLevels[num].transform.gameObject.SetActiveRecursively(state: false);
		}
		forceRefreshGrid();
		BackButton.MouseEvent += BackButtonHandle;
		HelpButton.MouseEvent += HelpButtonHandle;
		DsGlobalScoreGroup = DsGlobalScore.Parent;
		LsGlobalScoreGroup = LsGlobalScore.Parent;
		DsGlobalPercGroup = DsGlobalPerc.Parent;
		LsGlobalPercGroup = LsGlobalPerc.Parent;
		TimeGroup = RoundHours.Parent.Parent;
		// Reuse the original panel and tooltip area for the local campaign.
		RoundMins.Parent.enabled = false;
		foreach (GuiLabel label in RoundHours.Parent.GetComponentsInChildren<GuiLabel>(true))
		{
			if (label != RoundHours) label.enabled = false;
		}
		RoundHours.Parent.HorizontalPositioning = GuiObject.HorizontalPosition.Center;
		RoundHours.Parent.x = 0;
		RoundHours.Parent.width = TimeGroup.width;
		RoundHours.HorizontalPositioning = GuiObject.HorizontalPosition.Center;
		RoundHours.x = 0;
		RoundHours.width = TimeGroup.width;
		RoundHours.GUIStyle.alignment = TextAnchor.MiddleCenter;
		DsGlobalScoreGroup.MouseEvent += DsGlobalScoreHandle;
		DsGlobalPercGroup.MouseEvent += DsGlobalPercHandle;
		LsGlobalScoreGroup.MouseEvent += LsGlobalScoreHandle;
		LsGlobalPercGroup.MouseEvent += LsGlobalPercHandle;
		TimeGroup.MouseEvent += TimeGroupHandle;
		if (_be.IsLoggedIn)
		{
			return;
		}
		GameObject gameObject = GameObject.Find("GUI/GUILevelGrid/Contents/DarkSideScore");
		gameObject.SetActiveRecursively(state: false);
		GameObject gameObject2 = GameObject.Find("GUI/GUILevelGrid/Contents/LightSideScore");
		gameObject2.SetActiveRecursively(state: false);
		GameObject gameObject3 = GameObject.Find("GUI/GUILevelGrid/Contents/RoundInfo");
		gameObject3.SetActiveRecursively(state: false);
		for (int j = 0; j < 15; j++)
		{
			GameObject gameObject4 = GameObject.Find($"GUI/GUILevelGrid/Contents/GridLevels/Level{j + 1}/GuiContainer/LevelContainer/Tip/TipConquered/DarkSide");
			if (gameObject4 != null)
			{
				gameObject4.SetActiveRecursively(state: false);
			}
			GameObject gameObject5 = GameObject.Find($"GUI/GUILevelGrid/Contents/GridLevels/Level{j + 1}/GuiContainer/LevelContainer/Tip/TipConquered/DsShade");
			if (gameObject5 != null)
			{
				gameObject5.SetActiveRecursively(state: false);
			}
			GameObject gameObject6 = GameObject.Find($"GUI/GUILevelGrid/Contents/GridLevels/Level{j + 1}/GuiContainer/LevelContainer/Tip/TipConquered/LightScore");
			if (gameObject6 != null)
			{
				gameObject6.SetActiveRecursively(state: false);
			}
			GameObject gameObject7 = GameObject.Find($"GUI/GUILevelGrid/Contents/GridLevels/Level{j + 1}/GuiContainer/LevelContainer/Tip/TipConquered/LsShade");
			if (gameObject7 != null)
			{
				gameObject7.SetActiveRecursively(state: false);
			}
		}
	}

	private void BackButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			BackButton.playOverAnim();
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			BackButton.playOutAnim();
			break;
		case MouseInteraction.MouseUp:
			CancelInvoke();
			BackButton.playOutAnim();
			BackButton.MouseEnabled = false;
			GuiMainMenuManager.instance.goToSection(2);
			break;
		}
	}

	private void HelpButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			HelpButton.playOverAnim();
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			HelpButton.playOutAnim();
			break;
		case MouseInteraction.MouseUp:
			disableButtons();
			GuiCharacterName.instance.hide();
			GuiHelpPopup.instance.showPopup();
			break;
		}
	}

	private void Update()
	{
		if (GuiMainMenuManager.GetCurrentSection() != 5)
		{
			return;
		}
		if (!hotspotsEnabled)
		{
			return;
		}
		GuiEvent lastEvent = Picker3D.GetLastEvent(27);
		if (lastEvent == null)
		{
			return;
		}
		GridLevel gridLevel = lastEvent.go.transform.parent.GetComponent(typeof(GridLevel)) as GridLevel;
		if (gridLevel == null)
		{
			return;
		}
		GuiObjectContainer guiObjectContainer = lastEvent.go.transform.parent.GetComponent(typeof(GuiObjectContainer)) as GuiObjectContainer;
		switch (lastEvent.type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			gridLevel.playOver();
			guiObjectContainer.depth = 0;
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			gridLevel.playOut();
			guiObjectContainer.depth = 10;
			break;
		case MouseInteraction.MouseUp:
			if (gridLevel.levelStatus == 0)
			{
				SoundManager.PlaySound(SndId.SND_GALAXY_MISSION_SELECT);
				gridLevel.playOut();
				hotspotsEnabled = false;
				selectLevel(gridLevel.levelID);
			}
			break;
		}
	}

	public void refreshGrid()
	{
		forceRefreshGrid();
	}

	public void forceRefreshGrid()
	{
		LsGlobalScore.text = Grid.GetTotalLightSideScore().ToString();
		DsGlobalScore.text = Grid.GetTotalDarkSideScore().ToString();
		LsGlobalPerc.text = Grid.GetTotalLightSidePerc() + "%";
		DsGlobalPerc.text = Grid.GetTotalDarkSidePerc() + "%";
		RoundDays.text = "MISSIONS";
		RoundHours.text = "";
		if (PlayerSession.selectedCharacter != -1)
		{
			CharacterProgress hero = PlayerSession.characterPrg[PlayerSession.selectedCharacter];
			RoundHours.text = hero.GetWonLevelCount() + " / " + hero.levelProgress.Length;
			for (int i = 0; i < GridLevels.Length; i++)
			{
				GridLevels[i].scoreLightSide = Grid.GetLightSideScoreForLevel(i);
				GridLevels[i].scoreDarkSide = Grid.GetDarkSideScoreForLevel(i);
				AchievementType achievementType = PlayerSession.characterPrg[PlayerSession.selectedCharacter].levelProgress[i].GetAchievementType();
				GridLevels[i].setStatus((int)LevelUnLockRules.GetLevelStatus(i + 1), (int)Grid.GetConquerorForLevel(i), achievementType, _be.IsLoggedIn);
			}
		}
	}

	private void reset()
	{
		enableButtons();
		HelpIndicatorAnim.setColorFrom(HelpIndicatorAnim.name);
		Invoke("hideHelpArrow", 3f);
	}

	public void enableButtons()
	{
		BackButton.MouseEnabled = true;
		HelpButton.MouseEnabled = true;
		hotspotsEnabled = true;
	}

	public void disableButtons()
	{
		BackButton.MouseEnabled = false;
		HelpButton.MouseEnabled = false;
		hotspotsEnabled = false;
	}

	private void hideHelpArrow()
	{
		HelpIndicatorAnim.goToColor(HelpIndicatorAnim.name);
	}

	public void Show(object sender, int num)
	{
		Show();
	}

	public void Show()
	{
		refreshGrid();
		obj.visible = true;
		reset();
		showContents();
	}

	private void hideLevelGridGUI()
	{
	}

	public void Hide()
	{
		hotspotsEnabled = false;
		hideContents();
		Invoke("hideLevelGridGUI", 0.5f);
	}

	private void OnHidden()
	{
		obj.visible = false;
	}

	public void showContents()
	{
		showLevels();
		Invoke("showGui", 0.5f);
	}

	public void showGui()
	{
		ContentsAnim.goToColor(ContentsAnim.name);
	}

	public void hideContents()
	{
		hideLevels();
		ContentsAnim.comeFromColor(ContentsAnim.name);
		Invoke("OnHidden", 0.5f);
	}

	private void showLevels()
	{
		setLevelsVisible(visible: true);
		for (int i = 0; i < GridLevels.Length; i++)
		{
			GridLevels[i].goToPosition();
		}
		Invoke("showLevelShadows", 0.5f);
		Invoke("onLevelsShown", 0.75f);
	}

	private void hideLevels()
	{
		hideLevelShadows();
		for (int i = 0; i < GridLevels.Length; i++)
		{
			GridLevels[i].comeFromPosition();
		}
		Invoke("onLevelsHidden", 0.75f);
	}

	private void showLevelShadows()
	{
		AnimGridLevelShadows.showShadows();
	}

	private void hideLevelShadows()
	{
		AnimGridLevelShadows.hideShadows();
	}

	private void onLevelsShown()
	{
		SoundManager.PlaySound(SndId.SND_GALAXY_POPUP);
	}

	private void onLevelsHidden()
	{
		setLevelsVisible(visible: false);
	}

	private void setLevelsShown()
	{
		setLevelsVisible(visible: true);
		for (int i = 0; i < GridLevels.Length; i++)
		{
			GridLevels[i].setPosition();
		}
	}

	private void setLevelsVisible(bool visible)
	{
		for (int i = 0; i < GridLevels.Length; i++)
		{
			GridLevels[i].setVisible(visible);
		}
	}

	private void selectLevel(int lvl)
	{
		GuiLevelSelected.selectedMission = lvl;
		GuiMainMenuManager.instance.goToSection(8);
	}
}
