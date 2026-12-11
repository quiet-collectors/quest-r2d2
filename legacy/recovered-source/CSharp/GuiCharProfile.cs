using UnityEngine;

public class GuiCharProfile : MonoBehaviour
{
	public static GuiCharProfile instance;

	public AnimColorFromTo contentsAnim;

	public GameObject spotLight;

	public GuiSpecialButtonExt SwapButton;

	public GuiSpecialButtonExt NextButton;

	public GuiSpecialButtonExt ConfirmButton;

	public GuiObject UpgradeContainer;

	public GuiLabel UpgradeCounter;

	public GuiRankIcon rankIcon;

	public Color ConfirmDisabledColor;

	public GuiLabel FirstNameLabel;

	public GuiLabel LastNameLabel;

	public GuiLabel RankLabel;

	public GuiSkill skill1;

	public GuiSkill skill2;

	public GuiSkill skill3;

	public GuiSkill skill4;

	public GuiSkill skill5;

	public GuiSkill skill6;

	public GuiSkill skill7;

	public GuiR2Progress progressBar;

	public bool hotspotEnabled = true;

	private GuiObject obj;

	private GuiConnectionPopup connPopup;

	private void Awake()
	{
		instance = this;
		GameObject gameObject = GameObject.Find("ConnectionPopup");
		connPopup = gameObject.GetComponent(typeof(GuiConnectionPopup)) as GuiConnectionPopup;
	}

	private void Start()
	{
		obj = (GuiObject)base.gameObject.GetComponent(typeof(GuiObject));
		obj.visible = false;
		SwapButton.MouseEvent += SwapButtonHandle;
		NextButton.MouseEvent += NextButtonHandle;
		ConfirmButton.MouseEvent += ConfirmButtonHandle;
		UpgradeContainer.MouseEvent += UpgradeContainerHandle;
		hideLights();
	}

	public void enableHotspots(bool enable)
	{
		if (enable)
		{
			GuiMainMenuManager.instance.enableButtons();
		}
		else
		{
			GuiTooltip.instance.hideTooltip();
			GuiMainMenuManager.instance.disableButtons();
		}
		hotspotEnabled = enable;
		skill1.Hotspot.MouseEnabled = enable;
		skill2.Hotspot.MouseEnabled = enable;
		skill3.Hotspot.MouseEnabled = enable;
		skill4.Hotspot.MouseEnabled = enable;
		skill5.Hotspot.MouseEnabled = enable;
		skill6.Hotspot.MouseEnabled = enable;
		skill7.Hotspot.MouseEnabled = enable;
	}

	private void SwapButtonHandle(object sender, MouseEventArgs args)
	{
		if (!hotspotEnabled)
		{
			return;
		}
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			SwapButton.colorFromTo.goToColor(SwapButton.name);
			SwapButton.sizeFromTo.goToSize(SwapButton.name);
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			SwapButton.colorFromTo.comeFromColor(SwapButton.name);
			SwapButton.sizeFromTo.comeFromSize(SwapButton.name);
			break;
		case MouseInteraction.MouseUp:
			if (PlayerSession.selectedCharacter != -1)
			{
				PlayerSession.characterPrg[PlayerSession.selectedCharacter].CancelSkills();
			}
			SwapButton.MouseEnabled = false;
			GuiTooltip.instance.hideTooltip();
			GuiMainMenuManager.instance.goToSection(1);
			break;
		}
	}

	private void NextButtonHandle(object sender, MouseEventArgs args)
	{
		if (!hotspotEnabled)
		{
			return;
		}
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			NextButton.colorFromTo.goToColor(NextButton.name);
			NextButton.sizeFromTo.goToSize(NextButton.name);
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			NextButton.colorFromTo.comeFromColor(NextButton.name);
			NextButton.sizeFromTo.comeFromSize(NextButton.name);
			break;
		case MouseInteraction.MouseUp:
			PlayerSession.characterPrg[PlayerSession.selectedCharacter].CancelSkills();
			NextButton.MouseEnabled = false;
			GuiTooltip.instance.hideTooltip();
			if (GuiMainMenuManager.instance.comingFromProfileButton)
			{
				GuiMainMenuManager.instance.goToSection(GuiMainMenuManager.instance.previousSection);
				break;
			}
			if (PlayerSession.selectedCharacter != -1)
			{
				PlayerSession.characterPrg[PlayerSession.selectedCharacter].CancelSkills();
			}
			GuiMainMenuManager.instance.nextSection();
			break;
		}
	}

	private void ConfirmButtonHandle(object sender, MouseEventArgs args)
	{
		if (!hotspotEnabled)
		{
			return;
		}
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			ConfirmButton.colorFromTo.goToColor(ConfirmButton.name);
			ConfirmButton.sizeFromTo.goToSize(ConfirmButton.name);
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			if (ConfirmButton.MouseEnabled)
			{
				ConfirmButton.colorFromTo.comeFromColor(ConfirmButton.name);
				ConfirmButton.sizeFromTo.comeFromSize(ConfirmButton.name);
			}
			break;
		case MouseInteraction.MouseUp:
		{
			PlayerSession.characterPrg[PlayerSession.selectedCharacter].ConfirmSkills();
			confirmEnabled(enabled: false);
			GameObject gameObject = GameObject.Find("BackEnd");
			if (gameObject != null)
			{
				BackEnd backEnd = gameObject.GetComponent(typeof(BackEnd)) as BackEnd;
				if (backEnd.IsLoggedIn)
				{
					ConfirmButton.MouseEnabled = false;
					enableHotspots(enable: false);
					confirmChangesToBackEnd();
				}
			}
			updateBrickCounter();
			resetSkills();
			break;
		}
		}
	}

	private void confirmChangesToBackEnd()
	{
		GameObject gameObject = GameObject.Find("BackEnd");
		if (gameObject != null)
		{
			BackEnd backEnd = gameObject.GetComponent(typeof(BackEnd)) as BackEnd;
			if (backEnd.IsLoggedIn)
			{
				connPopup.showSendingPopup();
				backEnd.Save(PlayerSession.GetXMLState(), OnSaveDone);
			}
		}
	}

	private void OnSaveDone(CommResult cr, string msg)
	{
		switch (cr)
		{
		case CommResult.DONE_OK:
			connPopup.hideSendingPopup();
			enableHotspots(enable: true);
			break;
		case CommResult.DONE_TIMEOUT:
		case CommResult.DONE_ERROR:
			connPopup.SetContinueCB(continueFn);
			connPopup.SetRetryCB(retryLoad);
			connPopup.showErrorPopup();
			break;
		case CommResult.DONE_NOT_LOGGED:
			connPopup.SetContinueCB(continueFn);
			connPopup.showLoginPopup();
			break;
		}
	}

	private void retryLoad()
	{
		connPopup.hidePopup();
		GameObject gameObject = GameObject.Find("BackEnd");
		if (gameObject != null)
		{
			connPopup.showSendingPopup();
			BackEnd backEnd = gameObject.GetComponent(typeof(BackEnd)) as BackEnd;
			backEnd.Save(PlayerSession.GetXMLState(), OnSaveDone);
		}
	}

	private void continueFn()
	{
		connPopup.hidePopup();
		enableHotspots(enable: true);
	}

	private void UpgradeContainerHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			GuiTooltip.instance.showTooltip(Strings.Get(StringConsts.PLATINUM_BRICK_DESC));
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			GuiTooltip.instance.hideTooltip();
			break;
		}
	}

	private void reset()
	{
		GuiTooltip.instance.hideTooltip();
		RankLabel.text = PlayerSession.characterPrg[PlayerSession.selectedCharacter].GetRankPrefix() + " " + PlayerSession.characterPrg[PlayerSession.selectedCharacter].GetRankName();
		FirstNameLabel.text = Characters.GetFirstName(PlayerSession.selectedCharacter);
		LastNameLabel.text = Characters.GetLastName(PlayerSession.selectedCharacter);
		progressBar.setR2D2Progress(PlayerSession.characterPrg[PlayerSession.selectedCharacter].r2d2Progress);
		progressBar.characterNum = PlayerSession.selectedCharacter;
		rankIcon.setRankIcon(PlayerSession.characterPrg[PlayerSession.selectedCharacter].GetRankPrefix(), PlayerSession.characterPrg[PlayerSession.selectedCharacter].GetRankName());
		SwapButton.MouseEnabled = true;
		NextButton.MouseEnabled = true;
		resetSkills();
		colorizeGui();
		updateBrickCounter();
		confirmEnabled(enabled: false);
	}

	private void resetSkills()
	{
		skill1.reset();
		skill2.reset();
		skill3.reset();
		skill4.reset();
		skill5.reset();
		skill6.reset();
		skill7.reset();
	}

	public void Show(object sender, int num)
	{
		Show();
	}

	public void Show()
	{
		GuiTooltip.instance.hideTooltip();
		obj.visible = true;
		reset();
		showContents();
		showLights();
		Invoke("OnShown", 0.5f);
	}

	public void Hide()
	{
		GuiTooltip.instance.hideTooltip();
		hideContents();
		hideLights();
		Invoke("OnHidden", 0.5f);
	}

	private void OnHidden()
	{
		obj.visible = false;
	}

	private void OnShown()
	{
	}

	private void showContents()
	{
		contentsAnim.goToColor(contentsAnim.name);
	}

	private void hideContents()
	{
		contentsAnim.comeFromColor(contentsAnim.name);
	}

	public void showLights()
	{
		spotLight.active = true;
	}

	private void hideLights()
	{
		spotLight.active = false;
	}

	private void colorizeGui()
	{
		BroadcastMessage("setTeamColor", PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter), SendMessageOptions.DontRequireReceiver);
		skill1.colorizeSkill();
		skill2.colorizeSkill();
		skill3.colorizeSkill();
		skill4.colorizeSkill();
		skill5.colorizeSkill();
		skill6.colorizeSkill();
		skill7.colorizeSkill();
	}

	public static void confirmEnabled(bool enabled)
	{
		if (enabled)
		{
			instance.ConfirmButton.MouseEnabled = true;
			instance.ConfirmButton.colorFromTo.setColorFrom(instance.ConfirmButton.name);
			return;
		}
		instance.ConfirmButton.MouseEnabled = false;
		instance.ConfirmButton.colorFromTo.t.stop();
		instance.ConfirmButton.colorFromTo.tweening = false;
		instance.ConfirmButton.color = instance.ConfirmDisabledColor;
	}

	public static void updateBrickCounter()
	{
		instance.UpgradeCounter.text = PlayerSession.characterPrg[PlayerSession.selectedCharacter].bricksToAssign.ToString();
	}

	public static void syncBrickGlowings()
	{
		instance.skill1.syncBrickGlowing();
		instance.skill2.syncBrickGlowing();
		instance.skill3.syncBrickGlowing();
		instance.skill4.syncBrickGlowing();
		instance.skill5.syncBrickGlowing();
		instance.skill6.syncBrickGlowing();
		instance.skill7.syncBrickGlowing();
	}
}
