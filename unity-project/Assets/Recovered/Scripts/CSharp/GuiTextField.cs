using UnityEngine;

public class GuiTextField : GuiObjectInteractive
{
	public bool Editable = true;

	public GUISkin GUISkin;

	public GUIStyle GUIStyle;

	public bool DropShadow;

	public Color DropShadowColor;

	public int DropShadowX;

	public int DropShadowY;

	public int MaxLength;

	public bool OnlyUppercase;

	public bool PasswordField;

	public string text;

	private string lockedText;

	private Color tempDropShadowColor;

	private Rect DropShadowRect;

	public GuiTextField()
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
		if (OnlyUppercase)
		{
			text = text.ToUpper();
		}
		if (DropShadow)
		{
			tempDropShadowColor = base.Parent.finalColor * DropShadowColor;
			GUI.color = tempDropShadowColor;
			QuestBitmapText.Label(DropShadowRect, text, style, GUISkin);
			GUI.color = finalColor;
		}
		if (MaxLength == 0)
		{
			if (!Editable)
			{
				if (!PasswordField)
				{
					QuestBitmapText.TextField(finalRect, text, 0, style, GUISkin);
				}
			}
			else if (!PasswordField)
			{
				text = QuestBitmapText.TextField(finalRect, text, 0, style, GUISkin);
			}
		}
		else if (!Editable)
		{
			if (!PasswordField)
			{
				QuestBitmapText.TextField(finalRect, text, MaxLength, style, GUISkin);
			}
		}
		else if (!PasswordField)
		{
			text = QuestBitmapText.TextField(finalRect, text, MaxLength, style, GUISkin);
		}
	}
}
