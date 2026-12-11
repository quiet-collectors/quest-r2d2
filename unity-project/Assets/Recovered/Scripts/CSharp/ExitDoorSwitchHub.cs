using UnityEngine;

[ExecuteInEditMode]
public class ExitDoorSwitchHub : MonoBehaviour
{
	public const int RED = 0;

	public const int YELLOW = 1;

	public const int GREEN = 2;

	public GameObject[] switchMeshGO;

	public GameObject[] doorToOpen;

	public Vector3[] doorOpenDir;

	public float[] doorOpenDelay;

	public float[] closeDelayTime;

	public float maxOpenDistance = 1.6f;

	public float openSpeedUp = 1f;

	public int activationSwitchsCount;

	public bool switchActivationOrderIsImportant;

	private Vector3[] _doorInitialPos;

	private Vector3[] _doorFinalPos;

	private bool[] _isDoorSheetOpen;

	private bool[] _isDoorSheetClosed;

	private switch_floor[] _switchFloor;

	private bool _isClosingDoor;

	private float _accumTime;

	private void Start()
	{
		if (doorToOpen != null)
		{
			_doorInitialPos = new Vector3[doorToOpen.Length];
			_doorFinalPos = new Vector3[doorToOpen.Length];
			_isDoorSheetOpen = new bool[doorToOpen.Length];
			_isDoorSheetClosed = new bool[doorToOpen.Length];
			for (int i = 0; i < doorToOpen.Length; i++)
			{
				ref Vector3 reference = ref _doorInitialPos[i];
				reference = doorToOpen[i].transform.position;
				ref Vector3 reference2 = ref _doorFinalPos[i];
				reference2 = doorToOpen[i].transform.position + doorOpenDir[i] * maxOpenDistance;
				_isDoorSheetOpen[i] = false;
				_isDoorSheetClosed[i] = false;
			}
		}
		if (switchMeshGO == null)
		{
			return;
		}
		int num = 0;
		for (int j = 0; j < switchMeshGO.Length; j++)
		{
			if (switchMeshGO[j].GetComponentInChildren(typeof(switch_floor)) as switch_floor != null)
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
		for (int k = 0; k < switchMeshGO.Length; k++)
		{
			switch_floor switch_floor2 = switchMeshGO[k].GetComponentInChildren(typeof(switch_floor)) as switch_floor;
			if (switch_floor2 != null)
			{
				_switchFloor[num2++] = switch_floor2;
			}
		}
		setAllSwitchFloor(0);
	}

	private void checkDefInit()
	{
		if (doorOpenDelay == null)
		{
			doorOpenDelay = new float[doorToOpen.Length];
		}
		if (closeDelayTime == null)
		{
			closeDelayTime = new float[doorToOpen.Length];
		}
		if (doorOpenDir == null)
		{
			doorOpenDir = new Vector3[doorToOpen.Length];
			for (int i = 0; i < doorToOpen.Length; i++)
			{
				ref Vector3 reference = ref doorOpenDir[i];
				reference = new Vector3(0f, 1f, 0f);
			}
		}
		if (_doorInitialPos == null)
		{
			_doorInitialPos = new Vector3[doorToOpen.Length];
		}
		if (_doorFinalPos == null)
		{
			_doorFinalPos = new Vector3[doorToOpen.Length];
		}
		if (_isDoorSheetOpen == null)
		{
			_isDoorSheetOpen = new bool[doorToOpen.Length];
		}
		if (_isDoorSheetClosed == null)
		{
			_isDoorSheetClosed = new bool[doorToOpen.Length];
		}
	}

	private void Update()
	{
		if (doorToOpen == null)
		{
			return;
		}
		if (!Application.isPlaying)
		{
			checkDefInit();
		}
		for (int i = 0; i < doorToOpen.Length; i++)
		{
			Debug.DrawLine(base.gameObject.transform.position, doorToOpen[i].transform.position, Color.green);
		}
		_accumTime += Time.deltaTime;
		if (!LevelData.objectiveComplete)
		{
			return;
		}
		for (int j = 0; j < doorToOpen.Length; j++)
		{
			if (!_isDoorSheetOpen[j] && _accumTime >= doorOpenDelay[j])
			{
				if (Vector3.Distance(doorToOpen[j].transform.position, _doorInitialPos[j]) < maxOpenDistance)
				{
					doorToOpen[j].transform.position = doorToOpen[j].transform.position + doorOpenDir[j] * Time.deltaTime * openSpeedUp;
					continue;
				}
				SoundManager.PlaySound(base.transform.parent.position, SndId.SND_DOOR_LOCKS);
				doorToOpen[j].transform.position = _doorFinalPos[j];
				_isDoorSheetOpen[j] = true;
			}
		}
		setAllSwitchFloor(2);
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
