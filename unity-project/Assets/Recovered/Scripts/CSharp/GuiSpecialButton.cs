using UnityEngine;

[ExecuteInEditMode]
public class GuiSpecialButton : GuiObjectContainer
{
	private GuiLabel TextObject;

	private GuiTexture IconObject;

	public int marginX = 50;

	public bool resizeWhilePlaying;

	private AnimColorFromTo colorFromTo;

	private AnimSizeFromTo sizeFromTo;

	protected override void Start()
	{
		base.Start();
		TextObject = (GuiLabel)GetComponentInChildren(typeof(GuiLabel));
		IconObject = (GuiTexture)GetComponentInChildren(typeof(GuiTexture));
		colorFromTo = (AnimColorFromTo)base.gameObject.GetComponent(typeof(AnimColorFromTo));
		sizeFromTo = (AnimSizeFromTo)IconObject.gameObject.GetComponent(typeof(AnimSizeFromTo));
	}

	public override void GuiDraw()
	{
		base.GuiDraw();
		if (Application.isPlaying)
		{
			setWidths();
		}
	}

	private int getTextWidth()
	{
		GUIStyle gUIStyle = ((!(TextObject.GUISkin == null)) ? TextObject.GUISkin.GetStyle("Label") : TextObject.GUIStyle);
		return (int)QuestBitmapText.Size(gUIStyle, TextObject.GUISkin, TextObject.text).x;
	}

	private void setWidths()
	{
		TextObject.width = getTextWidth();
		width = getTextWidth() + marginX;
	}

	public void playOverAnim()
	{
		colorFromTo.goToColor(base.name);
		sizeFromTo.goToSize(IconObject.name);
	}

	public void playOutAnim()
	{
		colorFromTo.comeFromColor(base.name);
		sizeFromTo.comeFromSize(IconObject.name);
	}
}
