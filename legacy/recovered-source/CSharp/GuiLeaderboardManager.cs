using System;
using UnityEngine;

public class GuiLeaderboardManager : MonoBehaviour
{
	public static GuiLeaderboardManager instance;

	public GuiDropDown LBDropDown;

	public GuiObject Loading;

	public GuiObject pageButtonsGO;

	public Color republicColor;

	public Color separatistColor;

	public Color yellowColor;

	private Color sideColor;

	private bool queryInProgress;

	private int page;

	private int pageLen;

	private GuiLabel[] PageButtons;

	private GuiLeaderboardScore[] Scores;

	public GuiLeaderboardManager()
	{
		ref Color reference = ref republicColor;
		reference = new Color(0.141f, 0.718f, 0.933f, 1f);
		republicColor = republicColor;
		ref Color reference2 = ref separatistColor;
		reference2 = new Color(1f, 0.146f, 0.146f, 1f);
		separatistColor = separatistColor;
		pageLen = 10;
		base._002Ector();
	}

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		LBDropDown.MouseEvent += LBDropDownHandle;
		Component[] componentsInChildren = base.gameObject.GetComponentsInChildren(typeof(GuiLeaderboardScore));
		Scores = new GuiLeaderboardScore[componentsInChildren.Length];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			int num = Convert.ToInt32(componentsInChildren[i].name.Substring(5)) - 1;
			Scores[num] = componentsInChildren[i] as GuiLeaderboardScore;
		}
		Component[] componentsInChildren2 = pageButtonsGO.GetComponentsInChildren(typeof(GuiLabel));
		PageButtons = new GuiLabel[componentsInChildren2.Length];
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			int num2 = Convert.ToInt32(componentsInChildren2[j].name.Substring(1)) - 1;
			PageButtons[num2] = componentsInChildren2[j] as GuiLabel;
			PageButtons[num2].MouseEvent += pageButtonHandle;
		}
	}

	public void reset()
	{
		loadLeaderboard(1);
		LBDropDown.setTitle(1);
		LBDropDown.closeMenu();
	}

	private void LBDropDownHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			if (LBDropDown.MouseEnabled && !queryInProgress)
			{
				LBDropDown.toogleOver();
			}
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			if (LBDropDown.MouseEnabled && !queryInProgress)
			{
				LBDropDown.toogleOut();
			}
			break;
		case MouseInteraction.MouseUp:
			if (!queryInProgress)
			{
				LBDropDown.toogleOut();
				if (LBDropDown.opened)
				{
					LBDropDown.closeMenu();
					scoresVisible(visible: true);
				}
				else
				{
					LBDropDown.openMenu();
					scoresVisible(visible: false);
				}
			}
			break;
		}
	}

	public static void loadLeaderboard(int id)
	{
		loadLeaderboard(id, 0);
	}

	public static void loadLeaderboard(int id, int page)
	{
		instance.scoresVisible(visible: false);
		instance.queryInProgress = true;
		instance.Loading.visible = true;
		instance.goToPage(page);
		switch (id)
		{
		case 1:
			LeaderBoard.QueryGeneralHighScore();
			break;
		case 2:
			LeaderBoard.QueryHighScoreByCharacter(0);
			break;
		case 3:
			LeaderBoard.QueryHighScoreByCharacter(1);
			break;
		case 4:
			LeaderBoard.QueryHighScoreByCharacter(2);
			break;
		case 5:
			LeaderBoard.QueryHighScoreByCharacter(3);
			break;
		case 6:
		case 7:
		case 8:
		case 9:
		case 10:
		case 11:
		case 12:
		case 13:
		case 14:
		case 15:
		case 16:
		case 17:
		case 18:
		case 19:
		case 20:
			LeaderBoard.QueryHighScoreByLevel(id - 5);
			break;
		}
	}

	private void Update()
	{
		if (!queryInProgress || !LeaderBoard.IsQueryDone())
		{
			return;
		}
		queryInProgress = false;
		Loading.visible = false;
		int num = 0;
		for (int i = page * pageLen; i < page * pageLen + pageLen; i++)
		{
			PlayerHighScore highScore = LeaderBoard.GetHighScore(i);
			Scores[num].position.text = highScore.position.ToString();
			Scores[num].username.text = highScore.username;
			Scores[num].score.text = highScore.score.ToString();
			if (highScore.position == 1)
			{
				Scores[num].position.color = Color.white;
				Scores[num].username.color = Color.white;
				Scores[num].score.color = Color.white;
			}
			else
			{
				Scores[num].position.color = Color.white;
				Scores[num].username.color = sideColor;
				Scores[num].score.color = sideColor;
			}
			num++;
		}
		scoresVisible(visible: true);
	}

	private void scoresVisible(bool visible)
	{
		for (int i = 0; i < Scores.Length; i++)
		{
			Scores[i].visible = visible;
		}
	}

	private void setTeamColor(Team team)
	{
		if (team == Team.SEPARATIST)
		{
			sideColor = separatistColor;
		}
		else
		{
			sideColor = republicColor;
		}
	}

	private void goToPage(int num)
	{
		page = num;
		for (int i = 0; i < PageButtons.Length; i++)
		{
			PageButtons[i].MouseEnabled = true;
			PageButtons[i].color = yellowColor;
		}
		PageButtons[num].MouseEnabled = false;
		PageButtons[num].color = sideColor;
	}

	private void pageButtonHandle(object sender, MouseEventArgs args)
	{
		GuiLabel guiLabel = (GuiLabel)sender;
		int num = Convert.ToInt32(guiLabel.name.Substring(1)) - 1;
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			if (PageButtons[num].MouseEnabled)
			{
				PageButtons[num].color = Color.white;
			}
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			if (PageButtons[num].MouseEnabled)
			{
				PageButtons[num].color = yellowColor;
			}
			break;
		case MouseInteraction.MouseUp:
			queryInProgress = true;
			instance.goToPage(num);
			if (LBDropDown.opened)
			{
				LBDropDown.closeMenu();
			}
			break;
		}
	}
}
