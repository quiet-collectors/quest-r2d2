using UnityEngine;

public class GuiObjectiveImage : GuiObjectContainer
{
	public Texture2D mission1_9;

	public Texture2D mission3_7;

	public Texture2D mission8;

	public Texture2D mission10;

	public Texture2D mission11Light;

	public Texture2D mission11Dark;

	public Texture2D mission14;

	public Texture2D mission15;

	public Texture2D mission4;

	public Texture2D droid;

	public Texture2D trooper;

	public GuiTexture image;

	public void setObjectiveImage(int mission)
	{
		switch (mission)
		{
		case 1:
		case 9:
			setTexture(mission1_9);
			break;
		case 2:
		case 5:
		case 6:
		case 12:
		case 13:
			if (PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter) == Team.REPUBLIC)
			{
				setTexture(droid);
			}
			else
			{
				setTexture(trooper);
			}
			break;
		case 3:
		case 7:
			setTexture(mission3_7);
			break;
		case 4:
			setTexture(mission4);
			break;
		case 8:
			setTexture(mission8);
			break;
		case 10:
			setTexture(mission10);
			break;
		case 11:
			if (PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter) == Team.REPUBLIC)
			{
				setTexture(mission11Light);
			}
			else
			{
				setTexture(mission11Dark);
			}
			break;
		case 14:
			setTexture(mission14);
			break;
		case 15:
			setTexture(mission15);
			break;
		}
	}

	private void setTexture(Texture2D texture)
	{
		image.texture = texture;
		image.width = texture.width;
		image.height = texture.height;
	}
}
