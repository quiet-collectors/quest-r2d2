using UnityEngine;

public class GuiHudManager : MonoBehaviour
{
	private const int ITEMS_HIDDEN = 0;

	private const int ITEMS_SHOWING = 1;

	private const int ITEMS_HIDDING = 2;

	private const int ITEMS_SHOWN = 3;

	public float itemsShownDuration = 4f;

	public Texture2D anakinIconTexture;

	public Texture2D asajjIconTexture;

	public Texture2D obiwanIconTexture;

	public Texture2D dookuIconTexture;

	public GuiTexture avatarIcon;

	public GuiHudEnergyBar energyBar;

	public AnimItemsColor animItemsColor;

	public AnimItemsPosition animItemsPosition;

	public AnimItemsIconColor animItemsIconColor;

	public AnimLivesColor animLivesColor;

	public AnimLivesShake animLivesShake;

	public AnimTopHudPosition animTopHudPosition;

	public AnimAvatarSize animAvatarSize;

	public AnimAvatarShake animAvatarShake;

	public AnimPositionFromTo animTimePosition;

	private GuiLabel ItemsCounter;

	private GuiLabel LivesCounter;

	private int itemsState;

	public GuiLabel timerCounter;

	private void Start()
	{
		switch (PlayerSession.selectedCharacter)
		{
		default:
			avatarIcon.texture = anakinIconTexture;
			break;
		case 0:
			avatarIcon.texture = obiwanIconTexture;
			break;
		case 2:
			avatarIcon.texture = asajjIconTexture;
			break;
		case 3:
			avatarIcon.texture = dookuIconTexture;
			break;
		}
		ItemsCounter = (GuiLabel)GameObject.Find("ItemsCounter").GetComponent("GuiLabel");
		LivesCounter = (GuiLabel)GameObject.Find("LivesCounter").GetComponent("GuiLabel");
		if (Options.instance == null)
		{
			Debug.Log("Cannot find Options instance at GuiHudManager");
			return;
		}
		Options.instance.GamePaused += hideInGameTime;
		Options.instance.GameResumed += showInGameTime;
	}

	public void Update()
	{
		timerCounter.text = ScoreManager.GetTimer();
	}

	public void showInGameTime(object sender)
	{
		GuiGroup guiGroup = timerCounter.gameObject.transform.parent.GetComponent(typeof(GuiGroup)) as GuiGroup;
		guiGroup.visible = true;
	}

	public void hideInGameTime(object sender)
	{
		GuiGroup guiGroup = timerCounter.gameObject.transform.parent.GetComponent(typeof(GuiGroup)) as GuiGroup;
		guiGroup.visible = false;
	}

	public void hudInit(int Lives, int Energy, int Score)
	{
		itemsState = 0;
		ItemsCounter.text = intToScore(Score);
		LivesCounter.text = Lives.ToString();
		energyBar.setEnergyUpgrade(PlayerSession.characterPrg[PlayerSession.selectedCharacter].lifeEnergyUpgrades);
		energyBar.animEnergyBarSize.energySet(Energy);
		animItemsPosition.ItemsHidden();
	}

	public void showHud()
	{
		base.gameObject.active = true;
		animTopHudPosition.TopHudShow();
	}

	public void hideHud()
	{
		animTopHudPosition.TopHudHide();
	}

	public void showItems()
	{
		animItemsPosition.ItemsShow();
	}

	public void hideItems()
	{
		animItemsPosition.ItemsHide();
	}

	public void showItemsNow()
	{
		animItemsPosition.ItemsShown();
	}

	public void hideItemsNow()
	{
		animItemsPosition.ItemsHidden();
	}

	public void shakeAvatar()
	{
		animAvatarShake.avatarShake();
	}

	public void showTime()
	{
		animTimePosition.goToPosition(animTimePosition.name);
		Invoke("hideTime", 4f);
	}

	public void hideTime()
	{
		animTimePosition.comeFromPosition(animTimePosition.name);
	}

	public void looseLife(int value)
	{
		string text = value.ToString();
		LivesCounter.text = text;
		animLivesColor.lifeLostGlow();
		animLivesShake.livesShake();
		shakeAvatar();
	}

	public void winLife(int value)
	{
		string text = value.ToString();
		LivesCounter.text = text;
		animLivesColor.lifeWonGlow();
		animLivesShake.livesShake();
		animAvatarSize.avatarEnlarge();
	}

	public void itemPickUp(int value)
	{
		CancelInvoke("hideItems");
		switch (itemsState)
		{
		case 0:
		case 2:
			showItems();
			Invoke("hideItems", itemsShownDuration);
			break;
		case 1:
		case 3:
			Invoke("hideItems", itemsShownDuration);
			break;
		}
		if (ItemsCounter != null)
		{
			ItemsCounter.text = intToScore(value);
		}
		animItemsColor.itemGainGlow();
		animItemsIconColor.itemGainGlow();
	}

	public void energyTo(int value)
	{
		energyBar.animEnergyBarSize.energyResizeTo(value);
	}

	public void startEnergyGain()
	{
		energyBar.animEnergyColor.startEnergyGainGlow();
	}

	public void stopEnergyGain()
	{
		energyBar.animEnergyColor.stopEnergyGainGlow();
	}

	private string intToScore(int value)
	{
		string text = "";
		string text2 = value.ToString();
		int length = text2.Length;
		if (length < 4)
		{
			for (int i = 0; i < 4 - length; i++)
			{
				text += "0";
			}
			text2 = text + text2;
		}
		return text2;
	}
}
