using UnityEngine;

public class TeamMainColorSet : MonoBehaviour
{
	public Color republicColor;

	public Color separatistColor;

	public TeamMainColorSet()
	{
		ref Color reference = ref republicColor;
		reference = new Color(0.141f, 0.718f, 0.933f, 1f);
		republicColor = republicColor;
		ref Color reference2 = ref separatistColor;
		reference2 = new Color(1f, 0.146f, 0.146f, 1f);
		separatistColor = separatistColor;
	}

	public void setTeamColor(Team team)
	{
		if (team == Team.SEPARATIST)
		{
			base.GetComponent<Renderer>().material.color = separatistColor;
		}
		else
		{
			base.GetComponent<Renderer>().material.color = republicColor;
		}
	}
}
