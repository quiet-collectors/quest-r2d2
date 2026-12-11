using UnityEngine;

public class GuiPopup : MonoBehaviour
{
	public GuiSpecialButton okButton;

	private GuiObject obj;

	private void Start()
	{
		obj = (GuiObject)base.gameObject.GetComponent(typeof(GuiObject));
		obj.visible = false;
		okButton.MouseEnabled = false;
		okButton.MouseEvent += okButtonHandle;
		Invoke("colorizeGUI", 0f);
		Invoke("showPopup", 0f);
	}

	private void colorizeGUI()
	{
		GameObject gameObject = GameObject.Find("SceneMaster");
		SceneMasterFG sceneMasterFG = gameObject.GetComponent(typeof(SceneMasterFG)) as SceneMasterFG;
		BroadcastMessage("setTeamColor", sceneMasterFG.playOnSide);
		BroadcastMessage("resetFromColor", SendMessageOptions.DontRequireReceiver);
	}

	private void okButtonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			okButton.playOverAnim();
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			okButton.playOutAnim();
			break;
		case MouseInteraction.MouseUp:
			okButton.MouseEnabled = false;
			hidePopup();
			break;
		}
	}

	private void showPopup()
	{
		obj.visible = true;
		BroadcastMessage("goToSize", base.name);
		Invoke("showShadow", 0.15f);
		Invoke("showContent", 0.5f);
	}

	private void showShadow()
	{
		BroadcastMessage("goToColor", "BackShadow");
	}

	private void showContent()
	{
		okButton.MouseEnabled = true;
		BroadcastMessage("goToColor", "Contents");
	}

	private void hidePopup()
	{
		BroadcastMessage("comeFromColor", "Contents");
		Invoke("hidePanel", 0.2f);
	}

	private void hidePanel()
	{
		BroadcastMessage("comeFromColor", "BackShadow");
		BroadcastMessage("comeFromSize", base.name);
		Invoke("onPopupGone", 0.35f);
	}

	private void onPopupGone()
	{
		obj.visible = false;
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		if (gameObject != null)
		{
			PlayerStateMaster playerStateMaster = gameObject.GetComponent(typeof(PlayerStateMaster)) as PlayerStateMaster;
			playerStateMaster.DoTaunt();
		}
		Object.Destroy(base.gameObject);
	}
}
