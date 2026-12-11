using UnityEngine;

public class TeamColorSet : MonoBehaviour
{
	public Color republicColor;

	public Color separatistColor;

	private GuiObject obj;

	public TeamColorSet()
	{
		ref Color reference = ref republicColor;
		reference = new Color(0.141f, 0.718f, 0.933f, 1f);
		republicColor = republicColor;
		ref Color reference2 = ref separatistColor;
		reference2 = new Color(1f, 0.146f, 0.146f, 1f);
		separatistColor = separatistColor;
		base._002Ector();
	}

	private void Awake()
	{
		obj = (GuiObject)base.gameObject.GetComponent(typeof(GuiObject));
	}

	private void setTeamColor(Team team)
	{
		if (team == Team.SEPARATIST)
		{
			obj.color = separatistColor;
		}
		else
		{
			obj.color = republicColor;
		}
	}
}
