using UnityEngine;

public class GuiTileableTexture : GuiTexture
{
	private Texture2D tileableTexture;

	protected override void Awake()
	{
		base.Awake();
		if (!Application.isPlaying || texture == null || width <= 0 || height <= 0) return;
		Color32[] tile = texture.GetPixels32();
		Color32[] pixels = new Color32[width * height];
		for (int y = 0; y < height; y++)
		{
			int sourceRow = (y % texture.height) * texture.width;
			for (int x = 0; x < width; x += texture.width)
			{
				int count = Mathf.Min(texture.width, width - x);
				System.Array.Copy(tile, sourceRow, pixels, y * width + x, count);
			}
		}
		tileableTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
		tileableTexture.SetPixels32(pixels);
		tileableTexture.Apply(false, true);
	}

	private void OnDestroy()
	{
		if (tileableTexture) Destroy(tileableTexture);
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
