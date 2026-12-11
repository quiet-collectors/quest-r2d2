using System;
using UnityEngine;

public class GuiConnectionPopup : GuiObjectContainer
{
	private const int LOGIN_POPUP = 0;

	private const int ERROR_POPUP = 1;

	public static GuiConnectionPopup instance;

	public GuiLabel popupText;

	public GuiLabel bt1Text;

	public GuiLabel bt2Text;

	public GuiObject bt1;

	public GuiObject bt2;

	public GuiObject waitingPopup;

	public GuiObject sendingPopup;

	public AnimSizeFromTo animSize;

	public AnimColorFromTo animBlackColor;

	public AnimColorFromTo animShadowColor;

	public AnimColorFromTo animContentColor;

	public Color defaultColor;

	public Color overColor = Color.white;

	private int activePopup;

	private GuiObject obj;

	private static event GuiConnectionPopupCallBack _onRetry;

	private static event GuiConnectionPopupCallBack _onContinue;

	private void Awake()
	{
		instance = this;
		GuiObject guiObject = (GuiObject)base.gameObject.GetComponent(typeof(GuiObject));
		guiObject.visible = true;
		obj = (GuiObject)animSize.gameObject.GetComponent(typeof(GuiObject));
		obj.visible = false;
		waitingPopup.visible = false;
		sendingPopup.visible = false;
		bt1.MouseEnabled = false;
		bt2.MouseEnabled = false;
		bt1.MouseEvent += b1Handler;
		bt2.MouseEvent += b2Handler;
	}

	private void colorizeGUI()
	{
		if (PlayerSession.selectedCharacter != -1)
		{
			BroadcastMessage("setTeamColor", PlayerSession.characterPrg[PlayerSession.selectedCharacter].GetTeam(), SendMessageOptions.DontRequireReceiver);
		}
	}

	public void showLoginPopup()
	{
		waitingPopup.visible = false;
		sendingPopup.visible = false;
		bt1.MouseEnabled = true;
		bt2.MouseEnabled = true;
		colorizeGUI();
		popupText.text = Strings.Get(StringConsts.LOGIN_TEXT);
		bt1Text.text = Strings.Get(StringConsts.BT_LOGIN);
		bt2Text.text = Strings.Get(StringConsts.BT_CONTINUE_WITHOUT);
		activePopup = 0;
		obj.visible = true;
		animSize.goToSize(animSize.name);
		animBlackColor.goToColor(animBlackColor.name);
		Invoke("showShadow", 0.15f);
		Invoke("showContent", 0.5f);
	}

	public bool IsErrorPopupVisible()
	{
		return obj.visible;
	}

	public void showErrorPopup()
	{
		waitingPopup.visible = false;
		sendingPopup.visible = false;
		bt1.MouseEnabled = true;
		bt2.MouseEnabled = true;
		colorizeGUI();
		popupText.text = Strings.Get(StringConsts.CONNECTION_ERROR_TEXT);
		bt1Text.text = Strings.Get(StringConsts.BT_TRY_AGAIN);
		bt2Text.text = Strings.Get(StringConsts.BT_CONTINUE_WITHOUT);
		activePopup = 1;
		obj.visible = true;
		animSize.goToSize(animSize.name);
		animBlackColor.goToColor(animBlackColor.name);
		Invoke("showShadow", 0.15f);
		Invoke("showContent", 0.5f);
	}

	public void showSendingPopup()
	{
		Debug.Log("showSendingPopup");
		sendingPopup.visible = true;
		bt1.MouseEnabled = false;
		bt2.MouseEnabled = false;
	}

	public void hideSendingPopup()
	{
		sendingPopup.visible = false;
		bt1.MouseEnabled = true;
		bt2.MouseEnabled = true;
	}

	public void showWaitingPopup()
	{
		waitingPopup.visible = true;
		bt1.MouseEnabled = false;
		bt2.MouseEnabled = false;
	}

	public void hideWaitingPopup()
	{
		waitingPopup.visible = false;
		bt1.MouseEnabled = true;
		bt2.MouseEnabled = true;
	}

	private void showShadow()
	{
		animShadowColor.goToColor(animShadowColor.name);
	}

	private void showContent()
	{
		animContentColor.goToColor(animContentColor.name);
	}

	public void hidePopup()
	{
		animContentColor.comeFromColor(animContentColor.name);
		Invoke("hidePanel", 0.2f);
	}

	private void hidePanel()
	{
		animShadowColor.comeFromColor(animShadowColor.name);
		animSize.comeFromSize(animSize.name);
		Invoke("onPopupGone", 0.35f);
	}

	private void onPopupGone()
	{
		obj.visible = false;
		GuiTexture guiTexture = animBlackColor.GetComponent(typeof(GuiTexture)) as GuiTexture;
		guiTexture.visible = false;
	}

	private void b1Handler(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			if (Camera.mainCamera != null)
			{
				SoundManager.PlaySound(Camera.mainCamera.transform.position, SndId.SND_GUI_MOUSE_OVER);
			}
			bt1.color = overColor;
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			bt1.color = defaultColor;
			break;
		case MouseInteraction.MouseUp:
			if (activePopup == 1)
			{
				retry();
			}
			if (activePopup == 0)
			{
				login();
			}
			break;
		}
	}

	private void b2Handler(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			if (Camera.current != null)
			{
				SoundManager.PlaySound(Camera.current.transform.position, SndId.SND_GUI_MOUSE_OVER);
			}
			bt2.color = overColor;
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			bt2.color = defaultColor;
			break;
		case MouseInteraction.MouseUp:
			continueWithoutSaving();
			break;
		}
	}

	private void cancel()
	{
		Debug.Log("cancel!!!");
		hideWaitingPopup();
		GameObject gameObject = GameObject.Find("BackEnd");
		if (gameObject != null)
		{
			BackEnd backEnd = gameObject.GetComponent(typeof(BackEnd)) as BackEnd;
			backEnd.Cancel();
		}
	}

	private void login()
	{
		if (ConfigParams.returnURL != "")
		{
			Application.OpenURL($"{ConfigParams.LegoWebSite}?ReturnUrl={ConfigParams.returnURL}");
		}
		else
		{
			Application.OpenURL($"{ConfigParams.LegoWebSite}");
		}
	}

	private void onLogin()
	{
		hideWaitingPopup();
		hidePopup();
	}

	private void retry()
	{
		if (GuiConnectionPopup._onRetry != null)
		{
			GuiConnectionPopup._onRetry();
			GuiConnectionPopup._onRetry = null;
			return;
		}
		Debug.Log("GuiConnectionPopup.Retry");
		GameObject gameObject = GameObject.Find("BackEnd");
		if (gameObject != null)
		{
		}
		showSendingPopup();
	}

	public void SetRetryCB(GuiConnectionPopupCallBack cbFn)
	{
		GuiConnectionPopup._onRetry = (GuiConnectionPopupCallBack)Delegate.Combine(GuiConnectionPopup._onRetry, cbFn);
	}

	public void SetContinueCB(GuiConnectionPopupCallBack cbFn)
	{
		GuiConnectionPopup._onContinue = (GuiConnectionPopupCallBack)Delegate.Combine(GuiConnectionPopup._onContinue, cbFn);
	}

	private void onRetry()
	{
		hideSendingPopup();
		hidePopup();
	}

	private void continueWithoutSaving()
	{
		if (GuiConnectionPopup._onContinue != null)
		{
			GuiConnectionPopup._onContinue();
			GuiConnectionPopup._onContinue = null;
			return;
		}
		GameObject gameObject = GameObject.Find("BackEnd");
		if (gameObject != null)
		{
			BackEnd backEnd = gameObject.GetComponent(typeof(BackEnd)) as BackEnd;
			backEnd.ContinueWithoutSaving();
		}
		hidePopup();
		SoundManager.FadeOutMusic(2f, OnSplashMusicFadeOut);
	}

	public void OnLoadFinish()
	{
		hideWaitingPopup();
		hidePopup();
		SoundManager.FadeOutMusic(2f, OnSplashMusicFadeOut);
	}

	private void OnSplashMusicFadeOut()
	{
		SceneMasterFG.LoadLobby();
	}
}
