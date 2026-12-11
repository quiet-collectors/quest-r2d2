using UnityEngine;

public class GuiPreloaderManager : MonoBehaviour
{
	public float progress;

	public GuiObject continueButton;

	private AnimColorFromTo continueButtonAnim;

	private GuiLabel continueButtonText;

	public Color overColor;

	public Color defaultColor;

	private bool showContinueButton;

	public bool endPreload;

	private TriviaManager _triviaManager;

	private float _initTime;

	public float secondsToCheck = 2f;

	public float minimumProgressToTrivia = 20f;

	private bool _triviaOnScreen;

	private void Start()
	{
		continueButton.MouseEvent += continueHandle;
		continueButton.visible = false;
		continueButtonAnim = (AnimColorFromTo)continueButton.GetComponent(typeof(AnimColorFromTo));
		continueButtonText = (GuiLabel)continueButton.GetComponentInChildren(typeof(GuiLabel));
		continueButtonText.color = defaultColor;
		_triviaManager = GetComponentInChildren(typeof(TriviaManager)) as TriviaManager;
		_triviaManager.gameObject.SetActiveRecursively(state: false);
		_initTime = Time.time;
		_triviaOnScreen = false;
	}

	private void OnEnable()
	{
		if ((bool)_triviaManager)
		{
			_triviaManager.gameObject.SetActiveRecursively(state: false);
			_initTime = Time.time;
		}
	}

	private void continueHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			continueButtonText.color = overColor;
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			continueButtonText.color = defaultColor;
			break;
		case MouseInteraction.MouseUp:
			continueButton.MouseEnabled = false;
			continueButton.visible = false;
			showContinueButton = false;
			endPreload = false;
			_triviaOnScreen = false;
			_triviaManager.gameObject.SetActiveRecursively(state: false);
			if (GameObject.Find("Characters") == null)
			{
				SceneMasterFG.ShowSplash();
			}
			else
			{
				SceneMasterFG.StartNextLevel();
			}
			break;
		}
	}

	private void Update()
	{
		if (!_triviaOnScreen && Time.time > _initTime + secondsToCheck && progress < minimumProgressToTrivia)
		{
			_triviaManager.StartTrivia();
			_triviaOnScreen = true;
		}
	}

	private void OnGUI()
	{
		if (showContinueButton && !continueButton.visible)
		{
			continueButton.visible = true;
			continueButtonAnim.goToColor(continueButton.name);
			continueButton.MouseEnabled = true;
		}
	}

	public void StartAnimations()
	{
		startR2D2Anim();
		preloaderFadeIn();
		if (ConfigParams.canGoFullScreen)
		{
			Invoke("showFullscreenMessage", 1f);
		}
	}

	public void UpdateProgress(float prg)
	{
		UpdateProgress((int)prg);
	}

	public void UpdateProgress(int prg)
	{
		progress = prg;
		setPreloader(prg);
		if (progress >= 100f)
		{
			preloaderFadeOut();
		}
	}

	public void EndLoading()
	{
		preloaderFadeOut();
	}

	private void startR2D2Anim()
	{
		BroadcastMessage("startR2Journey");
	}

	private void preloaderFadeIn()
	{
		BroadcastMessage("preloaderBarFadeIn");
	}

	public void preloaderFadeOut()
	{
		if (!endPreload)
		{
			endPreload = true;
			BroadcastMessage("preloaderBarFadeOut");
			Invoke("onPreloaderAnimFinished", 1f);
		}
	}

	private void showFullscreenMessage()
	{
		BroadcastMessage("goToColor", "FullscreenMessage", SendMessageOptions.DontRequireReceiver);
		Invoke("hideFullscreenMessage", 7.5f);
	}

	private void hideFullscreenMessage()
	{
		BroadcastMessage("comeFromColor", "FullscreenMessage", SendMessageOptions.DontRequireReceiver);
	}

	public void onPreloaderAnimFinished()
	{
		if (_triviaOnScreen)
		{
			showContinueButton = true;
			return;
		}
		endPreload = false;
		if (GameObject.Find("Characters") == null)
		{
			SceneMasterFG.ShowSplash();
		}
		else
		{
			SceneMasterFG.StartNextLevel();
		}
	}

	private void growPreloader(int value)
	{
		BroadcastMessage("preloaderResizeTo", value, SendMessageOptions.DontRequireReceiver);
	}

	private void setPreloader(int value)
	{
		BroadcastMessage("preloaderSet", value, SendMessageOptions.DontRequireReceiver);
	}
}
