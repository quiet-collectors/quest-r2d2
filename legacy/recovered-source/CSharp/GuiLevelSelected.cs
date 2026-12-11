using UnityEngine;

public class GuiLevelSelected : MonoBehaviour
{
	public static GuiLevelSelected instance;

	[HideInInspector]
	public GameObject LevelSelectedContainer;

	public GuiSpecialButton BackButton;

	public GuiSpecialButton StartButton;

	public GuiLabel DsPerc;

	public GuiLabel LsPerc;

	public GuiLabel MissionTitle;

	public GuiLabel MissionObjective;

	public GuiLabel MissionBrief;

	public GuiObjectiveImage MissionImage;

	public GuiTexture CharacterIcon;

	public GuiLabel CharacterName;

	public GuiLabel HighScore;

	public GuiGroup NoAchievement;

	public GuiGroup BronceAchievement;

	public GuiGroup SilverAchievement;

	public GuiGroup GoldAchievement;

	public Texture2D ObiwanIcon;

	public Texture2D AnakinIcon;

	public Texture2D AsajjIcon;

	public Texture2D DookuIcon;

	public AnimColorFromTo ContentsAnim;

	public GuiGroup darkSideScore;

	public GuiGroup lightSideScore;

	public static int selectedMission = -1;

	public static GridLevel selectedGridLevel;

	private GuiObject obj;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		obj = (GuiObject)base.gameObject.GetComponent(typeof(GuiObject));
		obj.visible = false;
		BackButton.MouseEvent += BackButtonHandle;
		StartButton.MouseEvent += StartButtonHandle;
		GameObject gameObject = GameObject.Find("BackEnd");
		if (gameObject != null)
		{
			BackEnd backEnd = gameObject.GetComponent(typeof(BackEnd)) as BackEnd;
			if (!backEnd.IsLoggedIn)
			{
				darkSideScore.visible = false;
				lightSideScore.visible = false;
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
			BackButton.MouseEnabled = false;
			hideLevel();
			Invoke("onLevelHidden", 0.5f);
			break;
		}
	}

	private void StartButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			StartButton.playOverAnim();
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			StartButton.playOutAnim();
			break;
		case MouseInteraction.MouseUp:
			SoundManager.PlaySound(Vector3.up, SndId.SND_GALAXY_STARTGAME);
			CancelInvoke();
			StartButton.MouseEnabled = false;
			GuiMainMenuManager.instance.goToSection(0);
			break;
		}
	}

	private void reset()
	{
		BackButton.MouseEnabled = true;
		StartButton.MouseEnabled = true;
		colorizeGui();
		CharacterName.text = Characters.GetFirstName(PlayerSession.selectedCharacter);
		switch (PlayerSession.selectedCharacter)
		{
		case 0:
			CharacterIcon.texture = ObiwanIcon;
			break;
		case 1:
			CharacterIcon.texture = AnakinIcon;
			break;
		case 2:
			CharacterIcon.texture = AsajjIcon;
			break;
		case 3:
			CharacterIcon.texture = DookuIcon;
			break;
		}
		HighScore.text = PlayerSession.characterPrg[PlayerSession.selectedCharacter].levelProgress[selectedMission - 1].levelScore.ToString();
		NoAchievement.visible = false;
		BronceAchievement.visible = false;
		SilverAchievement.visible = false;
		GoldAchievement.visible = false;
		switch (PlayerSession.characterPrg[PlayerSession.selectedCharacter].levelProgress[selectedMission - 1].GetAchievementType())
		{
		case AchievementType.NONE:
			NoAchievement.visible = true;
			break;
		case AchievementType.BRONZE:
			BronceAchievement.visible = true;
			break;
		case AchievementType.SILVER:
			SilverAchievement.visible = true;
			break;
		case AchievementType.GOLD:
			GoldAchievement.visible = true;
			break;
		}
		DsPerc.text = Grid.GetDarkSideScoreForLevel(selectedMission - 1) + "%";
		LsPerc.text = Grid.GetLightSideScoreForLevel(selectedMission - 1) + "%";
		MissionTitle.text = Strings.Get(StringConsts.MISSION) + " " + selectedMission;
		MissionImage.setObjectiveImage(selectedMission);
		switch (selectedMission)
		{
		case 1:
			if (PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter) == Team.REPUBLIC)
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_LIGHT1);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_LIGHT1);
			}
			else
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_DARK1);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_DARK1);
			}
			break;
		case 2:
			if (PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter) == Team.REPUBLIC)
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_LIGHT2);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_LIGHT2);
			}
			else
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_DARK2);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_DARK2);
			}
			break;
		case 3:
			if (PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter) == Team.REPUBLIC)
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_LIGHT3);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_LIGHT3);
			}
			else
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_DARK3);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_DARK3);
			}
			break;
		case 4:
			if (PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter) == Team.REPUBLIC)
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_LIGHT4);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_LIGHT4);
			}
			else
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_DARK4);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_DARK4);
			}
			break;
		case 5:
			if (PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter) == Team.REPUBLIC)
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_LIGHT5);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_LIGHT5);
			}
			else
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_DARK5);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_DARK5);
			}
			break;
		case 6:
			if (PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter) == Team.REPUBLIC)
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_LIGHT6);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_LIGHT6);
			}
			else
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_DARK6);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_DARK6);
			}
			break;
		case 7:
			if (PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter) == Team.REPUBLIC)
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_LIGHT7);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_LIGHT7);
			}
			else
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_DARK7);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_DARK7);
			}
			break;
		case 8:
			if (PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter) == Team.REPUBLIC)
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_LIGHT8);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_LIGHT8);
			}
			else
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_DARK8);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_DARK8);
			}
			break;
		case 9:
			if (PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter) == Team.REPUBLIC)
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_LIGHT9);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_LIGHT9);
			}
			else
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_DARK9);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_DARK9);
			}
			break;
		case 10:
			if (PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter) == Team.REPUBLIC)
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_LIGHT10);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_LIGHT10);
			}
			else
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_DARK10);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_DARK10);
			}
			break;
		case 11:
			if (PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter) == Team.REPUBLIC)
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_LIGHT11);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_LIGHT11);
			}
			else
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_DARK11);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_DARK11);
			}
			break;
		case 12:
			if (PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter) == Team.REPUBLIC)
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_LIGHT12);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_LIGHT12);
			}
			else
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_DARK12);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_DARK12);
			}
			break;
		case 13:
			if (PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter) == Team.REPUBLIC)
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_LIGHT13);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_LIGHT13);
			}
			else
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_DARK13);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_DARK13);
			}
			break;
		case 14:
			if (PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter) == Team.REPUBLIC)
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_LIGHT14);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_LIGHT14);
			}
			else
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_DARK14);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_DARK14);
			}
			break;
		case 15:
			if (PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter) == Team.REPUBLIC)
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_LIGHT15);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_LIGHT15);
			}
			else
			{
				MissionObjective.text = Strings.Get(StringConsts.MISSION_TITLE_DARK15);
				MissionBrief.text = Strings.Get(StringConsts.MISSION_BRIEF_DARK15);
			}
			break;
		}
	}

	private void colorizeGui()
	{
		BroadcastMessage("setTeamColor", PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter), SendMessageOptions.DontRequireReceiver);
	}

	public void Show(object sender, int num)
	{
		Show();
	}

	public void Show()
	{
		obj.visible = true;
		reset();
		showContents();
		Invoke("OnShown", 0.5f);
	}

	public void Hide()
	{
		hideContents();
		Invoke("OnHidden", 0.5f);
	}

	private void OnHidden()
	{
		obj.visible = false;
	}

	private void OnShown()
	{
		SoundManager.PlaySound(SndId.SND_GALAXY_SHIPUP);
	}

	private void showContents()
	{
		Invoke("showLevel", 0.5f);
		ContentsAnim.goToColor(ContentsAnim.name);
	}

	private void hideContents()
	{
		ContentsAnim.comeFromColor(ContentsAnim.name);
	}

	public void showLevel()
	{
		selectedGridLevel = GuiLevelGridManager.instance.GridLevels[selectedMission - 1];
		selectedGridLevel.setVisible(visible: true);
		selectedGridLevel.goToSelected();
	}

	public void hideLevel()
	{
		selectedGridLevel.comeFromSelected();
	}

	private void onLevelHidden()
	{
		GuiMainMenuManager.instance.goToSection(5);
	}
}
