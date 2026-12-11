using UnityEngine;

public class GuiResultsLooseManager : MonoBehaviour
{
	public GuiObject BlackScreen;

	public GuiObject NewHighscoreMsg;

	public GuiGroup restartButton;

	public GuiGroup abandonButton;

	public AnimIntermitence ScorePanelAnim;

	private AnimIntermitence NewHighscoreAnim;

	private AnimIntermitence restartButtonAnim;

	private AnimIntermitence abandonButtonAnim;

	public Color overColor = Color.white;

	public Color defaultColor;

	public GuiLevelScore CrystalScore;

	private AnimColorFromTo BlackScreenAnimAlpha;

	private BackEnd _be;

	private void Start()
	{
		BlackScreenAnimAlpha = BlackScreen.GetComponent(typeof(AnimColorFromTo)) as AnimColorFromTo;
		NewHighscoreAnim = NewHighscoreMsg.GetComponent(typeof(AnimIntermitence)) as AnimIntermitence;
		restartButtonAnim = restartButton.GetComponent(typeof(AnimIntermitence)) as AnimIntermitence;
		abandonButtonAnim = abandonButton.GetComponent(typeof(AnimIntermitence)) as AnimIntermitence;
		restartButton.MouseEvent += restartButtonHandle;
		abandonButton.MouseEvent += abandonButtonHandle;
		showScreen();
		GameObject gameObject = GameObject.Find("BackEnd");
		_be = gameObject.GetComponent(typeof(BackEnd)) as BackEnd;
		SoundManager.PlayMusic(SndId.SND_MISSION_FAIL);
	}

	private void reset()
	{
		restartButton.MouseEnabled = true;
		abandonButton.MouseEnabled = true;
		setScoreTexts();
		colorizeGUI();
	}

	private void colorizeGUI()
	{
		BroadcastMessage("setTeamColor", PlayerStateMaster.instance.team, SendMessageOptions.DontRequireReceiver);
	}

	private void setScoreTexts()
	{
		PlayerSession.CommitLevelScore();
		CrystalScore.count.text = $"x{ScoreManager.GetTotalItemsHudScore()}";
		CrystalScore.score.text = ScoreManager.GetTotalItemsFinalScore().ToString();
		if (_be == null)
		{
			GameObject gameObject = GameObject.Find("BackEnd");
			_be = gameObject.GetComponent(typeof(BackEnd)) as BackEnd;
		}
		if (_be != null)
		{
			restartButton.visible = false;
			abandonButton.visible = false;
			if (_be.IsLoggedIn)
			{
				_be.Save(PlayerSession.GetXMLState(), OnSaveDone);
			}
		}
		else
		{
			Debug.Log("Error: be on GuiResultsWinManager");
		}
	}

	private void OnSaveDone(CommResult cr, string msg)
	{
		switch (cr)
		{
		case CommResult.DONE_OK:
		{
			int currentPlayingLevel = PlayerSession.currentPlayingLevel;
			int levelTotalScore = ScoreManager.GetLevelTotalScore();
			LegoBackEnd.GetTokenAndSaveScore(PlayerSession.selectedCharacter, currentPlayingLevel, levelTotalScore, onSaveScoreDone);
			break;
		}
		case CommResult.DONE_TIMEOUT:
		case CommResult.DONE_ERROR:
			GuiConnectionPopup.instance.SetContinueCB(continueFn);
			GuiConnectionPopup.instance.SetRetryCB(retrySave);
			GuiConnectionPopup.instance.showErrorPopup();
			break;
		case CommResult.DONE_NOT_LOGGED:
			GuiConnectionPopup.instance.SetContinueCB(continueFn);
			GuiConnectionPopup.instance.showLoginPopup();
			break;
		}
	}

	private void onSaveScoreDone(CommResult cr, string msg)
	{
		switch (cr)
		{
		case CommResult.DONE_OK:
			LegoBackEnd.GetGridStatus(onGetGridStatusDone);
			break;
		case CommResult.DONE_TIMEOUT:
		case CommResult.DONE_ERROR:
			GuiConnectionPopup.instance.SetContinueCB(continueFn);
			GuiConnectionPopup.instance.SetRetryCB(retrySaveScore);
			GuiConnectionPopup.instance.showErrorPopup();
			break;
		case CommResult.DONE_NOT_LOGGED:
			GuiConnectionPopup.instance.SetContinueCB(continueFn);
			GuiConnectionPopup.instance.showLoginPopup();
			break;
		}
	}

	private void onGetGridStatusDone(CommResult cr, string msg)
	{
		switch (cr)
		{
		case CommResult.DONE_OK:
			Debug.Log("Get Grid Status Done!");
			restartButton.visible = true;
			abandonButton.visible = true;
			GuiConnectionPopup.instance.hideSendingPopup();
			break;
		case CommResult.DONE_TIMEOUT:
		case CommResult.DONE_ERROR:
			GuiConnectionPopup.instance.SetContinueCB(continueFn);
			GuiConnectionPopup.instance.SetRetryCB(retryGetGridStatus);
			GuiConnectionPopup.instance.showErrorPopup();
			break;
		case CommResult.DONE_NOT_LOGGED:
			GuiConnectionPopup.instance.SetContinueCB(continueFn);
			GuiConnectionPopup.instance.showLoginPopup();
			break;
		}
	}

	private void restartButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			restartButton.color = overColor;
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			restartButton.color = defaultColor;
			break;
		case MouseInteraction.MouseUp:
			restartButton.MouseEnabled = false;
			GuiMaster.instance.SetActiveTopHud(active: true);
			SceneMasterFG.SwitchToFirstRoom();
			break;
		}
	}

	private void abandonButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			abandonButton.color = overColor;
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			abandonButton.color = defaultColor;
			break;
		case MouseInteraction.MouseUp:
			abandonButton.MouseEnabled = false;
			hideScreen();
			break;
		}
	}

	private void continueFn()
	{
		GuiConnectionPopup.instance.hidePopup();
		restartButton.visible = true;
		abandonButton.visible = true;
	}

	private void retrySave()
	{
		GuiConnectionPopup.instance.hidePopup();
		if (_be != null && _be.IsLoggedIn)
		{
			GuiConnectionPopup.instance.showSendingPopup();
			_be.Save(PlayerSession.GetXMLState(), OnSaveDone);
		}
	}

	private void retrySaveScore()
	{
		GuiConnectionPopup.instance.hidePopup();
		if (_be != null && _be.IsLoggedIn)
		{
			GuiConnectionPopup.instance.showSendingPopup();
			int currentPlayingLevel = PlayerSession.currentPlayingLevel;
			int levelTotalScore = ScoreManager.GetLevelTotalScore();
			LegoBackEnd.GetTokenAndSaveScore(PlayerSession.selectedCharacter, currentPlayingLevel, levelTotalScore, onSaveScoreDone);
		}
	}

	private void retryGetGridStatus()
	{
		GuiConnectionPopup.instance.hidePopup();
		if (_be != null && _be.IsLoggedIn)
		{
			GuiConnectionPopup.instance.showSendingPopup();
			LegoBackEnd.GetGridStatus(onGetGridStatusDone);
		}
	}

	public void showScreen()
	{
		reset();
		BlackScreenAnimAlpha.goToColor(BlackScreen.name);
		Invoke("showScorePanel", 1f);
	}

	private void showScorePanel()
	{
		ScorePanelAnim.intermitenceIn(ScorePanelAnim.name);
		Invoke("showCrystalsAim", 0.75f);
	}

	private void showCrystalsAim()
	{
		CrystalScore.playAnimIn();
		Invoke("showRestartButton", 0.5f);
		if (PlayerSession.IsThereANewHighscore())
		{
			Invoke("showNewHighscore", 0.5f);
		}
	}

	private void showRestartButton()
	{
		restartButtonAnim.intermitenceIn(restartButtonAnim.name);
		Invoke("showAbandonButton", 0.5f);
	}

	private void showAbandonButton()
	{
		abandonButtonAnim.intermitenceIn(abandonButtonAnim.name);
	}

	private void showNewHighscore()
	{
		NewHighscoreAnim.intermitenceIn(NewHighscoreMsg.name);
	}

	public void hideScreen()
	{
		CancelInvoke();
		BlackScreenAnimAlpha.comeFromColor(BlackScreen.name);
		Invoke("onScreenHidden", BlackScreenAnimAlpha.animDurationFrom);
	}

	private void onScreenHidden()
	{
		SoundManager.FadeOutMusic(2f, OnFadeOutMusic);
	}

	private void OnFadeOutMusic()
	{
		SceneMasterFG.LoadLobby();
	}
}
