using UnityEngine;

public class SuperBattleDroid : MonoBehaviour, IAvatar
{
	public int GetActionCount()
	{
		return 0;
	}

	public Action GetAction(int idx)
	{
		return Action.None;
	}
}
