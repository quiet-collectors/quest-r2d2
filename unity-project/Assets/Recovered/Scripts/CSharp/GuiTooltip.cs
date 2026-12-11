using UnityEngine;

[ExecuteInEditMode]
public class GuiTooltip : GuiObjectContainer
{
	public static GuiTooltip instance;

	private GuiLabel TextObject;

	private int xOffset = 40;

	private bool rightFromCursor = true;

	protected override void Start()
	{
		base.Start();
		visible = false;
		instance = this;
		TextObject = (GuiLabel)GetComponentInChildren(typeof(GuiLabel));
	}

	public override void GuiDraw()
	{
		base.GuiDraw();
		if (rightFromCursor)
		{
			if (Input.mousePosition.x + (float)xOffset + (float)width < (float)Screen.width)
			{
				x = (int)Input.mousePosition.x + xOffset;
			}
			else
			{
				x = (int)Input.mousePosition.x - xOffset - width;
			}
		}
		else if (Input.mousePosition.x - (float)xOffset - (float)width > 0f)
		{
			x = (int)Input.mousePosition.x - xOffset - width;
		}
		else
		{
			x = (int)Input.mousePosition.x + xOffset;
		}
		y = (int)((float)Screen.height - Input.mousePosition.y + Input.mousePosition.y * (float)height / (float)Screen.height - (float)height);
	}

	private int getTextHeight()
	{
		GUIStyle gUIStyle = ((!(TextObject.GUISkin == null)) ? TextObject.GUISkin.GetStyle("Label") : TextObject.GUIStyle);
		Vector2 vector = QuestBitmapText.Size(gUIStyle, TextObject.GUISkin, TextObject.text);
		int num = (int)Mathf.Ceil(vector.x / TextObject.finalRect.width);
		return (int)((float)num * vector.y);
	}

	private void setHeight()
	{
		height = getTextHeight();
	}

	public void showTooltip()
	{
		visible = true;
	}

	public void showTooltip(string text)
	{
		showTooltip(text, rightFromCursor: true);
	}

	public void showTooltip(string text, bool rightFromCursor)
	{
		this.rightFromCursor = rightFromCursor;
		setText(text);
		showTooltip();
	}

	public void hideTooltip()
	{
		visible = false;
	}

	public void setText(string text)
	{
		TextObject.text = text;
		setHeight();
	}
}
