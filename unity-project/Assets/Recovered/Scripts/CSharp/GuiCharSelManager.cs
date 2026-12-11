using UnityEngine;

public class GuiCharSelManager : MonoBehaviour
{
	public GameObject Lights;

	public GameObject Obiwan;

	public GameObject Anakin;

	public GameObject Asajj;

	public GameObject Dooku;

	public CharacterSlot slotObiwan;

	public CharacterSlot slotAnakin;

	public CharacterSlot slotAsajj;

	public CharacterSlot slotDooku;

	public QuestLegacyEmitter particlesObiwan;

	public QuestLegacyEmitter particlesAnakin;

	public QuestLegacyEmitter particlesAsajj;

	public QuestLegacyEmitter particlesDooku;

	public GameObject lockObiwan;

	public GameObject lockDooku;

	public GuiRankIcon obiwanRankIcon;

	public GuiLabel obiwanRank;

	public GuiLabel obiwanFirstName;

	public GuiLabel obiwanLastName;

	public GuiR2Progress obiwanProgress;

	private GuiObject obiwanInfo;

	public GuiRankIcon anakinRankIcon;

	public GuiLabel anakinRank;

	public GuiLabel anakinFirstName;

	public GuiLabel anakinLastName;

	public GuiR2Progress anakinProgress;

	private GuiObject anakinInfo;

	public GuiRankIcon asajjRankIcon;

	public GuiLabel asajjRank;

	public GuiLabel asajjFirstName;

	public GuiLabel asajjLastName;

	public GuiR2Progress asajjProgress;

	private GuiObject asajjInfo;

	public GuiRankIcon dookuRankIcon;

	public GuiLabel dookuRank;

	public GuiLabel dookuFirstName;

	public GuiLabel dookuLastName;

	public GuiR2Progress dookuProgress;

	private GuiObject dookuInfo;

	public GameObject characterTarget;

	private Vector3 slotObiwanPosition;

	private Vector3 slotAnakinPosition;

	private Vector3 slotAsajjPosition;

	private Vector3 slotDookuPosition;

	private GuiObject obj;

	public bool hotspotsEnabled;

	public static GuiCharSelManager instance;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		obj = (GuiObject)base.gameObject.GetComponent(typeof(GuiObject));
		obj.visible = false;
		obiwanInfo = obiwanFirstName.Parent.Parent;
		anakinInfo = anakinFirstName.Parent.Parent;
		asajjInfo = asajjFirstName.Parent.Parent;
		dookuInfo = dookuFirstName.Parent.Parent;
		slotObiwanPosition = Obiwan.transform.position;
		slotAnakinPosition = Anakin.transform.position;
		slotAsajjPosition = Asajj.transform.position;
		slotDookuPosition = Dooku.transform.position;
		reset();
		if (PlayerSession.selectedCharacter == -1)
		{
			deselectCharacter();
		}
		showLights();
	}

	private void Update()
	{
		if (GuiMainMenuManager.instance.currentSection != 1 || !hotspotsEnabled)
		{
			return;
		}
		GuiEvent lastEvent = Picker3D.GetLastEvent(27);
		if (lastEvent == null)
		{
			return;
		}
		if (lastEvent.go == slotObiwan.hotspot)
		{
			if (PlayerSession.IsCharacterAvailable(0))
			{
				switch (lastEvent.type)
				{
				case MouseInteraction.MouseOver:
				case MouseInteraction.DragOver:
					SoundManager.PlaySound(Obiwan.transform.position, SndId.SND_OVER_CHARACTER);
					slotObiwan.goToColor();
					break;
				case MouseInteraction.MouseOut:
				case MouseInteraction.DragOut:
					slotObiwan.comeFromColor();
					break;
				case MouseInteraction.MouseUp:
					hotspotsEnabled = false;
					slotObiwan.comeFromColor();
					SoundManager.PlaySound(Obiwan.transform.position, SndId.SND_OBI_WAN_SELECTED);
					selectCharacter(0);
					break;
				}
			}
		}
		else if (lastEvent.go == slotAnakin.hotspot)
		{
			if (PlayerSession.IsCharacterAvailable(1))
			{
				switch (lastEvent.type)
				{
				case MouseInteraction.MouseOver:
				case MouseInteraction.DragOver:
					SoundManager.PlaySound(Anakin.transform.position, SndId.SND_OVER_CHARACTER);
					slotAnakin.goToColor();
					break;
				case MouseInteraction.MouseOut:
				case MouseInteraction.DragOut:
					slotAnakin.comeFromColor();
					break;
				case MouseInteraction.MouseUp:
					hotspotsEnabled = false;
					slotAnakin.comeFromColor();
					SoundManager.PlaySound(Anakin.transform.position, SndId.SND_ANAKIN_SELECTED);
					selectCharacter(1);
					break;
				}
			}
		}
		else if (lastEvent.go == slotAsajj.hotspot)
		{
			if (PlayerSession.IsCharacterAvailable(2))
			{
				switch (lastEvent.type)
				{
				case MouseInteraction.MouseOver:
				case MouseInteraction.DragOver:
					SoundManager.PlaySound(Asajj.transform.position, SndId.SND_OVER_CHARACTER);
					slotAsajj.goToColor();
					break;
				case MouseInteraction.MouseOut:
				case MouseInteraction.DragOut:
					slotAsajj.comeFromColor();
					break;
				case MouseInteraction.MouseUp:
					hotspotsEnabled = false;
					slotAsajj.comeFromColor();
					SoundManager.PlaySound(Asajj.transform.position, SndId.SND_ASSAJ_SELECTED);
					selectCharacter(2);
					break;
				}
			}
		}
		else if (lastEvent.go == slotDooku.hotspot && PlayerSession.IsCharacterAvailable(3))
		{
			switch (lastEvent.type)
			{
			case MouseInteraction.MouseOver:
			case MouseInteraction.DragOver:
				SoundManager.PlaySound(Dooku.transform.position, SndId.SND_OVER_CHARACTER);
				slotDooku.goToColor();
				break;
			case MouseInteraction.MouseOut:
			case MouseInteraction.DragOut:
				slotDooku.comeFromColor();
				break;
			case MouseInteraction.MouseUp:
				hotspotsEnabled = false;
				slotDooku.comeFromColor();
				selectCharacter(3);
				SoundManager.PlaySound(Dooku.transform.position, SndId.SND_DOOKU_SELECTED);
				break;
			}
		}
	}

	private void reset()
	{
		particlesObiwan.emit = false;
		particlesAnakin.emit = false;
		particlesAsajj.emit = false;
		particlesDooku.emit = false;
		if (PlayerSession.IsCharacterAvailable(0))
		{
			lockObiwan.SetActiveRecursively(state: false);
			Obiwan.SetActiveRecursively(state: true);
			obiwanInfo.visible = true;
			obiwanRank.text = PlayerSession.characterPrg[0].GetRankPrefix() + " " + PlayerSession.characterPrg[0].GetRankName();
			obiwanFirstName.text = Characters.GetFirstName(0);
			obiwanLastName.text = Characters.GetLastName(0);
			obiwanProgress.characterNum = 0;
			if (GuiMainMenuManager.instance.characterJustWon == 0)
			{
				obiwanProgress.setR2D2Progress(PlayerSession.characterPrg[0].r2d2Progress, hascharacterJustWon: true);
			}
			else
			{
				obiwanProgress.setR2D2Progress(PlayerSession.characterPrg[0].r2d2Progress);
			}
			obiwanRankIcon.setRankIcon(PlayerSession.characterPrg[0].GetRankPrefix(), PlayerSession.characterPrg[0].GetRankName());
		}
		else
		{
			lockObiwan.SetActiveRecursively(state: true);
			Obiwan.SetActiveRecursively(state: false);
			obiwanInfo.visible = false;
		}
		if (PlayerSession.IsCharacterAvailable(1))
		{
			Anakin.SetActiveRecursively(state: true);
			anakinInfo.visible = true;
			anakinRank.text = PlayerSession.characterPrg[1].GetRankPrefix() + " " + PlayerSession.characterPrg[1].GetRankName();
			anakinFirstName.text = Characters.GetFirstName(1);
			anakinLastName.text = Characters.GetLastName(1);
			anakinProgress.characterNum = 1;
			if (GuiMainMenuManager.instance.characterJustWon == 1)
			{
				anakinProgress.setR2D2Progress(PlayerSession.characterPrg[1].r2d2Progress, hascharacterJustWon: true);
			}
			else
			{
				anakinProgress.setR2D2Progress(PlayerSession.characterPrg[1].r2d2Progress);
			}
			anakinRankIcon.setRankIcon(PlayerSession.characterPrg[1].GetRankPrefix(), PlayerSession.characterPrg[1].GetRankName());
		}
		else
		{
			Anakin.SetActiveRecursively(state: false);
			anakinInfo.visible = false;
		}
		if (PlayerSession.IsCharacterAvailable(2))
		{
			Asajj.SetActiveRecursively(state: true);
			asajjInfo.visible = true;
			asajjRank.text = PlayerSession.characterPrg[2].GetRankPrefix() + " " + PlayerSession.characterPrg[2].GetRankName();
			asajjFirstName.text = Characters.GetFirstName(2);
			asajjLastName.text = Characters.GetLastName(2);
			asajjProgress.characterNum = 2;
			if (GuiMainMenuManager.instance.characterJustWon == 2)
			{
				asajjProgress.setR2D2Progress(PlayerSession.characterPrg[2].r2d2Progress, hascharacterJustWon: true);
			}
			else
			{
				asajjProgress.setR2D2Progress(PlayerSession.characterPrg[2].r2d2Progress);
			}
			asajjRankIcon.setRankIcon(PlayerSession.characterPrg[2].GetRankPrefix(), PlayerSession.characterPrg[2].GetRankName());
		}
		else
		{
			Asajj.SetActiveRecursively(state: false);
			asajjInfo.visible = false;
		}
		if (PlayerSession.IsCharacterAvailable(3))
		{
			lockDooku.SetActiveRecursively(state: false);
			Dooku.SetActiveRecursively(state: true);
			dookuInfo.visible = true;
			dookuRank.text = PlayerSession.characterPrg[3].GetRankPrefix() + " " + PlayerSession.characterPrg[3].GetRankName();
			dookuFirstName.text = Characters.GetFirstName(3);
			dookuLastName.text = Characters.GetLastName(3);
			dookuProgress.characterNum = 3;
			if (GuiMainMenuManager.instance.characterJustWon == 3)
			{
				dookuProgress.setR2D2Progress(PlayerSession.characterPrg[3].r2d2Progress, hascharacterJustWon: true);
			}
			else
			{
				dookuProgress.setR2D2Progress(PlayerSession.characterPrg[3].r2d2Progress);
			}
			dookuRankIcon.setRankIcon(PlayerSession.characterPrg[3].GetRankPrefix(), PlayerSession.characterPrg[3].GetRankName());
		}
		else
		{
			lockDooku.SetActiveRecursively(state: true);
			Dooku.SetActiveRecursively(state: false);
			dookuInfo.visible = false;
		}
		hotspotsEnabled = true;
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

	private void showContents()
	{
		BroadcastMessage("goToColor", "Contents", SendMessageOptions.DontRequireReceiver);
	}

	private void hideContents()
	{
		BroadcastMessage("comeFromColor", "Contents", SendMessageOptions.DontRequireReceiver);
	}

	public void placeCharacterOnSelectionArea(int charNum)
	{
		switch (PlayerSession.selectedCharacter)
		{
		case 0:
			Obiwan.transform.position = characterTarget.transform.position;
			break;
		case 1:
			Anakin.transform.position = characterTarget.transform.position;
			break;
		case 2:
			Asajj.transform.position = characterTarget.transform.position;
			break;
		case 3:
			Dooku.transform.position = characterTarget.transform.position;
			break;
		}
	}

	private void selectCharacter(int charNum)
	{
		GuiTooltip.instance.hideTooltip();
		PlayerSession.selectedCharacter = charNum;
		placeCharacterOnSelectionArea(charNum);
		GuiMainMenuManager.instance.colorizeObjects();
		GuiMainMenuManager.instance.goToSection(9);
		GuiMainMenuManager.instance.selectedCaharcterOnce = true;
	}

	public void showLights()
	{
		Lights.SetActiveRecursively(state: true);
	}

	public void hideLights()
	{
		Lights.SetActiveRecursively(state: false);
	}

	public void deselectCharacter()
	{
		switch (PlayerSession.selectedCharacter)
		{
		case 0:
			Obiwan.transform.position = slotObiwanPosition;
			break;
		case 1:
			Anakin.transform.position = slotAnakinPosition;
			break;
		case 2:
			Asajj.transform.position = slotAsajjPosition;
			break;
		case 3:
			Dooku.transform.position = slotDookuPosition;
			break;
		}
		PlayerSession.selectedCharacter = -1;
	}
}
