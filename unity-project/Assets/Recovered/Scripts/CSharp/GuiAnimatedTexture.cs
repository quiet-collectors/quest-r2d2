using System;
using UnityEngine;

public class GuiAnimatedTexture : GuiTexture
{
	public enum playModes
	{
		PlayOnce,
		Loop,
		Bounce,
		LoopBounce,
		RandomFrames
	}

	public string animatedTexturePath = "";

	public playModes playMode;

	public float FPS = 30f;

	public bool playOnStart = true;

	private bool playingForward = true;

	private int currentTextureNum;

	private UnityEngine.Object[] textures;

	private Texture2D replacingTexture;

	private Texture2D originalTexture;

	private int playIntervalId;

	protected override void Start()
	{
		base.Start();
		originalTexture = texture;
		if (animatedTexturePath == "")
		{
			MonoBehaviour.print("Texture Path missing in AnimatedTexture ID: " + base.name);
			return;
		}
		textures = Resources.LoadAll(animatedTexturePath, typeof(Texture2D));
		if (playOnStart && Application.isPlaying)
		{
			Play();
		}
	}

	public void Play()
	{
		currentTextureNum = 0;
		float timeSegs = 1f / FPS;
		playIntervalId = Interval.SetInterval(timeSegs, swapTexture, loop: true);
	}

	private void swapTexture(object source, EventArgs e)
	{
		if (textures == null || currentTextureNum >= textures.Length)
		{
			return;
		}
		replacingTexture = (Texture2D)textures[currentTextureNum];
		texture = replacingTexture;
		switch (playMode)
		{
		case playModes.PlayOnce:
			currentTextureNum++;
			if (currentTextureNum == textures.Length)
			{
				texture = originalTexture;
				Interval.ClearInterval(playIntervalId);
			}
			break;
		case playModes.Loop:
			currentTextureNum++;
			if (currentTextureNum == textures.Length)
			{
				currentTextureNum = 0;
			}
			break;
		case playModes.Bounce:
			if (playingForward)
			{
				currentTextureNum++;
				if (currentTextureNum == textures.Length)
				{
					currentTextureNum--;
					playingForward = false;
				}
			}
			else
			{
				currentTextureNum--;
				if (currentTextureNum < 0)
				{
					texture = originalTexture;
					Interval.ClearInterval(playIntervalId);
				}
			}
			break;
		case playModes.LoopBounce:
			if (playingForward)
			{
				currentTextureNum++;
				if (currentTextureNum == textures.Length)
				{
					currentTextureNum--;
					playingForward = false;
				}
			}
			else
			{
				currentTextureNum--;
				if (currentTextureNum < 0)
				{
					currentTextureNum++;
					playingForward = true;
				}
			}
			break;
		case playModes.RandomFrames:
			currentTextureNum = randomRangeExcept(0, textures.Length, currentTextureNum);
			break;
		}
	}

	private int randomRangeExcept(int min, int max, int exc)
	{
		int num;
		for (num = (int)Mathf.Floor(UnityEngine.Random.Range(min, max)); num == exc; num = (int)Mathf.Floor(UnityEngine.Random.Range(min, max)))
		{
		}
		return num;
	}
}
