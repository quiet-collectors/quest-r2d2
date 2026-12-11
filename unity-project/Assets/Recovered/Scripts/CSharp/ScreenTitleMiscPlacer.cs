using UnityEngine;

public class ScreenTitleMiscPlacer : MonoBehaviour
{
	public int parentMarginX = 40;

	private GuiLabel obj;

	private void Awake()
	{
		obj = (GuiLabel)base.gameObject.GetComponent("GuiLabel");
	}

	private void placeTitleMisc()
	{
		if (obj.Parent != null)
		{
			GUIStyle gUIStyle = ((!(obj.GUISkin == null)) ? obj.GUISkin.GetStyle("Label") : obj.GUIStyle);
			Vector2 vector = QuestBitmapText.Size(gUIStyle, obj.GUISkin, obj.text);
			obj.Parent.width = (int)vector.x + parentMarginX;
		}
	}

	private void OnGUI()
	{
		placeTitleMisc();
	}
}
