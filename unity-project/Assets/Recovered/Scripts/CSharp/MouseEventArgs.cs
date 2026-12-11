using System;

public class MouseEventArgs : EventArgs
{
	private MouseInteraction type;

	public MouseInteraction Type => type;

	public MouseEventArgs(MouseInteraction type)
	{
		this.type = type;
	}
}
