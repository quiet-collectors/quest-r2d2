using System.Collections.Generic;

public class GuiObjectContainer : GuiObject
{
	protected List<GuiObject> guiObjects = new List<GuiObject>();

	private static GuiComparer comparer = new GuiComparer();

	public GuiObject[] Children => guiObjects.ToArray();

	public override void GuiDraw()
	{
		base.GuiDraw();
		int count = guiObjects.Count;
		bool flag = false;
		for (int num = count - 1; num > -1; num--)
		{
			if (guiObjects[num].visible && guiObjects[num].enabled)
			{
				if (guiObjects[num].finalDepth != (float)guiObjects[num].depth)
				{
					flag = true;
				}
				guiObjects[num].GuiPreDraw();
			}
		}
		if (flag)
		{
			SortChildren();
		}
		count = guiObjects.Count;
		for (int i = 0; i < guiObjects.Count; i++)
		{
			if (guiObjects[i].visible && guiObjects[i].enabled)
			{
				guiObjects[i].CheckMouseInput();
			}
		}
		count = guiObjects.Count;
		for (int num2 = count - 1; num2 > -1; num2--)
		{
			if (guiObjects[num2].visible && guiObjects[num2].enabled)
			{
				guiObjects[num2].GuiDraw();
				guiObjects[num2].GuiPostDraw();
			}
		}
	}

	public void RegisterObject(GuiObject child)
	{
		if (guiObjects.IndexOf(child) == -1 && child != this)
		{
			guiObjects.Add(child);
			SortChildren();
		}
	}

	public void UnregisterObject(GuiObject child)
	{
		if (guiObjects.IndexOf(child) > -1 && child != this)
		{
			guiObjects.Remove(child);
			SortChildren();
		}
	}

	public void SortChildren()
	{
		guiObjects.Sort(comparer);
	}

	public void SetVisibleToTrue(string id)
	{
		if (base.name == id)
		{
			visible = true;
		}
	}

	public void SetVisibleToFalse(string id)
	{
		if (base.name == id)
		{
			visible = false;
		}
	}
}
