using UnityEngine;

public class AnimatedTextureTest : MonoBehaviour
{
	private GuiAnimatedTexture obj;

	private void Awake()
	{
		obj = (GuiAnimatedTexture)base.gameObject.GetComponent("GuiAnimatedTexture");
	}

	private void OnGUI()
	{
		Rect position = new Rect(0f, 400f, 75f, 30f);
		if (GUI.Button(position, "PLAY"))
		{
			obj.Play();
		}
	}
}
