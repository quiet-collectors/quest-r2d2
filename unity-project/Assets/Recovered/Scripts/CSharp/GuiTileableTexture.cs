using UnityEngine;

public class GuiTileableTexture : GuiTexture
{
	private Texture2D tileableTexture;

	protected override void Awake()
	{
		base.Awake();
		if (!(texture != null))
		{
			return;
		}
		tileableTexture = new Texture2D(width, height, TextureFormat.ARGB32, mipChain: false);
		float num = Mathf.Floor(width / texture.width);
		float num2 = Mathf.Floor(height / texture.height);
		float num3 = (float)width - num * (float)texture.width;
		float num4 = (float)height - num2 * (float)texture.height;
		Color[] pixels = texture.GetPixels(0, 0, texture.width, texture.height);
		Color[] pixels2 = texture.GetPixels(0, 0, (int)num3, texture.height);
		Color[] pixels3 = texture.GetPixels(0, 0, (int)num3, (int)num4);
		int num5 = 0;
		int num6 = 0;
		for (int i = 0; !((float)i >= num); i++)
		{
			num6 = 0;
			for (int j = 0; !((float)j >= num2); j++)
			{
				tileableTexture.SetPixels(num5, num6, texture.width, texture.height, pixels, 0);
				num6 += texture.height;
				if ((float)j == num2 - 1f && num4 > 0f)
				{
					tileableTexture.SetPixels(num5, num6, texture.width, (int)num4, pixels, 0);
				}
				if ((float)i == num - 1f && num3 > 0f)
				{
					tileableTexture.SetPixels(num5 + texture.width, num6 - texture.height, (int)num3, texture.height, pixels2, 0);
				}
				if ((float)i == num - 1f && (float)j == num2 - 1f && num3 > 0f && num4 > 0f)
				{
					tileableTexture.SetPixels(num5 + texture.width, num6, (int)num3, (int)num4, pixels3, 0);
				}
			}
			num5 += texture.width;
		}
		tileableTexture.Apply(updateMipmaps: false);
	}

	public override void GuiDraw()
	{
		base.GuiDraw();
		if (tileableTexture != null)
		{
			GUI.DrawTexture(finalRect, tileableTexture);
		}
	}
}
