using UnityEngine;

public class GuiHorizontalSlider : GuiObject
{
	public GUISkin GUISkin;

	public GUIStyle GUISliderStyle;

	public GUIStyle GUIThumbStyle;

	public float minimumValue;

	public float maximumValue = 1f;

	public float currentValue;

	public override void GuiDraw()
	{
		base.GuiDraw();
		GUIStyle slider;
		GUIStyle thumb;
		if (GUISkin == null)
		{
			slider = GUISliderStyle;
			thumb = GUIThumbStyle;
		}
		else
		{
			slider = GUISkin.GetStyle("HorizontalSlider");
			thumb = GUISkin.GetStyle("HorizontalSliderThumb");
		}
		if (visible)
		{
			currentValue = GUI.HorizontalSlider(finalRect, currentValue, minimumValue, maximumValue, slider, thumb);
		}
	}
}
