using System;
using UnityEngine;

public class GuiResultsWinManager : MonoBehaviour
{
	public static GuiResultsWinManager instance;

	public GuiSpecialButton NextButton;

	public GuiObject BlackScreen;

	public GuiLabel TotalScoreLabel;

	public GuiLabel AccuracyLabel;

	public GuiLabel MultiplierLabel;

	public GuiLabel MissionTitle;

	public GuiObject NewHighscoreMsg;

	public AnimIntermitence ScorePanelAnim;

	public AnimIntermitence UpgradesPanelAnim;

	private AnimIntermitence TotalScoreAnim;

	private AnimIntermitence NextButtonAnim;

	private AnimIntermitence SecondLineAnim;

	private AnimIntermitence NewHighscoreAnim;

	public GuiLevelScore LifeScore;

	public GuiLevelScore CrystalScore;

	public GuiLevelScore TimeScore;

	public GuiTexture Achievement;

	public Texture2D Bronce;

	public Texture2D Silver;

	public Texture2D Gold;

	private float aimWaitDuration = 0.5f;

	private AnimColorFromTo BlackScreenAnimAlpha;

	private bool inFirstScreen;

	private int unlocksNum;

	private int[] currentUnlocks;

	public GuiObject brickUnlock;

	public GuiCharacterUnlock characterUnlock;

	public GuiLevelUnlock levelUnlock;

	public GuiRankUnlock rankUnlock;

	private AnimIntermitence brickUnlockAnim;

	private AnimIntermitence characterUnlockAnim;

	private AnimIntermitence levelUnlockAnim;

	private AnimIntermitence rankUnlockAnim;

	public GuiObject CongratsTitle;

	private int CongratsPositionTop = -40;

	private int CongratsPositionMiddle = 42;

	private BackEnd _be;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		BlackScreenAnimAlpha = BlackScreen.GetComponent(typeof(AnimColorFromTo)) as AnimColorFromTo;
		TotalScoreAnim = TotalScoreLabel.Parent.GetComponent(typeof(AnimIntermitence)) as AnimIntermitence;
		NextButtonAnim = NextButton.GetComponent(typeof(AnimIntermitence)) as AnimIntermitence;
		SecondLineAnim = MultiplierLabel.Parent.Parent.GetComponent(typeof(AnimIntermitence)) as AnimIntermitence;
		NewHighscoreAnim = NewHighscoreMsg.GetComponent(typeof(AnimIntermitence)) as AnimIntermitence;
		brickUnlockAnim = brickUnlock.GetComponent(typeof(AnimIntermitence)) as AnimIntermitence;
		characterUnlockAnim = characterUnlock.GetComponent(typeof(AnimIntermitence)) as AnimIntermitence;
		levelUnlockAnim = levelUnlock.GetComponent(typeof(AnimIntermitence)) as AnimIntermitence;
		rankUnlockAnim = rankUnlock.GetComponent(typeof(AnimIntermitence)) as AnimIntermitence;
		NextButton.MouseEvent += nextButtonHandle;
		showScreen();
		if (PlayerSession.selectedCharacter == 1 || PlayerSession.selectedCharacter == 0)
		{
			SoundManager.PlayMusic(SndId.SND_MISSION_COMPLETE);
		}
		else
		{
			SoundManager.PlayMusic(SndId.SND_MISSION_COMPLETE_DARK);
		}
		GameObject gameObject = GameObject.Find("BackEnd");
		_be = gameObject.GetComponent(typeof(BackEnd)) as BackEnd;
	}

	private void reset()
	{
		Debug.Log($"brick taken: {ScoreManager.GetBrickTaken()}");
		MissionTitle.text = Strings.Get(StringConsts.MISSION) + " " + (PlayerSession.GetCurrentPlayingLevel() + 1);
		setScoreTexts();
		colorizeGUI();
		inFirstScreen = true;
		NextButton.MouseEnabled = true;
		currentUnlocks = PlayerSession.GetUnlockArray();
		if (currentUnlocks != null)
		{
			Debug.Log($"The num. of unlocks are: {currentUnlocks.Length}");
			for (int i = 0; i < currentUnlocks.Length; i++)
			{
				Debug.Log($"Unlock: {i} val: {currentUnlocks[i]}");
			}
			if (currentUnlocks != null)
			{
				unlocksNum = currentUnlocks.Length;
			}
			else
			{
				unlocksNum = 0;
			}
			setUnlocks();
		}
		else
		{
			Debug.Log("UnlockArray is null");
		}
	}

	private void setUnlocks()
	{
		for (int i = 0; i < unlocksNum; i++)
		{
			GuiObject guiObject;
			switch (currentUnlocks[i])
			{
			default:
				return;
			case 1:
				guiObject = brickUnlock;
				break;
			case 2:
				if (PlayerStateMaster.instance.team == Team.REPUBLIC)
				{
					characterUnlock.FirstName.text = Characters.GetFirstName(0);
					characterUnlock.LastName.text = Characters.GetLastName(0);
					characterUnlock.CharacterIcon.texture = characterUnlock.ObiwanIcon;
				}
				else
				{
					characterUnlock.FirstName.text = Characters.GetFirstName(3);
					characterUnlock.LastName.text = Characters.GetLastName(3);
					characterUnlock.CharacterIcon.texture = characterUnlock.DookuIcon;
				}
				guiObject = characterUnlock;
				break;
			case 3:
			{
				int[] lastLevelsUnlock = PlayerSession.GetLastLevelsUnlock();
				if (lastLevelsUnlock != null)
				{
					string text = "";
					if (lastLevelsUnlock.Length > 1)
					{
						for (int j = 0; j < lastLevelsUnlock.Length - 1; j++)
						{
							text = string.Concat(text, lastLevelsUnlock[j] + " " + Strings.Get(StringConsts.AND) + " ");
						}
						text += lastLevelsUnlock[lastLevelsUnlock.Length - 1];
						levelUnlock.Text1.text = Strings.Get(StringConsts.YOU_HAVE_UNLOCKED_NEW_MISSIONS);
					}
					else
					{
						text += lastLevelsUnlock[0];
						levelUnlock.Text1.text = Strings.Get(StringConsts.YOU_HAVE_UNLOCKED_A_NEW_MISSION);
					}
					levelUnlock.MissionLabel.text = Strings.Get(StringConsts.MISSIONS) + " " + text;
				}
				guiObject = levelUnlock;
				break;
			}
			case 4:
				rankUnlock.RankPrefix.text = PlayerSession.characterPrg[PlayerSession.selectedCharacter].GetRankPrefix();
				rankUnlock.RankName.text = PlayerSession.characterPrg[PlayerSession.selectedCharacter].GetRankName();
				rankUnlock.RankIcon.setRankIcon(PlayerSession.characterPrg[PlayerSession.selectedCharacter].GetRankPrefix(), PlayerSession.characterPrg[PlayerSession.selectedCharacter].GetRankName());
				guiObject = rankUnlock;
				break;
			}
			switch (unlocksNum)
			{
			default:
				return;
			case 1:
				CongratsTitle.y = CongratsPositionMiddle;
				guiObject.HorizontalPositioning = GuiObject.HorizontalPosition.Center;
				guiObject.VerticalPositioning = GuiObject.VerticalPosition.Middle;
				break;
			case 2:
				CongratsTitle.y = CongratsPositionMiddle;
				switch (i)
				{
				case 0:
					guiObject.HorizontalPositioning = GuiObject.HorizontalPosition.Left;
					guiObject.VerticalPositioning = GuiObject.VerticalPosition.Middle;
					break;
				case 1:
					guiObject.HorizontalPositioning = GuiObject.HorizontalPosition.Right;
					guiObject.VerticalPositioning = GuiObject.VerticalPosition.Middle;
					break;
				}
				break;
			case 3:
				CongratsTitle.y = CongratsPositionTop;
				switch (i)
				{
				case 0:
					guiObject.HorizontalPositioning = GuiObject.HorizontalPosition.Left;
					guiObject.VerticalPositioning = GuiObject.VerticalPosition.Top;
					break;
				case 1:
					guiObject.HorizontalPositioning = GuiObject.HorizontalPosition.Right;
					guiObject.VerticalPositioning = GuiObject.VerticalPosition.Top;
					break;
				case 2:
					guiObject.HorizontalPositioning = GuiObject.HorizontalPosition.Center;
					guiObject.VerticalPositioning = GuiObject.VerticalPosition.Bottom;
					break;
				}
				break;
			case 4:
				CongratsTitle.y = CongratsPositionTop;
				switch (i)
				{
				case 0:
					guiObject.HorizontalPositioning = GuiObject.HorizontalPosition.Left;
					guiObject.VerticalPositioning = GuiObject.VerticalPosition.Top;
					break;
				case 1:
					guiObject.HorizontalPositioning = GuiObject.HorizontalPosition.Right;
					guiObject.VerticalPositioning = GuiObject.VerticalPosition.Top;
					break;
				case 2:
					guiObject.HorizontalPositioning = GuiObject.HorizontalPosition.Left;
					guiObject.VerticalPositioning = GuiObject.VerticalPosition.Bottom;
					break;
				case 3:
					guiObject.HorizontalPositioning = GuiObject.HorizontalPosition.Right;
					guiObject.VerticalPositioning = GuiObject.VerticalPosition.Bottom;
					break;
				}
				break;
			}
		}
	}

	private void showUnlocks()
	{
		float num = 0.5f;
		float num2 = 0f;
		Debug.Log("Show Unlocks!");
		for (int i = 0; i < unlocksNum; i++)
		{
			switch (currentUnlocks[i])
			{
			default:
				return;
			case 1:
				Debug.Log("Show Gold Brick Taken");
				Invoke("showBrickAnim", num2);
				break;
			case 2:
				Invoke("showCharacterAnim", num2);
				break;
			case 3:
				Invoke("showLevelAnim", num2);
				break;
			case 4:
				Invoke("showRankAnim", num2);
				break;
			}
			num2 += num;
		}
	}

	private void showBrickAnim()
	{
		brickUnlockAnim.intermitenceIn(brickUnlockAnim.name);
	}

	private void showCharacterAnim()
	{
		characterUnlockAnim.intermitenceIn(characterUnlockAnim.name);
	}

	private void showLevelAnim()
	{
		levelUnlockAnim.intermitenceIn(levelUnlockAnim.name);
	}

	private void showRankAnim()
	{
		rankUnlockAnim.intermitenceIn(rankUnlockAnim.name);
	}

	private void colorizeGUI()
	{
		BroadcastMessage("setTeamColor", PlayerStateMaster.instance.team, SendMessageOptions.DontRequireReceiver);
	}

	private void setScoreTexts()
	{
		PlayerSession.CommitLevelScore();
		LifeScore.count.text = $"x{PlayerStateMaster.instance.lives}";
		LifeScore.score.text = ScoreManager.GetLivesScore(PlayerStateMaster.instance.lives).ToString();
		CrystalScore.count.text = $"x{ScoreManager.GetTotalItemsHudScore()}";
		CrystalScore.score.text = ScoreManager.GetTotalItemsFinalScore().ToString();
		TimeScore.count.text = ScoreManager.GetTimer();
		TimeScore.score.text = ScoreManager.GetTimeScore().ToString();
		float accuracy = PlayerSession.characterPrg[PlayerSession.selectedCharacter].levelProgress[PlayerSession.currentPlayingLevel].GetAccuracy(ScoreManager.GetTotalItemsCount(), ScoreManager.GetTotalEnemiesKilledCount());
		AchievementType achievementType = PlayerSession.characterPrg[PlayerSession.selectedCharacter].levelProgress[PlayerSession.currentPlayingLevel].GetAchievementType(accuracy);
		int num = Convert.ToInt32(accuracy * 100f);
		if (num > 100)
		{
			num = 100;
		}
		AccuracyLabel.text = $"{num} %";
		MultiplierLabel.text = "x" + PlayerSession.characterPrg[PlayerSession.selectedCharacter].levelProgress[PlayerSession.currentPlayingLevel].GetMultiplier(achievementType);
		switch (achievementType)
		{
		default:
			Achievement.texture = Bronce;
			break;
		case AchievementType.SILVER:
			Achievement.texture = Silver;
			break;
		case AchievementType.GOLD:
			Achievement.texture = Gold;
			break;
		}
		TotalScoreLabel.text = ScoreManager.GetLevelTotalScore().ToString();
		if (_be == null)
		{
			GameObject gameObject = GameObject.Find("BackEnd");
			_be = gameObject.GetComponent(typeof(BackEnd)) as BackEnd;
		}
		if (_be != null)
		{
			NextButton.visible = false;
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
			Team team = PlayerSession.characterPrg[PlayerSession.selectedCharacter].GetTeam();
			int levelTotalScore = ScoreManager.GetLevelTotalScore();
			Grid.Save(currentPlayingLevel, team, levelTotalScore, OnGridSaveDone);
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

	private void OnGridSaveDone(CommResult cr, string msg)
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
			GuiConnectionPopup.instance.SetRetryCB(retrySaveGrid);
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
			NextButton.visible = true;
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

	private void retrySave()
	{
		GuiConnectionPopup.instance.hidePopup();
		if (_be != null && _be.IsLoggedIn)
		{
			GuiConnectionPopup.instance.showSendingPopup();
			_be.Save(PlayerSession.GetXMLState(), OnSaveDone);
		}
	}

	private void retrySaveGrid()
	{
		GuiConnectionPopup.instance.hidePopup();
		if (_be != null && _be.IsLoggedIn)
		{
			GuiConnectionPopup.instance.showSendingPopup();
			int currentPlayingLevel = PlayerSession.currentPlayingLevel;
			Team team = PlayerSession.characterPrg[PlayerSession.selectedCharacter].GetTeam();
			int levelTotalScore = ScoreManager.GetLevelTotalScore();
			Grid.Save(currentPlayingLevel, team, levelTotalScore, OnGridSaveDone);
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

	private void continueFn()
	{
		GuiConnectionPopup.instance.hidePopup();
		NextButton.visible = true;
	}

	private void nextButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			NextButton.playOverAnim();
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			NextButton.playOutAnim();
			break;
		case MouseInteraction.MouseUp:
			NextButton.playOutAnim();
			if (inFirstScreen)
			{
				if (unlocksNum > 0)
				{
					NextButton.MouseEnabled = false;
					hideScorePanel();
					Invoke("showNextScreen", 0.5f);
				}
				else
				{
					hideScreen();
				}
			}
			else
			{
				hideScreen();
			}
			break;
		}
	}

	public void showScreen()
	{
		reset();
		BlackScreenAnimAlpha.goToColor(BlackScreen.name);
		Invoke("showScorePanel", 1f);
	}

	private static void PlayResultSound(SndId sound)
	{
		// The results sequence runs from Invoke, outside rendering callbacks.
		Camera camera = Camera.main;
		SoundManager.PlaySound(camera ? camera.transform.position : Vector3.zero, sound);
	}

	private void showScorePanel()
	{
		PlayResultSound(SndId.SND_MISSION_1);
		ScorePanelAnim.intermitenceIn(ScorePanelAnim.name);
		showNextButton();
		Invoke("showLifeAim", 0.75f);
	}

	private void showLifeAim()
	{
		PlayResultSound(SndId.SND_MISSION_2_LIFE);
		LifeScore.playAnimIn();
		Invoke("showCrystalsAim", aimWaitDuration);
	}

	private void showCrystalsAim()
	{
		CrystalScore.playAnimIn();
		Invoke("showTimeAim", aimWaitDuration);
	}

	private void showTimeAim()
	{
		PlayResultSound(SndId.SND_MISSION_1);
		TimeScore.playAnimIn();
		Invoke("showSecondLine", 0.75f);
	}

	private void showSecondLine()
	{
		PlayResultSound(SndId.SND_MISSION_1);
		SecondLineAnim.intermitenceIn(SecondLineAnim.name);
		Invoke("showLevelScore", 0.75f);
	}

	private void showLevelScore()
	{
		PlayResultSound(SndId.SND_MISSION_3_TOTAL);
		TotalScoreAnim.intermitenceIn(TotalScoreAnim.name);
		if (PlayerSession.IsThereANewHighscore())
		{
			Invoke("showNewHighscore", 0.5f);
		}
	}

	private void showNewHighscore()
	{
		NewHighscoreAnim.intermitenceIn(NewHighscoreMsg.name);
	}

	private void showNextButton()
	{
		NextButtonAnim.intermitenceIn(NextButtonAnim.name);
	}

	private void hideScorePanel()
	{
		CancelInvoke();
		ScorePanelAnim.intermitenceOut(ScorePanelAnim.name);
	}

	private void showNextScreen()
	{
		inFirstScreen = false;
		NextButton.MouseEnabled = true;
		UpgradesPanelAnim.intermitenceIn(UpgradesPanelAnim.name);
		Invoke("showUnlocks", 0.5f);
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
