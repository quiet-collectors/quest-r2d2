using UnityEngine;

[ExecuteInEditMode]
public class GuiLevelTipExt : GuiLevelTip
{
	public GuiLabel LightScore;

	public GuiLabel DarkScore;

	public Color republicColor;

	public Color separatistColor;

	public Color neutralColor;

	public GuiLevelTipExt()
	{
		ref Color reference = ref republicColor;
		reference = new Color(0.141f, 0.718f, 0.933f, 1f);
		republicColor = republicColor;
		ref Color reference2 = ref separatistColor;
		reference2 = new Color(1f, 0.146f, 0.146f, 1f);
		separatistColor = separatistColor;
		ref Color reference3 = ref neutralColor;
		reference3 = new Color(1f, 1f, 0f, 1f);
		neutralColor = neutralColor;
		base._002Ector();
	}
}
