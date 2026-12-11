using UnityEngine;

public class GuiMenuSelection : GuiObjectContainer
{
	private AnimColorFromTo animColor;

	private void Awake()
	{
		animColor = (AnimColorFromTo)base.gameObject.GetComponent(typeof(AnimColorFromTo));
		visible = false;
	}

	public void Show(object sender, int num)
	{
		Show();
	}

	public void Show()
	{
		colorizeGUI();
		visible = true;
		animColor.goToColor(animColor.name);
		Invoke("OnShown", animColor.animDurationTo);
	}

	public void Hide()
	{
		animColor.comeFromColor(animColor.name);
		Invoke("OnHidden", animColor.animDurationFrom);
	}

	private void OnShown()
	{
	}

	private void colorizeGUI()
	{
		BroadcastMessage("setTeamColor", PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter), SendMessageOptions.DontRequireReceiver);
	}

	private void OnHidden()
	{
		visible = false;
	}
}
