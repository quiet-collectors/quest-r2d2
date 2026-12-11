using UnityEngine;

public class GuiHowToManager : MonoBehaviour
{
	public GuiObject continueButton;

	private bool skipAvailable;

	private SceneMasterFG sm;

	private bool maxLoaded;

	private void Awake()
	{
		continueButton.MouseEvent += continueButtonHandle;
		continueButton.MouseEnabled = false;
	}

	private void Start()
	{
		colorizeGUI();
		showScreen();
		setFullScreenWidgetVis();
	}

	private void setFullScreenWidgetVis()
	{
		GameObject gameObject = GameObject.Find("GUIHowToPlay/Bottom/FSKey");
		if (gameObject != null)
		{
			GuiGroup guiGroup = gameObject.GetComponent(typeof(GuiGroup)) as GuiGroup;
			guiGroup.visible = ConfigParams.canGoFullScreen;
		}
	}

	private void FixedUpdate()
	{
		if (!maxLoaded)
		{
			int num = (int)(SceneMasterFG.GetSceneLoadProgress() * 100f);
			if (num < 100)
			{
				setPreloader(num);
				return;
			}
			maxLoaded = true;
			setPreloader(100);
			hideLoading();
			skipAvailable = true;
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
		else
		{
			Debug.Log("Cannot find SceneMaster nor LevelParameters");
		}
	}

	private void continueButtonHandle(object sender, MouseEventArgs args)
	{
		MouseInteraction type = args.Type;
		if (type == MouseInteraction.MouseUp && skipAvailable)
		{
			skipAvailable = false;
			showAll();
			SceneMasterFG.SwitchToFirstRoom();
		}
	}

	private void showAll()
	{
		CancelInvoke();
		BroadcastMessage("skipIntermitenceIn", "Title", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("skipTyping", "TitleText", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("setColor", "SemiCircs", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("setSize", "SemiCircs", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("setColor", "1move", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("setColor", "2jump_attack", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("setColor", "3force", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("setColor", "4dash", SendMessageOptions.DontRequireReceiver);
	}

	private void showScreen()
	{
		BroadcastMessage("goToColor", "Black", SendMessageOptions.DontRequireReceiver);
		Invoke("showTitle", 1f);
	}

	private void showTitle()
	{
		continueButton.MouseEnabled = true;
		BroadcastMessage("intermitenceIn", "Title", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("intermitenceIn", "Bottom", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("SetVisibleToTrue", "Title", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("SetVisibleToTrue", "TitleText", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("SetVisibleToTrue", "SemiCircs", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("SetVisibleToTrue", "1move", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("SetVisibleToTrue", "2jump_attack", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("SetVisibleToTrue", "3force", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("SetVisibleToTrue", "4dash", SendMessageOptions.DontRequireReceiver);
		Invoke("typeTitleText", 0.75f);
	}

	private void typeTitleText()
	{
		BroadcastMessage("startTyping", "TitleText", SendMessageOptions.DontRequireReceiver);
		Invoke("showSemiCircs", 0.5f);
	}

	private void showSemiCircs()
	{
		BroadcastMessage("goToColor", "SemiCircs", SendMessageOptions.DontRequireReceiver);
		Invoke("expandSemiCircs", 0.5f);
	}

	private void expandSemiCircs()
	{
		BroadcastMessage("goToSize", "SemiCircs", SendMessageOptions.DontRequireReceiver);
		Invoke("showMove", 0.4f);
	}

	private void showMove()
	{
		BroadcastMessage("goToColor", "1move", SendMessageOptions.DontRequireReceiver);
		Invoke("showJump", 0.35f);
	}

	private void showJump()
	{
		BroadcastMessage("goToColor", "2jump_attack", SendMessageOptions.DontRequireReceiver);
		Invoke("showForce", 0.35f);
	}

	private void showForce()
	{
		BroadcastMessage("goToColor", "3force", SendMessageOptions.DontRequireReceiver);
		Invoke("showDash", 0.35f);
	}

	private void showDash()
	{
		BroadcastMessage("goToColor", "4dash", SendMessageOptions.DontRequireReceiver);
		int num = (int)SceneMasterFG.GetSceneLoadProgress() * 100;
		if (num < 100)
		{
			Invoke("showLoading", 0.5f);
		}
	}

	private void showLoading()
	{
		skipAvailable = false;
		continueButton.MouseEnabled = false;
		BroadcastMessage("goToColor", "Loading", SendMessageOptions.DontRequireReceiver);
	}

	private void hideLoading()
	{
		BroadcastMessage("comeFromColor", "Loading", SendMessageOptions.DontRequireReceiver);
		Invoke("showContinue", 0.5f);
	}

	private void showContinue()
	{
		continueButton.MouseEnabled = true;
		BroadcastMessage("goToColor", "ContinueMessage", SendMessageOptions.DontRequireReceiver);
	}

	public void growPreloader(int value)
	{
		BroadcastMessage("preloaderResizeTo", value, SendMessageOptions.DontRequireReceiver);
	}

	public void setPreloader(int value)
	{
		BroadcastMessage("preloaderSet", value, SendMessageOptions.DontRequireReceiver);
	}
}
