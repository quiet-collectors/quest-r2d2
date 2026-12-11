using UnityEngine;

[ExecuteInEditMode]
public class GuiLevelTip : GuiObjectContainer
{
	public GuiLabel TextObject;

	public GuiBox BgObject;

	private int xOffset = 32;

	protected override void Start()
	{
		base.Start();
		if (TextObject != null)
		{
			setText(TextObject.text);
		}
	}

	private int getTextWidth()
	{
		GUIStyle gUIStyle = ((!(TextObject.GUISkin == null)) ? TextObject.GUISkin.GetStyle("Label") : TextObject.GUIStyle);
		return (int)QuestBitmapText.Size(gUIStyle, TextObject.GUISkin, TextObject.text).x;
	}

	private void setWidth()
	{
		width = getTextWidth() + xOffset;
	}

	public void setText(string text)
	{
		TextObject.text = text;
		setWidth();
	}
}
