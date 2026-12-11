using UnityEngine;

public class TeleportToNextRoom : MonoBehaviour, ILevelObjective
{
	private bool _reachGotoPoint;

	private void OnTriggerEnter(Collider c)
	{
		if (c.gameObject.GetComponent(typeof(PlayerStateMaster)) != null)
		{
			GuiHudTooltip.instance.HideToolTipNow();
			if (SceneMasterFG.IsFinalRoom())
			{
				_reachGotoPoint = true;
				LevelData.missionComplete = true;
			}
			else
			{
				SceneMasterFG.SwitchToNextRoom();
			}
		}
	}

	public bool IsObjectiveDone()
	{
		return _reachGotoPoint;
	}

	public ObjectiveType GetObjectiveType()
	{
		return ObjectiveType.GO_TO_POINT;
	}
}
