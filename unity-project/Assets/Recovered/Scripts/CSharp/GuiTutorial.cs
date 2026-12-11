using System;
using UnityEngine;

public class GuiTutorial : GuiObjectContainer
{
	public static GuiTutorial instance;

	public GuiObject continueButton;

	public Color overColor = Color.white;

	public Color defaultColor;

	private AnimColorFromTo animColor;

	private GameObject gameCamera;

	private static event GuiTutorialCallBack _onTutorialClose;

	private void Awake()
	{
		instance = this;
		visible = false;
		animColor = base.gameObject.GetComponent(typeof(AnimColorFromTo)) as AnimColorFromTo;
		gameCamera = GameObject.Find("ScrollCamera_V2");
		continueButton.MouseEvent += continueButtonHandle;
	}

	private void continueButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_OVER);
			continueButton.color = overColor;
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			continueButton.color = defaultColor;
			break;
		case MouseInteraction.MouseUp:
			SoundManager.PlaySound(gameCamera.transform.position, SndId.SND_GUI_MOUSE_CLICK);
			continueButton.MouseEnabled = false;
			hideTutorial();
			if (GuiTutorial._onTutorialClose != null)
			{
				GuiTutorial._onTutorialClose();
				GuiTutorial._onTutorialClose = null;
			}
			break;
		}
	}

	public void showTutorial()
	{
		if (PlayerSession.selectedCharacter != -1)
		{
			BroadcastMessage("setTeamColor", PlayerSession.characterPrg[PlayerSession.selectedCharacter].GetTeam(), SendMessageOptions.DontRequireReceiver);
		}
		visible = true;
		continueButton.MouseEnabled = true;
		animColor.goToColor(animColor.name);
	}

	public void showTutorial(GuiTutorialCallBack cbFn)
	{
		GuiTutorial._onTutorialClose = (GuiTutorialCallBack)Delegate.Combine(GuiTutorial._onTutorialClose, cbFn);
		showTutorial();
	}

	public void hideTutorial()
	{
		animColor.comeFromColor(animColor.name);
		Invoke("onTutorialHidden", 0.5f);
	}

	private void onTutorialHidden()
	{
		visible = false;
	}
}
