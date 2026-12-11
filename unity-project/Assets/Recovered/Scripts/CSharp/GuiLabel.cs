using UnityEngine;

public class GuiLabel : GuiObject
{
	public GUISkin GUISkin;

	public GUIStyle GUIStyle;

	public bool DropShadow;

	public Color DropShadowColor;

	public int DropShadowX;

	public int DropShadowY;

	public string text;

	public Texture2D texture;

	private Color tempDropShadowColor;

	private Rect DropShadowRect;

	public GuiLabel()
	{
		ref Color dropShadowColor = ref DropShadowColor;
		dropShadowColor = new Color(0f, 0f, 0f, 0.5f);
		DropShadowColor = DropShadowColor;
		DropShadowRect = default(Rect);
		DropShadowRect = DropShadowRect;
	}

	public override void GuiDraw()
	{
		base.GuiDraw();
		DropShadowRect.x = finalRect.x + (float)DropShadowX;
		DropShadowRect.y = finalRect.y + (float)DropShadowY;
		DropShadowRect.width = finalRect.width;
		DropShadowRect.height = finalRect.height;
		GUI.skin = GUISkin;
		GUIStyle style = ((!(GUISkin == null)) ? GUISkin.GetStyle("Label") : GUIStyle);
		if (texture != null)
		{
			GUI.Label(finalRect, texture, style);
			return;
		}
		if (DropShadow)
		{
			tempDropShadowColor = base.Parent.finalColor * DropShadowColor;
			GUI.color = tempDropShadowColor;
			QuestBitmapText.Label(DropShadowRect, text, style, GUISkin);
			GUI.color = finalColor;
		}
		QuestBitmapText.Label(finalRect, text, style, GUISkin);
	}
}
