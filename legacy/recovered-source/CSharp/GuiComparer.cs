using System.Collections.Generic;

public class GuiComparer : IComparer<GuiObject>
{
	public int Compare(GuiObject x, GuiObject y)
	{
		if (x == null)
		{
			if (y == null)
			{
				return 0;
			}
			return -1;
		}
		if (y == null)
		{
			return 1;
		}
		if (x.finalDepth < y.finalDepth)
		{
			return -1;
		}
		if (x.finalDepth > y.finalDepth)
		{
			return 1;
		}
		if (x.finalDepth == y.finalDepth)
		{
			return 0;
		}
		return 0;
	}
}
