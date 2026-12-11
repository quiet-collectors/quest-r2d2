using UnityEngine;

public class GuiTextScrollManager : MonoBehaviour
{
	public GuiObject continueButton;

	private BackEnd _be;

	private bool continueClicked;

	private bool errorOnGetURL;

	private void Awake()
	{
		continueButton.MouseEvent += continueButtonHandle;
		continueButton.MouseEnabled = false;
	}

	private void Start()
	{
		startSplashAnim();
		GameObject gameObject = GameObject.Find("BackEnd");
		if (gameObject != null)
		{
			_be = gameObject.GetComponent(typeof(BackEnd)) as BackEnd;
		}
	}

	private void continueButtonHandle(object sender, MouseEventArgs args)
	{
		MouseInteraction type = args.Type;
		if (type == MouseInteraction.MouseUp)
		{
			continueClicked = true;
			continueButton.MouseEnabled = false;
			onScrollGone();
		}
	}

	private void skip()
	{
	}

	private void startSplashAnim()
	{
		Invoke("showSkipMessage", 2f);
		Invoke("onScrollGone", 28f);
	}

	private void showSkipMessage()
	{
		continueButton.MouseEnabled = true;
		BroadcastMessage("goToColor", "SkipMessage");
	}

	private void onScrollGone()
	{
		GuiGroup guiGroup = base.gameObject.GetComponent(typeof(GuiGroup)) as GuiGroup;
		guiGroup.visible = false;
		if (errorOnGetURL)
		{
			if (!GuiConnectionPopup.instance.IsErrorPopupVisible())
			{
				GuiConnectionPopup.instance.SetRetryCB(retryLoad);
				GuiConnectionPopup.instance.showErrorPopup();
				continueButton.MouseEnabled = false;
			}
			return;
		}
		switch (_be.GetCommandResult())
		{
		case CommResult.DONE_OK:
			GuiConnectionPopup.instance.hidePopup();
			continueButton.MouseEnabled = false;
			SoundManager.FadeOutMusic(3f, OnSplashMusicFadeOut);
			break;
		case CommResult.DONE_NOT_LOGGED:
			GuiConnectionPopup.instance.showLoginPopup();
			continueButton.MouseEnabled = false;
			break;
		case CommResult.DONE_TIMEOUT:
		case CommResult.DONE_ERROR:
			if (!GuiConnectionPopup.instance.IsErrorPopupVisible())
			{
				GuiConnectionPopup.instance.SetRetryCB(retryLoad);
				GuiConnectionPopup.instance.showErrorPopup();
				continueButton.MouseEnabled = false;
			}
			break;
		default:
			GuiConnectionPopup.instance.showWaitingPopup();
			break;
		}
	}

	private void retryLoad()
	{
		GuiConnectionPopup.instance.hidePopup();
		_be.Load(OnLoadDone);
		GuiConnectionPopup.instance.showWaitingPopup();
	}

	private void retryGetURL()
	{
		GuiConnectionPopup.instance.hidePopup();
		LegoBackEnd.GetURLs(OnGetURLDone);
		GuiConnectionPopup.instance.showWaitingPopup();
	}

	public void OnOperationDone()
	{
		GuiConnectionPopup.instance.hideWaitingPopup();
		switch (_be.GetCommandResult())
		{
		case CommResult.DONE_OK:
			SoundManager.FadeOutMusic(3f, OnSplashMusicFadeOut);
			break;
		case CommResult.DONE_NOT_LOGGED:
			GuiConnectionPopup.instance.showLoginPopup();
			continueButton.MouseEnabled = false;
			break;
		case CommResult.DONE_TIMEOUT:
		case CommResult.DONE_ERROR:
			GuiConnectionPopup.instance.SetRetryCB(retryLoad);
			GuiConnectionPopup.instance.showErrorPopup();
			continueButton.MouseEnabled = false;
			break;
		}
	}

	public void OnLoadDone(CommResult cr, string msg)
	{
		switch (cr)
		{
		case CommResult.DONE_OK:
			if (continueClicked)
			{
				SoundManager.FadeOutMusic(3f, OnSplashMusicFadeOut);
			}
			break;
		case CommResult.DONE_NOT_LOGGED:
			if (continueClicked)
			{
				GuiConnectionPopup.instance.showLoginPopup();
				continueButton.MouseEnabled = false;
			}
			break;
		case CommResult.DONE_TIMEOUT:
		case CommResult.DONE_ERROR:
			if (continueClicked && !GuiConnectionPopup.instance.IsErrorPopupVisible())
			{
				GuiConnectionPopup.instance.SetRetryCB(retryLoad);
				GuiConnectionPopup.instance.showErrorPopup();
				continueButton.MouseEnabled = false;
			}
			break;
		}
	}

	public void OnGetURLDone(CommResult cr, string msg)
	{
		switch (cr)
		{
		case CommResult.DONE_OK:
		{
			errorOnGetURL = false;
			Debug.Log($"The Login URL is: {msg}");
			ConfigParams.LegoWebSite = msg;
			GameObject gameObject = GameObject.Find("BackEnd");
			if (gameObject != null)
			{
				_be = gameObject.GetComponent(typeof(BackEnd)) as BackEnd;
				_be.Load(OnLoadDone);
			}
			break;
		}
		case CommResult.DONE_TIMEOUT:
		case CommResult.DONE_ERROR:
			errorOnGetURL = true;
			if (continueClicked && !GuiConnectionPopup.instance.IsErrorPopupVisible())
			{
				GuiConnectionPopup.instance.SetRetryCB(retryGetURL);
				GuiConnectionPopup.instance.showErrorPopup();
				continueButton.MouseEnabled = false;
			}
			break;
		}
	}

	private void OnSplashMusicFadeOut()
	{
		SceneMasterFG.LoadLobby();
	}
}
