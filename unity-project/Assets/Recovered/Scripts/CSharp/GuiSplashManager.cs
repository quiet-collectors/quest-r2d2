using UnityEngine;

public class GuiSplashManager : MonoBehaviour
{
	public GuiObject continueButton;

	public GameObject scrollText;

	private bool skipAvailable = true;

	private void Awake()
	{
		continueButton.MouseEvent += continueButtonHandle;
		continueButton.MouseEnabled = false;
	}

	private void Start()
	{
		startSplashAnim();
		Invoke("StartSplashMusic", 0f);
	}

	private void StartSplashMusic()
	{
		SoundManager.PlayMusic(SndId.SND_SPLASH);
	}

	private void continueButtonHandle(object sender, MouseEventArgs args)
	{
		MouseInteraction type = args.Type;
		if (type == MouseInteraction.MouseUp)
		{
			if (skipAvailable)
			{
				skip();
				return;
			}
			continueButton.MouseEnabled = false;
			hideSplash();
		}
	}

	private void skip()
	{
		skipAvailable = false;
		CancelInvoke();
		BroadcastMessage("setSize", "Logo", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("setColor", "Logo", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("setPosition", "Logo", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("setSize", "Characters", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("setColor", "Message", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("setColor", "Glow", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("setColor", "R2D2", SendMessageOptions.DontRequireReceiver);
		BroadcastMessage("setPosition", "3MLogo", SendMessageOptions.DontRequireReceiver);
	}

	private void startSplashAnim()
	{
		continueButton.MouseEnabled = true;
		resizeLogo();
	}

	private void resizeLogo()
	{
		BroadcastMessage("goToSize", "Logo", SendMessageOptions.DontRequireReceiver);
		Invoke("showLogo", 1f);
	}

	private void showLogo()
	{
		BroadcastMessage("goToColor", "Logo", SendMessageOptions.DontRequireReceiver);
		Invoke("moveLogo", 1f);
	}

	private void moveLogo()
	{
		BroadcastMessage("goToPosition", "Logo", SendMessageOptions.DontRequireReceiver);
		Invoke("showGlow", 2.5f);
		Invoke("showCharacters", 2.75f);
		Invoke("showR2D2", 0.5f);
	}

	private void showCharacters()
	{
		BroadcastMessage("goToSize", "Characters", SendMessageOptions.DontRequireReceiver);
		Invoke("show3MLogo", 1f);
		Invoke("showMessage", 1f);
	}

	private void showGlow()
	{
		BroadcastMessage("goToColor", "Glow", SendMessageOptions.DontRequireReceiver);
	}

	private void showMessage()
	{
		BroadcastMessage("goToColor", "Message", SendMessageOptions.DontRequireReceiver);
		continueButton.MouseEnabled = true;
		skipAvailable = false;
	}

	private void show3MLogo()
	{
		BroadcastMessage("goToPosition", "3MLogo", SendMessageOptions.DontRequireReceiver);
	}

	private void showR2D2()
	{
		BroadcastMessage("goToColor", "R2D2", SendMessageOptions.DontRequireReceiver);
	}

	private void hideSplash()
	{
		BroadcastMessage("goToColor", "SplashElements", SendMessageOptions.DontRequireReceiver);
		Invoke("onSplashGone", 1f);
	}

	private void onSplashGone()
	{
		scrollText.SetActiveRecursively(state: true);
		GuiTextScrollManager guiTextScrollManager = scrollText.GetComponent(typeof(GuiTextScrollManager)) as GuiTextScrollManager;
		LegoBackEnd.GetURLs(guiTextScrollManager.OnGetURLDone);
	}
}
