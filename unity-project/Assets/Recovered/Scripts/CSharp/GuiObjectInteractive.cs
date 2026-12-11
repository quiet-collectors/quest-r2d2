using UnityEngine;

public class GuiObjectInteractive : GuiObject
{
	public override void OnDisable()
	{
		base.OnDisable();
		if (GuiParameters.IsInitialized && GuiParameters.focusedControl == this)
		{
			blur();
		}
	}

	public virtual void OnFocus()
	{
	}

	public virtual void OnBlur()
	{
	}

	public override void GuiDraw()
	{
		base.GuiDraw();
		GUI.SetNextControlName(base.name);
	}

	public void focus()
	{
		GuiParameters.focusedControl = this;
	}

	public void blur()
	{
		if (GuiParameters.focusedControl == this)
		{
			GuiParameters.focusedControl = null;
		}
	}
}
