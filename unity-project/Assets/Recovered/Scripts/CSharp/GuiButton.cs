using UnityEngine;

public class GuiButton : GuiObject
{
	public GUISkin GUISkin;

	public GUIStyle GUIStyle;

	public string text;

	public override void GuiDraw()
	{
		base.GuiDraw();
		GUIStyle style = ((!(GUISkin == null)) ? GUISkin.GetStyle("Button") : GUIStyle);
		if (visible)
		{
			GUI.Button(finalRect, text, style);
		}
	}
}
