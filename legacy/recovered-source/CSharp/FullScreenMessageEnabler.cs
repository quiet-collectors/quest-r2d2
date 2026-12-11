using UnityEngine;

public class FullScreenMessageEnabler : MonoBehaviour
{
	private bool prevState;

	private void Start()
	{
		prevState = ConfigParams.canGoFullScreen;
		GuiGroup guiGroup = base.gameObject.GetComponent(typeof(GuiGroup)) as GuiGroup;
		if (guiGroup != null)
		{
			guiGroup.visible = ConfigParams.canGoFullScreen;
			Debug.Log("gg.visible changed: " + ConfigParams.canGoFullScreen);
		}
		else
		{
			Debug.Log("Cannot find GUIGroup");
		}
	}

	private void Update()
	{
		if (ConfigParams.canGoFullScreen != prevState)
		{
			GuiGroup guiGroup = base.gameObject.GetComponent(typeof(GuiGroup)) as GuiGroup;
			if (guiGroup != null)
			{
				guiGroup.visible = ConfigParams.canGoFullScreen;
				Debug.Log("gg.visible changed: " + ConfigParams.canGoFullScreen);
			}
			else
			{
				Debug.Log("Cannot find GUIGroup");
			}
			prevState = ConfigParams.canGoFullScreen;
		}
	}
}
