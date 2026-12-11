using UnityEngine;

public class GuiMainMenuManager : MonoBehaviour
{
	public const int NONE = -1;

	public const int INTRO = 10;

	public const int SPACE = 0;

	public const int CHARACTER_SELECTION = 1;

	public const int LEVEL_SELECTION = 2;

	public const int OPTIONS = 3;

	public const int PROFILE = 4;

	public const int LEVEL_SELECTION_GRID = 5;

	public const int PROFILE_ZOOMED = 6;

	public const int OPTIONS_ZOOMED = 7;

	public const int LEVEL_SELECTED = 8;

	public const int CHARACTER_PROFILE = 9;

	public const int OBIWAN_WIN = 11;

	public const int ANAKIN_WIN = 12;

	public const int ASAJJ_WIN = 13;

	public const int DOOKU_WIN = 14;

	public const int GAME_WIN = 15;

	public bool selectedCaharcterOnce;

	public bool comingFromProfileButton;

	public static GuiMainMenuManager instance;

	public GuiObject MainMenuGroup;

	public GuiObject backArrowButton;

	public GuiObject forwardArrowButton;

	public GameObject LevelGridHotspot;

	public GameObject ProfileHotspot;

	public GameObject OptionsHotspot;

	public TeamMainColorSet profileScreenColor;

	public TeamMainColorSet optionsScreenColor;

	public holographic_board HolographicBoard1;

	public holographic_board HolographicBoard2;

	public GameObject ProyectedLight;

	private Color ProyLightColor;

	public Color ProyLightOverColor;

	public AnimCameraPosition cameraAnim;

	public GuiMenuSelection MenuLevelSelection;

	public GuiMenuSelection MenuProfile;

	public GuiMenuSelection MenuOptions;

	public Color overColor = Color.white;

	public Color defaultColor;

	public int currentSection = -1;

	public int previousSection = -1;

	public int[] sectionsCycle;

	private int currentCycleSection = -1;

	public bool loggedIn;

	public int characterJustWon = -1;

	public bool gameJustWon;

	private bool hotspotsEnabled = true;

	private void Awake()
	{
		instance = this;
		selectedCaharcterOnce = false;
		comingFromProfileButton = false;
		ProyLightColor = ProyectedLight.GetComponent<Renderer>().material.GetColor("_TintColor");
		backArrowButton.MouseEvent += backArrowButtonHandle;
		forwardArrowButton.MouseEvent += forwardArrowButtonHandle;
		GameObject gameObject = GameObject.Find("BackEnd");
		if (gameObject != null)
		{
			BackEnd backEnd = gameObject.GetComponent(typeof(BackEnd)) as BackEnd;
			if (backEnd.IsLoggedIn)
			{
				loggedIn = true;
				sectionsCycle = new int[4];
				sectionsCycle[0] = 9;
				sectionsCycle[1] = 2;
				sectionsCycle[2] = 4;
				sectionsCycle[3] = 3;
			}
			else
			{
				loggedIn = false;
				sectionsCycle = new int[3];
				sectionsCycle[0] = 9;
				sectionsCycle[1] = 2;
				sectionsCycle[2] = 3;
			}
		}
	}

	private void Start()
	{
		MainMenuGroup.visible = true;
		cameraAnim.resetCameraPosition();
		hideArrowButtons();
		GuiCharacterName.instance.hide();
		Invoke("init", 1f);
	}

	private void init()
	{
		characterJustWon = PlayerSession.GetCharacterJustWon();
		if (characterJustWon != -1)
		{
			if (PlayerSession.characterPrg[0].r2d2Progress == 1f && PlayerSession.characterPrg[1].r2d2Progress == 1f && PlayerSession.characterPrg[2].r2d2Progress == 1f && PlayerSession.characterPrg[3].r2d2Progress == 1f)
			{
				gameJustWon = true;
			}
			else
			{
				gameJustWon = false;
			}
			switch (characterJustWon)
			{
			case 0:
				currentSection = 11;
				break;
			case 1:
				currentSection = 12;
				break;
			case 2:
				currentSection = 13;
				break;
			case 3:
				currentSection = 14;
				break;
			}
			cameraAnim.goToSection(currentSection);
			IntervalEx.SetInterval(cameraAnim.introAnimDuration - 1f, showSection, currentSection);
			GuiCharSelManager.instance.hotspotsEnabled = false;
			SoundManager.PlayMusic(SndId.SND_SPLASH);
			return;
		}
		GameObject gameObject = GameObject.Find("SceneMaster");
		if (gameObject != null)
		{
			SceneMasterFG sceneMasterFG = gameObject.GetComponent(typeof(SceneMasterFG)) as SceneMasterFG;
			if (sceneMasterFG.GetLobbyStartSection() == SceneMasterFG.StartLobbyOn.CHAR_SEL)
			{
				goToSection(10);
			}
			else
			{
				GuiCharSelManager.instance.placeCharacterOnSelectionArea(PlayerSession.selectedCharacter);
				GuiCharSelManager.instance.hideLights();
				enableButtons();
				setSection(5);
			}
		}
		else
		{
			goToSection(10);
		}
		SoundManager.FadeInMusic(SndId.SND_LOBBY_LOOP, 2f, null);
	}

	public void colorizeObjects()
	{
		profileScreenColor.setTeamColor(PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter));
		optionsScreenColor.setTeamColor(PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter));
		HolographicBoard1.setSide(PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter));
		HolographicBoard2.setSide(PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter));
	}

	private void Update()
	{
		if (!hotspotsEnabled)
		{
			return;
		}
		GuiEvent lastEvent = Picker3D.GetLastEvent(27, LevelGridHotspot);
		if (lastEvent != null)
		{
			switch (lastEvent.type)
			{
			case MouseInteraction.MouseOver:
			case MouseInteraction.DragOver:
				ProyectedLight.GetComponent<Renderer>().material.SetColor("_TintColor", ProyLightOverColor);
				break;
			case MouseInteraction.MouseOut:
			case MouseInteraction.DragOut:
				ProyectedLight.GetComponent<Renderer>().material.SetColor("_TintColor", ProyLightColor);
				break;
			case MouseInteraction.MouseUp:
				ProyectedLight.GetComponent<Renderer>().material.SetColor("_TintColor", ProyLightColor);
				goToSection(5);
				break;
			}
		}
		lastEvent = Picker3D.GetLastEvent(27, ProfileHotspot);
		if (lastEvent != null)
		{
			switch (lastEvent.type)
			{
			case MouseInteraction.MouseUp:
				goToSection(6);
				break;
			}
		}
		lastEvent = Picker3D.GetLastEvent(27, OptionsHotspot);
		if (lastEvent != null)
		{
			switch (lastEvent.type)
			{
			case MouseInteraction.MouseOver:
			case MouseInteraction.DragOver:
				break;
			case MouseInteraction.MouseOut:
			case MouseInteraction.DragOut:
				break;
			case MouseInteraction.MouseUp:
				goToSection(7);
				break;
			}
		}
	}

	private void backArrowButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			backArrowButton.color = overColor;
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			backArrowButton.color = defaultColor;
			break;
		case MouseInteraction.MouseUp:
			SoundManager.PlaySound(Camera.main.transform.position, SndId.SND_GUI_PAN_LEFT_RITE);
			backArrowButton.MouseEnabled = false;
			backArrowButton.color = defaultColor;
			prevSection();
			break;
		}
	}

	private void forwardArrowButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			forwardArrowButton.color = overColor;
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			forwardArrowButton.color = defaultColor;
			break;
		case MouseInteraction.MouseUp:
			SoundManager.PlaySound(Camera.main.transform.position, SndId.SND_GUI_PAN_LEFT_RITE);
			forwardArrowButton.MouseEnabled = false;
			forwardArrowButton.color = defaultColor;
			nextSection();
			break;
		}
	}

	private void prevSection()
	{
		if (loggedIn && currentCycleSection == 3)
		{
			tempDisableButtons(1.5f);
		}
		else
		{
			tempDisableButtons();
		}
		if (currentCycleSection <= 0)
		{
			currentCycleSection = sectionsCycle.Length - 1;
		}
		else
		{
			currentCycleSection--;
		}
		goToSection(sectionsCycle[currentCycleSection]);
	}

	public void nextSection()
	{
		if (loggedIn && currentCycleSection == 1)
		{
			tempDisableButtons(1.5f);
		}
		else
		{
			tempDisableButtons();
		}
		if (currentCycleSection >= sectionsCycle.Length - 1)
		{
			currentCycleSection = 0;
		}
		else
		{
			currentCycleSection++;
		}
		goToSection(sectionsCycle[currentCycleSection]);
	}

	public static void setSection(int section)
	{
		instance.currentSection = section;
		instance.showSection(section);
		instance.cameraAnim.setSection(section);
	}

	public void goToSection(object sender, int section)
	{
		goToSection(section);
	}

	public void goToSection(int section)
	{
		bool flag = false;
		IntervalEx.ClearAll();
		previousSection = currentSection;
		currentSection = section;
		if (currentSection != 9)
		{
			comingFromProfileButton = false;
		}
		if (previousSection != -1 && previousSection != 0)
		{
			hideSection(previousSection);
			if (previousSection == 5 && currentSection == 2)
			{
				flag = true;
				IntervalEx.SetInterval(0.5f, cameraAnim.goToSection, section);
				IntervalEx.SetInterval(1f, showSection, section);
			}
			if (previousSection == 2 && currentSection == 5)
			{
				flag = true;
				IntervalEx.SetInterval(0f, cameraAnim.goToSection, section);
				disableHotspot(LevelGridHotspot);
				IntervalEx.SetInterval(cameraAnim.animDuration - 1f, showSection, section);
			}
			if (previousSection == 8 && currentSection == 5)
			{
				flag = true;
				IntervalEx.SetInterval(0f, cameraAnim.goToSection, section);
				IntervalEx.SetInterval(0.6f, showSection, section);
			}
			if (previousSection == 6 && currentSection == 4)
			{
				flag = true;
				IntervalEx.SetInterval(1f, cameraAnim.goToSection, section);
				IntervalEx.SetInterval(1.5f, showSection, section);
			}
			if (previousSection == 7 && currentSection == 3)
			{
				flag = true;
				IntervalEx.SetInterval(1f, cameraAnim.goToSection, section);
				IntervalEx.SetInterval(1.5f, showSection, section);
			}
			if (previousSection == 8 && currentSection == 9)
			{
				flag = true;
				GuiLevelSelected.instance.hideLevel();
				IntervalEx.SetInterval(0.5f, cameraAnim.goToSection, section);
				IntervalEx.SetInterval(1f, showSection, section);
			}
			if (previousSection == 5 && currentSection == 9)
			{
				flag = true;
				IntervalEx.SetInterval(0.5f, cameraAnim.goToSection, section);
				IntervalEx.SetInterval(1f, showSection, section);
			}
			if (previousSection == 9 && currentSection == 5)
			{
				flag = true;
				IntervalEx.SetInterval(0f, cameraAnim.goToSection, section);
				IntervalEx.SetInterval(1f, showSection, section);
			}
			if (previousSection == 2 && currentSection == 3)
			{
				flag = true;
				IntervalEx.SetInterval(0f, cameraAnim.goToSection, 100);
				IntervalEx.SetInterval(0.5f, cameraAnim.goToSection, 101);
				IntervalEx.SetInterval(1f, showSection, section);
			}
			if (previousSection == 3 && currentSection == 2)
			{
				flag = true;
				IntervalEx.SetInterval(0f, cameraAnim.goToSection, 100);
				IntervalEx.SetInterval(0.5f, cameraAnim.goToSection, 102);
				IntervalEx.SetInterval(1f, showSection, section);
			}
			if (previousSection == 11 && currentSection == 1)
			{
				flag = true;
				cameraAnim.goToSection(10);
				IntervalEx.SetInterval(2f, showSection, section);
				GuiCharSelManager.instance.slotObiwan.comeFromColor();
			}
			if (previousSection == 12 && currentSection == 1)
			{
				flag = true;
				cameraAnim.goToSection(10);
				IntervalEx.SetInterval(2f, showSection, section);
				GuiCharSelManager.instance.slotAnakin.comeFromColor();
			}
			if (previousSection == 13 && currentSection == 1)
			{
				flag = true;
				cameraAnim.goToSection(10);
				IntervalEx.SetInterval(2f, showSection, section);
				GuiCharSelManager.instance.slotAsajj.comeFromColor();
			}
			if (previousSection == 14 && currentSection == 1)
			{
				flag = true;
				cameraAnim.goToSection(10);
				IntervalEx.SetInterval(2f, showSection, section);
				GuiCharSelManager.instance.slotDooku.comeFromColor();
			}
			if (currentSection == 15)
			{
				flag = true;
				cameraAnim.goToSection(section);
				IntervalEx.SetInterval(3f, showSection, section);
				hotspotsEnabled = false;
			}
			if (currentSection == 4)
			{
				disableHotspot(ProfileHotspot);
			}
			if (currentSection == 3)
			{
				disableHotspot(OptionsHotspot);
			}
		}
		if (!flag)
		{
			cameraAnim.goToSection(section);
			showSection(section);
		}
	}

	public void hideSection(int section)
	{
		previousSection = section;
		switch (section)
		{
		case 1:
			GuiCharSelManager.instance.Hide();
			break;
		case 9:
			GuiCharProfile.instance.Hide();
			break;
		case 2:
			MenuLevelSelection.Hide();
			break;
		case 5:
			GuiLevelGridManager.instance.CancelInvoke();
			GuiLevelGridManager.instance.Hide();
			break;
		case 8:
			GuiLevelSelected.instance.Hide();
			break;
		case 4:
			if (loggedIn)
			{
				MenuProfile.Hide();
			}
			break;
		case 6:
			GuiProfileManager.instance.Hide();
			enableHotspot(instance.ProfileHotspot);
			break;
		case 3:
			MenuOptions.Hide();
			break;
		case 7:
			GuiOptionsManager.instance.Hide();
			enableHotspot(instance.OptionsHotspot);
			break;
		}
	}

	public void showSection(object sender, int section)
	{
		showSection(section);
	}

	public void showSection(int section)
	{
		GuiTooltip.instance.hideTooltip();
		switch (section)
		{
		case 0:
			hideArrowButtons();
			GuiCharacterName.instance.hide();
			cameraAnim.goToSection(0);
			IntervalEx.SetInterval(4f, onLevelLoadingShown);
			break;
		case 10:
			hideArrowButtons();
			currentSection = 1;
			IntervalEx.SetInterval(cameraAnim.introAnimDuration - 1f, GuiCharSelManager.instance.Show);
			break;
		case 1:
			hideArrowButtons();
			GuiCharSelManager.instance.showLights();
			GuiCharSelManager.instance.deselectCharacter();
			IntervalEx.SetInterval(0.5f, GuiCharSelManager.instance.Show);
			break;
		case 9:
			GuiCharacterName.instance.hide();
			disableHotspot(LevelGridHotspot);
			currentCycleSection = 0;
			if (selectedCaharcterOnce)
			{
				showArrowButtons();
			}
			GuiCharProfile.instance.showLights();
			IntervalEx.SetInterval(0.25f, GuiCharProfile.instance.Show);
			break;
		case 2:
			GuiCharacterName.instance.show();
			currentCycleSection = 1;
			enableHotspot(LevelGridHotspot);
			showArrowButtons();
			MenuLevelSelection.Show();
			break;
		case 5:
			GuiCharacterName.instance.show();
			currentCycleSection = 1;
			disableHotspot(LevelGridHotspot);
			hideArrowButtons();
			GuiLevelGridManager.instance.Show();
			break;
		case 8:
			GuiCharacterName.instance.show();
			currentCycleSection = 1;
			hideArrowButtons();
			GuiLevelGridManager.instance.hideContents();
			IntervalEx.SetInterval(0.5f, GuiLevelSelected.instance.Show);
			break;
		case 4:
			GuiCharacterName.instance.show();
			currentCycleSection = 2;
			enableHotspot(ProfileHotspot);
			showArrowButtons();
			MenuProfile.Show();
			break;
		case 6:
			GuiCharacterName.instance.hide();
			currentCycleSection = 2;
			disableHotspot(ProfileHotspot);
			hideArrowButtons();
			IntervalEx.SetInterval(cameraAnim.animDuration - 1f, GuiProfileManager.instance.Show);
			break;
		case 3:
			if (loggedIn)
			{
				currentCycleSection = 3;
			}
			else
			{
				currentCycleSection = 2;
			}
			GuiCharacterName.instance.show();
			enableHotspot(OptionsHotspot);
			showArrowButtons();
			MenuOptions.Show();
			break;
		case 7:
			GuiCharacterName.instance.hide();
			if (loggedIn)
			{
				currentCycleSection = 3;
			}
			else
			{
				currentCycleSection = 2;
			}
			disableHotspot(OptionsHotspot);
			hideArrowButtons();
			IntervalEx.SetInterval(cameraAnim.animDuration - 1f, GuiOptionsManager.instance.Show);
			break;
		case 11:
			GuiCharacterName.instance.hide();
			hideArrowButtons();
			GuiCharSelManager.instance.slotObiwan.goToColor();
			GuiCharacterWin.instance.Show();
			break;
		case 12:
			GuiCharacterName.instance.hide();
			hideArrowButtons();
			GuiCharSelManager.instance.slotAnakin.goToColor();
			GuiCharacterWin.instance.Show();
			break;
		case 13:
			GuiCharacterName.instance.hide();
			hideArrowButtons();
			GuiCharSelManager.instance.slotAsajj.goToColor();
			GuiCharacterWin.instance.Show();
			break;
		case 14:
			GuiCharacterName.instance.hide();
			hideArrowButtons();
			GuiCharSelManager.instance.slotDooku.goToColor();
			GuiCharacterWin.instance.Show();
			break;
		case 15:
			GuiGameWin.instance.Show();
			break;
		}
	}

	private void tempDisableButtons()
	{
		tempDisableButtons(0.6f);
	}

	private void tempDisableButtons(float duration)
	{
		backArrowButton.MouseEnabled = false;
		forwardArrowButton.MouseEnabled = false;
		hotspotsEnabled = false;
		Invoke("enableButtons", 0.6f);
	}

	public void disableButtons()
	{
		backArrowButton.MouseEnabled = false;
		forwardArrowButton.MouseEnabled = false;
		hotspotsEnabled = false;
	}

	public void enableButtons()
	{
		backArrowButton.MouseEnabled = true;
		forwardArrowButton.MouseEnabled = true;
		hotspotsEnabled = true;
	}

	private void hideArrowButtons()
	{
		backArrowButton.visible = false;
		forwardArrowButton.visible = false;
	}

	private void showArrowButtons()
	{
		backArrowButton.visible = true;
		forwardArrowButton.visible = true;
	}

	private void onLevelLoadingShown(object sender, int num)
	{
		SceneMasterFG.ShowLoadLevelPreloader(GuiLevelSelected.selectedMission - 1);
	}

	private void enableHotspot(GameObject go)
	{
		BoxCollider boxCollider = (BoxCollider)go.GetComponent<Collider>();
		Vector3 size = new Vector3(1f, 1f, 1f);
		boxCollider.size = size;
	}

	private void disableHotspot(GameObject go)
	{
		BoxCollider boxCollider = (BoxCollider)go.GetComponent<Collider>();
		Vector3 size = new Vector3(0f, 0f, 0f);
		boxCollider.size = size;
	}

	public static int GetCurrentSection()
	{
		return instance.currentSection;
	}
}
