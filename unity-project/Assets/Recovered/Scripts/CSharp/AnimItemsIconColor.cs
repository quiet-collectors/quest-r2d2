public class AnimItemsIconColor : Tweenable
{
	private GuiAnimatedTexture obj;

	private void Awake()
	{
		obj = (GuiAnimatedTexture)base.gameObject.GetComponent("GuiAnimatedTexture");
	}

	public void itemGainGlow()
	{
		obj.Play();
	}
}
