using UnityEngine;

[ExecuteInEditMode]
public class DoorSwitchHub : MonoBehaviour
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

	public float openSpeedDown = 3f;

	public bool closeDoorAtLeave;

	public bool remainOpenOnceOpened;

	public bool activeOnlyForTeam;

	public Team activeOnlyFor;

	public int activationSwitchsCount;

	public bool switchActivationOrderIsImportant;

	public bool isBridge;

	private Vector3[] _doorInitialPos;

	private Vector3[] _doorFinalPos;

	private bool[] _isDoorSheetOpen;

	private bool[] _isDoorSheetClosed;

	private bool _isOpeningDoor;

	private bool _isClosingDoor;

	private bool[] _secondarySwitchsState;

	private float _accumTime;

	private switch_floor[] _switchFloor;

	private bool _doNotCloseDoor;

	private int _openDoorSoundId = -1;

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
		if (activationSwitchsCount != 0)
		{
			_secondarySwitchsState = new bool[activationSwitchsCount];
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
		if (_isOpeningDoor)
		{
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
			bool flag = true;
			for (int k = 0; k < doorToOpen.Length; k++)
			{
				if (!_isDoorSheetOpen[k])
				{
					flag = false;
					break;
				}
			}
			if (flag && remainOpenOnceOpened)
			{
				SoundManager.PlaySound(base.transform.parent.position, SndId.SND_DOOR_LOCKS);
				_doNotCloseDoor = true;
			}
			setAllSwitchFloor((!flag) ? 1 : 2);
			_isOpeningDoor = !flag;
		}
		else
		{
			if (!_isClosingDoor || _doNotCloseDoor)
			{
				return;
			}
			for (int l = 0; l < doorToOpen.Length; l++)
			{
				if (!_isDoorSheetClosed[l] && _accumTime >= closeDelayTime[l])
				{
					if (Vector3.Distance(doorToOpen[l].transform.position, _doorFinalPos[l]) < maxOpenDistance)
					{
						doorToOpen[l].transform.position = doorToOpen[l].transform.position + doorOpenDir[l] * Time.deltaTime * openSpeedDown * -1f;
						continue;
					}
					SoundManager.PlaySound(base.transform.parent.position, SndId.SND_DOOR_LOCKS);
					doorToOpen[l].transform.position = _doorInitialPos[l];
					_isDoorSheetClosed[l] = true;
				}
			}
			bool flag2 = true;
			for (int m = 0; m < doorToOpen.Length; m++)
			{
				if (!_isDoorSheetClosed[m])
				{
					flag2 = false;
					break;
				}
			}
			setAllSwitchFloor(0);
			_isClosingDoor = !flag2;
		}
	}

	public void SecondarySwitchNotify(int order, bool state)
	{
		if (_secondarySwitchsState != null && order < _secondarySwitchsState.Length)
		{
			if (switchActivationOrderIsImportant && state)
			{
				for (int i = 0; i < order; i++)
				{
					if (!_secondarySwitchsState[i])
					{
						return;
					}
				}
				_secondarySwitchsState[order] = true;
				for (int j = order + 1; j < _secondarySwitchsState.Length; j++)
				{
					_secondarySwitchsState[j] = false;
				}
			}
			else if (state)
			{
				_secondarySwitchsState[order] = true;
			}
			else if (closeDoorAtLeave)
			{
				_secondarySwitchsState[order] = false;
			}
		}
		if (!_doNotCloseDoor)
		{
			if (state)
			{
				checkForOpening();
			}
			else
			{
				checkForClosing();
			}
		}
	}

	private void checkForOpening()
	{
		if (_secondarySwitchsState != null)
		{
			for (int i = 0; i < _secondarySwitchsState.Length; i++)
			{
				if (!_secondarySwitchsState[i])
				{
					return;
				}
			}
		}
		_accumTime = 0f;
		_isOpeningDoor = true;
		_isClosingDoor = false;
		for (int j = 0; j < doorToOpen.Length; j++)
		{
			_isDoorSheetOpen[j] = false;
		}
		if (_doNotCloseDoor)
		{
			return;
		}
		bool flag = true;
		for (int k = 0; k < doorToOpen.Length; k++)
		{
			if (!_isDoorSheetOpen[k])
			{
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			if (!isBridge)
			{
				_openDoorSoundId = SoundManager.PlaySound(base.transform.parent.position, SndId.SND_DOOR_OPENS);
			}
			else
			{
				SoundManager.PlaySound(base.transform.parent.position, SndId.SND_BRIDGE);
			}
		}
	}

	private void checkForClosing()
	{
		if (closeDoorAtLeave)
		{
			_accumTime = 0f;
			_isOpeningDoor = false;
			_isClosingDoor = true;
			for (int i = 0; i < doorToOpen.Length; i++)
			{
				_isDoorSheetClosed[i] = false;
			}
			for (int j = 0; j < _secondarySwitchsState.Length; j++)
			{
				_secondarySwitchsState[j] = false;
			}
			if (!_doNotCloseDoor && _openDoorSoundId != -1)
			{
				SoundManager.StopSound(_openDoorSoundId);
			}
		}
	}

	public bool IsActive(int order)
	{
		if (_secondarySwitchsState != null)
		{
			return _secondarySwitchsState[order];
		}
		return false;
	}

	public void DeactivateAll()
	{
		_accumTime = 0f;
		_isOpeningDoor = false;
		_isClosingDoor = true;
		for (int i = 0; i < doorToOpen.Length; i++)
		{
			_isDoorSheetClosed[i] = false;
		}
		for (int j = 0; j < _secondarySwitchsState.Length; j++)
		{
			_secondarySwitchsState[j] = false;
		}
	}
}
