using UnityEngine;

public class GuiTexture : GuiObject
{
	public Texture2D texture;

	protected virtual void Awake()
	{
		if (texture != null)
		{
			if (width == 0)
			{
				width = texture.width;
			}
			if (height == 0)
			{
				height = texture.height;
			}
		}
	}

	public override void GuiDraw()
	{
		base.GuiDraw();
		if (texture != null)
		{
			GUI.DrawTexture(finalRect, texture);
		}
	}
}
