using System;
using UnityEngine;

public class GuiDropDown : GuiObjectContainer
{
	public GuiLabel Title;

	public GuiTexture IconObj;

	public GuiBox BgObj;

	public GuiObject OptionsObj;

	public Color overColor;

	public Color defaultColor;

	private int defaultHeight = 22;

	private int extendedHeight = 320;

	public bool opened;

	private int currentOption = 1;

	private GuiLabel[] OptionButtons;

	protected override void Start()
	{
		if (!Application.isPlaying) return;
		base.Start();
		Component[] componentsInChildren = OptionsObj.GetComponentsInChildren(typeof(GuiLabel));
		OptionButtons = new GuiLabel[componentsInChildren.Length + 1];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			int num = Convert.ToInt32(componentsInChildren[i].name.Substring(6));
			OptionButtons[num] = componentsInChildren[i] as GuiLabel;
		}
		for (int j = 1; j < componentsInChildren.Length + 1; j++)
		{
			OptionButtons[j].MouseEvent += OptionsEvent;
			switch (j)
			{
			case 1:
				OptionButtons[j].text = Strings.Get(StringConsts.LB_OPTION1);
				break;
			case 2:
				if (PlayerSession.IsCharacterAvailable(0))
				{
					OptionButtons[j].text = Strings.Get(StringConsts.LB_OPTION2);
				}
				else
				{
					OptionButtons[j].text = Strings.Get(StringConsts.SECRET_LIGHT_CHAR);
				}
				break;
			case 3:
				OptionButtons[j].text = Strings.Get(StringConsts.LB_OPTION3);
				break;
			case 4:
				OptionButtons[j].text = Strings.Get(StringConsts.LB_OPTION4);
				break;
			case 5:
				if (PlayerSession.IsCharacterAvailable(3))
				{
					OptionButtons[j].text = Strings.Get(StringConsts.LB_OPTION5);
				}
				else
				{
					OptionButtons[j].text = Strings.Get(StringConsts.SECRET_DARK_CHAR);
				}
				break;
			case 6:
				OptionButtons[j].text = Strings.Get(StringConsts.LB_OPTION6);
				break;
			case 7:
				OptionButtons[j].text = Strings.Get(StringConsts.LB_OPTION7);
				break;
			case 8:
				OptionButtons[j].text = Strings.Get(StringConsts.LB_OPTION8);
				break;
			case 9:
				OptionButtons[j].text = Strings.Get(StringConsts.LB_OPTION9);
				break;
			case 10:
				OptionButtons[j].text = Strings.Get(StringConsts.LB_OPTION10);
				break;
			case 11:
				OptionButtons[j].text = Strings.Get(StringConsts.LB_OPTION11);
				break;
			case 12:
				OptionButtons[j].text = Strings.Get(StringConsts.LB_OPTION12);
				break;
			case 13:
				OptionButtons[j].text = Strings.Get(StringConsts.LB_OPTION13);
				break;
			case 14:
				OptionButtons[j].text = Strings.Get(StringConsts.LB_OPTION14);
				break;
			case 15:
				OptionButtons[j].text = Strings.Get(StringConsts.LB_OPTION15);
				break;
			case 16:
				OptionButtons[j].text = Strings.Get(StringConsts.LB_OPTION16);
				break;
			case 17:
				OptionButtons[j].text = Strings.Get(StringConsts.LB_OPTION17);
				break;
			case 18:
				OptionButtons[j].text = Strings.Get(StringConsts.LB_OPTION18);
				break;
			case 19:
				OptionButtons[j].text = Strings.Get(StringConsts.LB_OPTION19);
				break;
			case 20:
				OptionButtons[j].text = Strings.Get(StringConsts.LB_OPTION20);
				break;
			}
		}
		reset();
	}

	private void reset()
	{
		currentOption = 1;
		setTitle(currentOption);
		toogleOut();
		closeMenu();
	}

	public void setTitle(int num)
	{
		Title.text = OptionButtons[num].text;
	}

	public void toogleOver()
	{
		BgObj.color = overColor;
		IconObj.color = overColor;
		Title.color = overColor;
	}

	public void toogleOut()
	{
		BgObj.color = defaultColor;
		IconObj.color = defaultColor;
		Title.color = defaultColor;
	}

	public void openMenu()
	{
		opened = true;
		BgObj.height = extendedHeight;
		OptionsObj.visible = true;
	}

	public void closeMenu()
	{
		opened = false;
		BgObj.height = defaultHeight;
		OptionsObj.visible = false;
	}

	private void OptionsEvent(object sender, MouseEventArgs args)
	{
		GuiLabel guiLabel = (GuiLabel)sender;
		int num = Convert.ToInt32(guiLabel.name.Substring(6));
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			OptionButtons[num].color = overColor;
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			OptionButtons[num].color = defaultColor;
			break;
		case MouseInteraction.MouseUp:
			OptionButtons[num].color = defaultColor;
			setTitle(num);
			closeMenu();
			GuiLeaderboardManager.loadLeaderboard(num);
			break;
		}
	}
}
