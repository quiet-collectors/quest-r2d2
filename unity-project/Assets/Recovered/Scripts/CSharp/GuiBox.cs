using UnityEngine;

public class GuiBox : GuiObject
{
	public GUISkin GUISkin;

	public GUIStyle GUIStyle;

	public string text;

	public override void GuiDraw()
	{
		base.GuiDraw();
		GUIStyle style = ((!(GUISkin == null)) ? GUISkin.GetStyle("Box") : GUIStyle);
		if (visible)
		{
			GUI.Box(finalRect, text, style);
		}
	}
}
