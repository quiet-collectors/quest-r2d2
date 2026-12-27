using UnityEngine;

public class GuiPauseManager : MonoBehaviour
{
	public static GuiPauseManager instance;

	public GuiObject Black;

	public GuiObject Title;

	public GuiLabel MissionNum;

	public GuiLabel MissionTitle;

	private GuiObject Mission;

	public GuiObject mainPanel;

	public GuiObject confirmPanel;

	public GuiObject optionsPanel;

	public GuiObject controlsPanel;

	public GuiObject cheatsPanel;

	public GuiObject confirmGoToMMPanel;

	public GuiObject resumeButton;

	public GuiObject restartButton;

	public GuiObject optionsButton;

	public GuiObject controlsButton;

	public GuiObject goToMMButton;

	public GuiObject cheatsButton;

	public GuiObject confirmYesButton;

	public GuiObject confirmNoButton;

	public GuiObject confirmGoToMMYesButton;

	public GuiObject confirmGoToMMNoButton;

	public GuiTextField cheatInputField;

	public GuiObject cheatsInputButton;

	public GuiLabel cheatsMessage;

	public GuiObject optionsBackButton;

	public GuiObject controlsBackButton;

	public GuiGroup timePaused;

	public GuiLabel timeCounter;

	public GuiHorizontalSlider masterSlider;

	public GuiHorizontalSlider musicSlider;

	public GuiHorizontalSlider fxSlider;

	private SceneMasterFG sm;

	private GuiObject activePanel;

	public bool showingPause;

	public bool pAvailable;

	// Feedback belongs to the current code panel. Closing it cancels both actions.
	private float cheatFeedbackUntil = float.PositiveInfinity;

	private bool closeAfterFeedback;

	private GameObject gameCamera;

	private void Awake()
	{
		instance = this;
		Mission = MissionNum.Parent;
		resumeButton.MouseEvent += resumeButtonHandle;
		restartButton.MouseEvent += restartButtonHandle;
		optionsButton.MouseEvent += optionsButtonHandle;
		controlsButton.MouseEvent += controlsButtonHandle;
		cheatsButton.MouseEvent += cheatsButtonHandle;
		confirmYesButton.MouseEvent += confirmYesButtonHandle;
		confirmNoButton.MouseEvent += confirmNoButtonHandle;
		optionsBackButton.MouseEvent += optionsBackButtonHandle;
		controlsBackButton.MouseEvent += controlsBackButtonHandle;
		cheatsInputButton.MouseEvent += cheatsInputButtonHandle;
		goToMMButton.MouseEvent += goToMMInputButtonHandle;
		confirmGoToMMYesButton.MouseEvent += goToMMYesInputButtonHandle;
		confirmGoToMMNoButton.MouseEvent += goToMMNoInputButtonHandle;
		showingPause = false;
		pAvailable = true;
		gameCamera = GameObject.Find("ScrollCamera_V2");
	}

	private void Start()
	{
		init();
	}

	private void init()
	{
		colorizeGUI();
		hideCheats();
		hidePause();
		setFullScreenWidgetVis();
	}

	private void setFullScreenWidgetVis()
	{
		GameObject gameObject = GameObject.Find("Controls/Bottom/FSKey");
		if (gameObject != null)
		{
			GuiGroup guiGroup = gameObject.GetComponent(typeof(GuiGroup)) as GuiGroup;
			guiGroup.visible = ConfigParams.canGoFullScreen;
		}
	}

	private void colorizeGUI()
	{
		GameObject gameObject = GameObject.Find("SceneMaster");
		if (gameObject != null)
		{
			sm = gameObject.GetComponent(typeof(SceneMasterFG)) as SceneMasterFG;
			BroadcastMessage("setTeamColor", sm.playOnSide, SendMessageOptions.DontRequireReceiver);
			return;
		}
		gameObject = GameObject.Find("LevelParameters");
		if (gameObject != null)
		{
			LoadingFromEditor loadingFromEditor = gameObject.GetComponent(typeof(LoadingFromEditor)) as LoadingFromEditor;
			BroadcastMessage("setTeamColor", loadingFromEditor.playOnSideStandalone, SendMessageOptions.DontRequireReceiver);
		}
	}

	private void resumeButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_OVER);
			BroadcastMessage("goToColor", resumeButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			BroadcastMessage("comeFromColor", resumeButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseUp:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_CLICK);
			BroadcastMessage("comeFromColor", resumeButton.name, SendMessageOptions.DontRequireReceiver);
			Options.OnPause = false;
			break;
		}
	}

	private void restartButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_OVER);
			BroadcastMessage("goToColor", restartButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			BroadcastMessage("comeFromColor", restartButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseUp:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_CLICK);
			BroadcastMessage("comeFromColor", restartButton.name, SendMessageOptions.DontRequireReceiver);
			goToPanel(confirmPanel);
			break;
		}
	}

	private void optionsButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_OVER);
			BroadcastMessage("goToColor", optionsButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			BroadcastMessage("comeFromColor", optionsButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseUp:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_CLICK);
			BroadcastMessage("comeFromColor", optionsButton.name, SendMessageOptions.DontRequireReceiver);
			goToPanel(optionsPanel);
			break;
		}
	}

	private void controlsButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_OVER);
			BroadcastMessage("goToColor", controlsButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			BroadcastMessage("comeFromColor", controlsButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseUp:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_CLICK);
			BroadcastMessage("comeFromColor", controlsButton.name, SendMessageOptions.DontRequireReceiver);
			goToPanel(controlsPanel);
			Title.visible = false;
			Mission.visible = false;
			break;
		}
	}

	private void cheatsButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_OVER);
			BroadcastMessage("goToColor", cheatsButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			BroadcastMessage("comeFromColor", cheatsButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseUp:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_CLICK);
			BroadcastMessage("comeFromColor", cheatsButton.name, SendMessageOptions.DontRequireReceiver);
			resetCheatsField();
			showCheats();
			break;
		}
	}

	private void confirmYesButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_OVER);
			BroadcastMessage("goToColor", confirmYesButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			BroadcastMessage("comeFromColor", confirmYesButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseUp:
		{
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_CLICK);
			BroadcastMessage("comeFromColor", confirmYesButton.name, SendMessageOptions.DontRequireReceiver);
			hidePause();
			GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
			if (gameObject != null)
			{
				PlayerStateMaster playerStateMaster = gameObject.GetComponent(typeof(PlayerStateMaster)) as PlayerStateMaster;
				playerStateMaster.PreventStillDying();
			}
			SoundManager.AbandonRoomAudio();
			SceneMasterFG.SwitchToFirstRoom();
			Options.OnPause = false;
			break;
		}
		}
	}

	private void confirmNoButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_OVER);
			BroadcastMessage("goToColor", confirmNoButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			BroadcastMessage("comeFromColor", confirmNoButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseUp:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_CLICK);
			BroadcastMessage("comeFromColor", confirmNoButton.name, SendMessageOptions.DontRequireReceiver);
			goToPanel(mainPanel);
			break;
		}
	}

	private void optionsBackButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_OVER);
			BroadcastMessage("goToColor", optionsBackButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			BroadcastMessage("comeFromColor", optionsBackButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseUp:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_CLICK);
			BroadcastMessage("comeFromColor", optionsBackButton.name, SendMessageOptions.DontRequireReceiver);
			goToPanel(mainPanel);
			break;
		}
	}

	private void controlsBackButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_OVER);
			BroadcastMessage("goToColor", controlsBackButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			BroadcastMessage("comeFromColor", controlsBackButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseUp:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_CLICK);
			BroadcastMessage("comeFromColor", controlsBackButton.name, SendMessageOptions.DontRequireReceiver);
			Title.visible = true;
			Mission.visible = true;
			goToPanel(mainPanel);
			break;
		}
	}

	private void cheatsInputButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_OVER);
			BroadcastMessage("goToColor", cheatsInputButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			BroadcastMessage("comeFromColor", cheatsInputButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseUp:
			insertCheatcode();
			break;
		}
	}

	private void goToMMInputButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_OVER);
			BroadcastMessage("goToColor", goToMMButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			BroadcastMessage("comeFromColor", goToMMButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseUp:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_CLICK);
			BroadcastMessage("comeFromColor", goToMMButton.name, SendMessageOptions.DontRequireReceiver);
			goToPanel(confirmGoToMMPanel);
			break;
		}
	}

	private void goToMMYesInputButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_OVER);
			BroadcastMessage("goToColor", confirmGoToMMYesButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			BroadcastMessage("comeFromColor", confirmGoToMMYesButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseUp:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_CLICK);
			BroadcastMessage("comeFromColor", confirmGoToMMYesButton.name, SendMessageOptions.DontRequireReceiver);
			hidePause();
			SoundManager.AbandonRoomAudio();
			Options.OnPause = false;
			SceneMasterFG.ReturnToLobby();
			break;
		}
	}

	private void goToMMNoInputButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_OVER);
			BroadcastMessage("goToColor", confirmGoToMMNoButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			BroadcastMessage("comeFromColor", confirmGoToMMNoButton.name, SendMessageOptions.DontRequireReceiver);
			break;
		case MouseInteraction.MouseUp:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_CLICK);
			BroadcastMessage("comeFromColor", confirmGoToMMNoButton.name, SendMessageOptions.DontRequireReceiver);
			goToPanel(mainPanel);
			break;
		}
	}

	public void resetCheatsField()
	{
		cheatFeedbackUntil = float.PositiveInfinity;
		cheatsMessage.text = "";
		cheatInputField.text = "";
		cheatsInputButton.MouseEnabled = true;
		cheatInputField.Editable = true;
	}

	private void insertCheatcode()
	{
		SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_CLICK);
		BroadcastMessage("comeFromColor", cheatsInputButton.name, SendMessageOptions.DontRequireReceiver);
		cheatFeedbackUntil = Time.realtimeSinceStartup + 1.5f;
		bool accepted = CheatMaster.instance.CheckCheat(cheatInputField.text, out bool healLimitReached);
		closeAfterFeedback = accepted || healLimitReached;
		if (closeAfterFeedback)
		{
			cheatsMessage.text = healLimitReached ? "REHEAL LIMIT REACHED" : Strings.Get(StringConsts.CHEATCODE_ACTIVATED);
		}
		else
		{
			cheatsMessage.text = Strings.Get(StringConsts.CHEATCODE_WRONG);
		}
		cheatsInputButton.MouseEnabled = false;
		cheatInputField.Editable = false;
	}

	private void goToPanel(GuiObject obj)
	{
		if (obj != mainPanel)
		{
			resetCheatsField();
			hideCheats();
		}
		if (activePanel != null)
		{
			hidePanel(activePanel);
		}
		showPanel(obj);
	}

	private void showPanel(GuiObject obj)
	{
		activePanel = obj;
		BroadcastMessage("goToColor", obj.name, SendMessageOptions.DontRequireReceiver);
		obj.visible = true;
	}

	private void hidePanel(GuiObject obj)
	{
		obj.visible = false;
	}

	private void showCheats()
	{
		cheatsButton.visible = false;
		cheatsPanel.visible = true;
		pAvailable = false;
		cheatInputField.focus();
		GuiParameters.allowFullScreen = false;
	}

	private void hideCheats()
	{
		cheatFeedbackUntil = float.PositiveInfinity;
		cheatsButton.visible = true;
		cheatsPanel.visible = false;
		GuiParameters.allowFullScreen = true;
		pAvailable = true;
	}

	public void showPause()
	{
		masterSlider.currentValue = SoundManager.MasterVolume;
		musicSlider.currentValue = SoundManager.MusicVolume;
		fxSlider.currentValue = SoundManager.FxVolume;
		int currentPlayingLevel = PlayerSession.GetCurrentPlayingLevel();
		MissionNum.text = Strings.Get(StringConsts.MISSION) + " " + (currentPlayingLevel + 1);
		if (PlayerSession.GetSelectedCharacterTeam() == Team.REPUBLIC)
		{
			MissionTitle.text = Levels.ObjectiveRep[currentPlayingLevel].title;
		}
		else
		{
			MissionTitle.text = Levels.ObjectiveSep[currentPlayingLevel].title;
		}
		pAvailable = true;
		activePanel = mainPanel;
		Black.visible = true;
		Title.visible = true;
		Mission.visible = true;
		mainPanel.visible = true;
		BroadcastMessage("setColorTo", mainPanel.name, SendMessageOptions.DontRequireReceiver);
		showingPause = true;
		timePaused.visible = true;
		GuiParameters.allowFullScreen = true;
		setTimer();
		hideCheats();
	}

	public void hidePause()
	{
		hideCheats();
		Black.visible = false;
		Title.visible = false;
		Mission.visible = false;
		mainPanel.visible = false;
		confirmPanel.visible = false;
		confirmGoToMMPanel.visible = false;
		optionsPanel.visible = false;
		controlsPanel.visible = false;
		showingPause = false;
		timePaused.visible = false;
		GuiParameters.allowFullScreen = true;
	}

	private void Update()
	{
		if (Time.realtimeSinceStartup >= cheatFeedbackUntil)
		{
			resetCheatsField();
			if (closeAfterFeedback) hideCheats();
		}
		if (cheatsPanel.visible && cheatsInputButton.MouseEnabled && Input.GetKeyDown(KeyCode.Return))
		{
			insertCheatcode();
		}
		if (optionsPanel.visible)
		{
			Debug.Log("SETTING VOLMUM");
			SoundManager.MasterVolume = masterSlider.currentValue;
			SoundManager.MusicVolume = musicSlider.currentValue;
			SoundManager.FxVolume = fxSlider.currentValue;
		}
	}

	public void setTimer()
	{
		timeCounter.text = ScoreManager.GetTimer();
	}
}
