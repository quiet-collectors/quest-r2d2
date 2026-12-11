using UnityEngine;

public class GuiEvent
{
	public MouseInteraction type;

	public GameObject go;

	public Vector3 mousePos;

	public GuiEvent()
	{
	}

	public GuiEvent(MouseInteraction t, GameObject g, Vector3 m)
	{
		type = t;
		go = g;
		mousePos = m;
	}
}
