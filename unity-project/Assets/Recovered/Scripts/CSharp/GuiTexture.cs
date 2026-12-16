using UnityEngine;

public class GuiTexture : GuiObject
{
	public Texture2D texture;

	private bool sizeInitialized;

	protected virtual void Awake()
	{
		EnsureInitialSize();
	}

	// Either component can wake first. A zero applied by the size animation
	// is an intentional scale, no longer a request for the texture dimensions.
	internal void EnsureInitialSize()
	{
		if (sizeInitialized || texture == null) return;
		sizeInitialized = true;
		if (width == 0) width = texture.width;
		if (height == 0) height = texture.height;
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
