using UnityEngine;

[ExecuteInEditMode]
public class GuiCharacterName : GuiObjectContainer
{
	public static GuiCharacterName instance;

	public Texture2D anakinIcon;

	public Texture2D asajjIcon;

	public Texture2D dookuIcon;

	public Texture2D obiwanIcon;

	public GuiLabel CharacterName;

	public GuiLabel EditMsg;

	public GuiLabel TextObject;

	public GuiBox BgObject;

	public GuiTexture CharacterIcon;

	public Color republicColor;

	public Color separatistColor;

	public Color overColor;

	private Color currentSideColor;

	public AnimColorFromTo colorFromTo;

	private int marginX;

	private bool Visible;

	public GuiCharacterName()
	{
		ref Color reference = ref republicColor;
		reference = new Color(0.141f, 0.718f, 0.933f, 1f);
		republicColor = republicColor;
		ref Color reference2 = ref separatistColor;
		reference2 = new Color(1f, 0.146f, 0.146f, 1f);
		separatistColor = separatistColor;
		overColor = Color.white;
		marginX = 65;
	}

	private void Awake()
	{
		instance = this;
		Visible = false;
		MouseEnabled = false;
		EditMsg.visible = false;
		base.MouseEvent += buttonHandle;
	}

	private void buttonHandle(object sender, MouseEventArgs args)
	{
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
			BgObject.color = overColor;
			EditMsg.visible = true;
			break;
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			BgObject.color = currentSideColor;
			EditMsg.visible = false;
			break;
		case MouseInteraction.MouseUp:
			EditMsg.visible = false;
			MouseEnabled = false;
			BgObject.color = currentSideColor;
			GuiMainMenuManager.instance.comingFromProfileButton = true;
			GuiMainMenuManager.instance.goToSection(9);
			break;
		}
	}

	public override void GuiDraw()
	{
		base.GuiDraw();
		if (!Application.isEditor)
		{
			setWidths();
		}
	}

	private int getTextWidth()
	{
		GUIStyle gUIStyle = ((!(TextObject.GUISkin == null)) ? TextObject.GUISkin.GetStyle("Label") : TextObject.GUIStyle);
		Vector2 vector = QuestBitmapText.Size(gUIStyle, TextObject.GUISkin, TextObject.text);
		GUIStyle gUIStyle2 = ((!(TextObject.GUISkin == null)) ? CharacterName.GUISkin.GetStyle("Label") : CharacterName.GUIStyle);
		Vector2 vector2 = QuestBitmapText.Size(gUIStyle2, CharacterName.GUISkin, CharacterName.text);
		if (vector2.x > vector.x)
		{
			return (int)vector2.x;
		}
		return (int)vector.x;
	}

	private void setWidths()
	{
		width = getTextWidth() + marginX;
	}

	private void setCharacter(int character)
	{
		switch (character)
		{
		case 0:
		{
			CharacterIcon.texture = obiwanIcon;
			Color color = republicColor;
			BgObject.color = color;
			currentSideColor = color;
			CharacterName.text = Characters.GetFirstName(0);
			break;
		}
		case 1:
		{
			CharacterIcon.texture = anakinIcon;
			Color color = republicColor;
			BgObject.color = color;
			currentSideColor = color;
			CharacterName.text = Characters.GetFirstName(1);
			break;
		}
		case 2:
		{
			CharacterIcon.texture = asajjIcon;
			Color color = separatistColor;
			BgObject.color = color;
			currentSideColor = color;
			CharacterName.text = Characters.GetFirstName(2);
			break;
		}
		case 3:
		{
			CharacterIcon.texture = dookuIcon;
			Color color = separatistColor;
			BgObject.color = color;
			currentSideColor = color;
			CharacterName.text = Characters.GetFirstName(3);
			break;
		}
		}
		setWidths();
	}

	public void show()
	{
		MouseEnabled = true;
		setCharacter(PlayerSession.selectedCharacter);
		if (!Visible)
		{
			Visible = true;
			colorFromTo.goToColor(base.name);
		}
	}

	public void hide()
	{
		if (Visible)
		{
			MouseEnabled = false;
			Visible = false;
			colorFromTo.comeFromColor(base.name);
		}
	}
}
