using UnityEngine;

public class DoorObjectiveColorChanger : MonoBehaviour
{
	public const int RED = 0;

	public const int YELLOW = 1;

	public const int GREEN = 2;

	public GameObject[] switchMeshGO;

	public ILevelObjective lvlObjective;

	private bool _objCompleted;

	private switch_floor[] _switchFloor;

	private void Start()
	{
		_objCompleted = false;
		if (switchMeshGO == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < switchMeshGO.Length; i++)
		{
			if (switchMeshGO[i].GetComponentInChildren(typeof(switch_floor)) as switch_floor != null)
			{
				num++;
			}
		}
		if (num <= 0)
		{
			return;
		}
		_switchFloor = new switch_floor[num];
		int num2 = 0;
		for (int j = 0; j < switchMeshGO.Length; j++)
		{
			switch_floor switch_floor2 = switchMeshGO[j].GetComponentInChildren(typeof(switch_floor)) as switch_floor;
			if (switch_floor2 != null)
			{
				_switchFloor[num2++] = switch_floor2;
			}
		}
		setAllSwitchFloor(0);
	}

	private void Update()
	{
		if (!_objCompleted && lvlObjective.IsObjectiveDone())
		{
			setAllSwitchFloor(2);
			_objCompleted = true;
		}
	}

	private void setAllSwitchFloor(int config)
	{
		if (_switchFloor != null)
		{
			for (int i = 0; i < _switchFloor.Length; i++)
			{
				_switchFloor[i].SetConfiguration((uint)config);
			}
		}
	}
}
