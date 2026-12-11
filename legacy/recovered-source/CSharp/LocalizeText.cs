using UnityEngine;

public class LocalizeText : MonoBehaviour
{
	public StringConsts TextId;

	private void Awake()
	{
		GameObject gameObject = GameObject.Find("SceneMaster");
		if (gameObject == null)
		{
			Strings.LoadFromFile(Application.dataPath + "/../Deploy/lsw-strings-en.xml");
		}
	}

	private void Start()
	{
		setText();
	}

	public void setText()
	{
		if (TextId == StringConsts.NOT_DEF || Strings.Get(TextId) == "")
		{
			return;
		}
		GuiLabel guiLabel = base.gameObject.GetComponent(typeof(GuiLabel)) as GuiLabel;
		if (guiLabel != null)
		{
			guiLabel.text = Strings.Get(TextId);
			return;
		}
		GuiButton guiButton = base.gameObject.GetComponent(typeof(GuiButton)) as GuiButton;
		if (guiButton != null)
		{
			guiButton.text = Strings.Get(TextId);
			return;
		}
		GuiBox guiBox = base.gameObject.GetComponent(typeof(GuiBox)) as GuiBox;
		if (guiBox != null)
		{
			guiBox.text = Strings.Get(TextId);
		}
	}
}
