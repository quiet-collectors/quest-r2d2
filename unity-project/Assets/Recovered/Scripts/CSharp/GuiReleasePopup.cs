using UnityEngine;

public class GuiReleasePopup : GuiObjectContainer
{
	public static GuiReleasePopup instance;

	public GuiObject bt1;

	public AnimSizeFromTo animSize;

	public AnimColorFromTo animBlackColor;

	public AnimColorFromTo animShadowColor;

	public AnimColorFromTo animContentColor;

	public Color defaultColor;

	public Color overColor = Color.white;

	private GuiObject obj;

	private void Awake()
	{
		instance = this;
		GuiObject guiObject = (GuiObject)base.gameObject.GetComponent(typeof(GuiObject));
		guiObject.visible = true;
		obj = (GuiObject)animSize.gameObject.GetComponent(typeof(GuiObject));
		obj.visible = false;
		bt1.MouseEnabled = false;
		bt1.MouseEvent += b1Handler;
	}

	private void colorizeGUI()
	{
		if (PlayerSession.selectedCharacter != -1)
		{
			BroadcastMessage("setTeamColor", PlayerSession.characterPrg[PlayerSession.selectedCharacter].GetTeam(), SendMessageOptions.DontRequireReceiver);
		}
	}

	public void showPopup()
	{
		bt1.MouseEnabled = true;
		colorizeGUI();
		obj.visible = true;
		animSize.goToSize(animSize.name);
		animBlackColor.goToColor(animBlackColor.name);
		Invoke("showShadow", 0.15f);
		Invoke("showContent", 0.5f);
	}

	public bool IsErrorPopupVisible()
	{
		return obj.visible;
	}

	private void showShadow()
	{
		animShadowColor.goToColor(animShadowColor.name);
	}

	private void showContent()
	{
		animContentColor.goToColor(animContentColor.name);
	}

	public void hidePopup()
	{
		animContentColor.comeFromColor(animContentColor.name);
		Invoke("hidePanel", 0.2f);
	}

	private void hidePanel()
	{
		animShadowColor.comeFromColor(animShadowColor.name);
		animSize.comeFromSize(animSize.name);
		Invoke("onPopupGone", 0.35f);
	}

	private void onPopupGone()
	{
		obj.visible = false;
		GuiTexture guiTexture = animBlackColor.GetComponent(typeof(GuiTexture)) as GuiTexture;
		guiTexture.visible = false;
	}

	private void b1Handler(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			bt1.color = overColor;
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			bt1.color = defaultColor;
			break;
		case MouseInteraction.MouseUp:
			GuiResultsWinManager.instance.hideScreen();
			break;
		}
	}
}
