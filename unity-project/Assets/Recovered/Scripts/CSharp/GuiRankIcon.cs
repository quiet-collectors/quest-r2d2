using UnityEngine;

public class GuiRankIcon : GuiObjectContainer
{
	public GuiTexture Icon;

	public GuiTexture LeftLaurel;

	public GuiTexture RightLaurel;

	public Texture2D Initiate;

	public Texture2D Warrior;

	public Texture2D Guardian;

	public Texture2D Sentinel;

	public Texture2D Knight;

	public Texture2D Champion;

	public Texture2D Master;

	public Texture2D Grand;

	public Texture2D High;

	public Texture2D Lord;

	protected override void Start()
	{
		base.Start();
	}

	public void setRankIcon(string Prefix, string Rank)
	{
		if (Rank == Strings.Get(StringConsts.INITIATE))
		{
			Icon.texture = Initiate;
		}
		if (Rank == Strings.Get(StringConsts.WARRIOR))
		{
			Icon.texture = Warrior;
		}
		if (Rank == Strings.Get(StringConsts.GUARDIAN))
		{
			Icon.texture = Guardian;
		}
		if (Rank == Strings.Get(StringConsts.SENTINEL))
		{
			Icon.texture = Sentinel;
		}
		if (Rank == Strings.Get(StringConsts.KNIGHT))
		{
			Icon.texture = Knight;
		}
		if (Rank == Strings.Get(StringConsts.CHAMPION))
		{
			Icon.texture = Champion;
		}
		if (Rank == Strings.Get(StringConsts.MASTER))
		{
			Icon.texture = Master;
		}
		if (Prefix == Strings.Get(StringConsts.GRAND))
		{
			Texture2D grand = Grand;
			RightLaurel.texture = grand;
			LeftLaurel.texture = grand;
		}
		if (Prefix == Strings.Get(StringConsts.HIGH))
		{
			Texture2D grand = High;
			RightLaurel.texture = grand;
			LeftLaurel.texture = grand;
		}
		if (Prefix == Strings.Get(StringConsts.LORD))
		{
			Texture2D grand = Lord;
			RightLaurel.texture = grand;
			LeftLaurel.texture = grand;
		}
	}
}
