using UnityEngine;

public class GuiProfileManager : MonoBehaviour
{
	public const int STATS = 0;

	public const int LEADERBOARD = 1;

	public static GuiProfileManager instance;

	public AnimColorFromTo contentsAnim;

	public AnimColorFromTo backgroundAnim;

	public Color republicColor;

	public Color separatistColor;

	private Color selectedColor;

	public AnimPositionFromTo arrowAnim;

	public GuiObject StatsButton;

	public GuiObject LeaderboardButton;

	public Color overColor;

	public Color defaultColor;

	public GuiSpecialButton BackButton;

	public GuiObject StatsSection;

	public GuiObject LeaderboardSection;

	public GuiLabel UserName;

	public GuiLabel TotalScore;

	public GuiLabel GoldAchieves;

	public GuiLabel SilverAchieves;

	public GuiLabel BronceAchieves;

	public GuiObject GameProgressBar;

	private int minProgressWidth;

	private int maxProgressWidth;

	private int activeSection;

	private GuiObject obj;

	public GuiProfileManager()
	{
		ref Color reference = ref republicColor;
		reference = new Color(0.141f, 0.718f, 0.933f, 1f);
		republicColor = republicColor;
		ref Color reference2 = ref separatistColor;
		reference2 = new Color(1f, 0.146f, 0.146f, 1f);
		separatistColor = separatistColor;
		minProgressWidth = 12;
		maxProgressWidth = 250;
		base._002Ector();
	}

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		obj = (GuiObject)base.gameObject.GetComponent(typeof(GuiObject));
		obj.visible = false;
		StatsButton.MouseEvent += StatsButtonHandle;
		LeaderboardButton.MouseEvent += LeaderboardButtonHandle;
		BackButton.MouseEvent += BackButtonHandle;
	}

	private void StatsButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			if (StatsButton.MouseEnabled)
			{
				StatsButton.color = overColor;
			}
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			if (StatsButton.MouseEnabled)
			{
				StatsButton.color = defaultColor;
			}
			break;
		case MouseInteraction.MouseUp:
			swapSection(0);
			arrowAnim.comeFromPosition(arrowAnim.name);
			break;
		}
	}

	private void LeaderboardButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			if (LeaderboardButton.MouseEnabled)
			{
				LeaderboardButton.color = overColor;
			}
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			if (LeaderboardButton.MouseEnabled)
			{
				LeaderboardButton.color = defaultColor;
			}
			break;
		case MouseInteraction.MouseUp:
			GuiLeaderboardManager.instance.reset();
			swapSection(1);
			arrowAnim.goToPosition(arrowAnim.name);
			break;
		}
	}

	private void BackButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			BackButton.playOverAnim();
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			BackButton.playOutAnim();
			break;
		case MouseInteraction.MouseUp:
			CancelInvoke();
			BackButton.MouseEnabled = false;
			GuiMainMenuManager.instance.goToSection(4);
			break;
		}
	}

	private void reset()
	{
		colorizeGui();
		activeSection = 0;
		StatsButton.MouseEnabled = false;
		StatsButton.color = selectedColor;
		StatsSection.visible = true;
		setGameProgress(PlayerSession.GetTotalProgress());
		UserName.text = LegoBackEnd.username.ToUpper();
		TotalScore.text = PlayerSession.GetTotalScore().ToString();
		GoldAchieves.text = PlayerSession.GetGoldAchievements().ToString();
		SilverAchieves.text = PlayerSession.GetSilverAchievements().ToString();
		BronceAchieves.text = PlayerSession.GetBronzeAchievements().ToString();
		LeaderboardButton.MouseEnabled = true;
		LeaderboardButton.color = defaultColor;
		LeaderboardSection.visible = false;
		StatsSection.BroadcastMessage("setColor", StatsSection.name, SendMessageOptions.DontRequireReceiver);
	}

	public void Show(object sender, int num)
	{
		Show();
	}

	public void Show()
	{
		obj.visible = true;
		reset();
		showBackground();
	}

	public void Hide()
	{
		contentsAnim.comeFromColor(contentsAnim.name);
		Invoke("hideBackGround", 0.5f);
	}

	private void swapSection(int section)
	{
		GuiObject guiObject;
		GuiObject guiObject2;
		if (section == 0 || section != 1)
		{
			guiObject = StatsSection;
			guiObject2 = StatsButton;
		}
		else
		{
			guiObject = LeaderboardSection;
			guiObject2 = LeaderboardButton;
		}
		int num = activeSection;
		GuiObject guiObject3;
		GuiObject guiObject4;
		if (num == 0 || num != 1)
		{
			guiObject3 = StatsSection;
			guiObject4 = StatsButton;
		}
		else
		{
			guiObject3 = LeaderboardSection;
			guiObject4 = LeaderboardButton;
		}
		hideSection(guiObject3);
		guiObject4.MouseEnabled = true;
		guiObject4.color = defaultColor;
		showSection(guiObject);
		guiObject2.MouseEnabled = false;
		guiObject2.color = selectedColor;
		activeSection = section;
	}

	private void showSection(GuiObject obj)
	{
		BroadcastMessage("goToColor", obj.name, SendMessageOptions.DontRequireReceiver);
		obj.visible = true;
	}

	private void hideSection(GuiObject obj)
	{
		obj.visible = false;
	}

	private void hideBackGround()
	{
		backgroundAnim.comeFromColor(backgroundAnim.name);
		Invoke("OnHidden", 0.5f);
	}

	private void OnHidden()
	{
		obj.visible = false;
	}

	private void showBackground()
	{
		backgroundAnim.goToColor(backgroundAnim.name);
		Invoke("showContents", 0.5f);
	}

	private void showContents()
	{
		BackButton.MouseEnabled = true;
		contentsAnim.goToColor(contentsAnim.name);
	}

	private void setTeamColor(Team team)
	{
		if (team == Team.SEPARATIST)
		{
			selectedColor = separatistColor;
		}
		else
		{
			selectedColor = republicColor;
		}
	}

	private void colorizeGui()
	{
		BroadcastMessage("setTeamColor", PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter), SendMessageOptions.DontRequireReceiver);
	}

	private void setGameProgress(float value)
	{
		float num = minProgressWidth + (int)Mathf.Round(value * (float)(maxProgressWidth - minProgressWidth));
		GameProgressBar.width = (int)num;
	}
}
