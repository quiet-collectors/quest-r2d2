using UnityEngine;

public class Picker3D : MonoBehaviour
{
	public Camera cam;

	private static Picker3D _instance;

	private bool _newEvent;

	private GuiEvent _lastEvent;

	private bool _dragging;

	private GameObject _overGO;

	private MouseInteraction _lastEventType;

	private int _layerNum;

	private GuiEvent _dragOutEvent;

	private void Awake()
	{
		_instance = this;
	}

	private void Start()
	{
		_lastEvent = new GuiEvent();
		_newEvent = false;
		_dragging = false;
		_overGO = null;
		_layerNum = 0;
		if (cam == null)
		{
			cam = Camera.main;
		}
	}

	private void Update()
	{
		_newEvent = false;
		RaycastHit hit;
		bool released = Input.GetMouseButtonUp(0);
		if (!released && Input.GetMouseButtonDown(0))
		{
			_dragging = true;
			if (isPicking(_layerNum, out hit))
			{
				_newEvent = true;
				_lastEventType = MouseInteraction.MouseDown;
				_lastEvent.type = MouseInteraction.MouseDown;
				_lastEvent.go = hit.transform.gameObject;
				_lastEvent.mousePos = Input.mousePosition;
			}
		}
		else if (released)
		{
			_dragging = false;
			if (isPicking(_layerNum, out hit))
			{
				_newEvent = true;
				_lastEventType = MouseInteraction.MouseUp;
				_lastEvent.type = MouseInteraction.MouseUp;
				_lastEvent.go = hit.transform.gameObject;
				_lastEvent.mousePos = Input.mousePosition;
			}
		}
		else if (isPicking(_layerNum, out hit))
		{
			if (_dragging)
			{
				if (_lastEventType != MouseInteraction.DragOver && _lastEventType != MouseInteraction.MouseDown)
				{
					_newEvent = true;
					_lastEventType = MouseInteraction.DragOver;
					_lastEvent.type = MouseInteraction.DragOver;
				}
				else
				{
					_lastEvent.type = MouseInteraction.Nothing;
				}
			}
			else if (_overGO != null && _overGO != hit.transform.gameObject)
			{
				_dragOutEvent = new GuiEvent(MouseInteraction.MouseOut, _overGO, Input.mousePosition);
				_newEvent = true;
				_lastEventType = MouseInteraction.MouseOver;
				_lastEventType = MouseInteraction.MouseOver;
			}
			else if (_lastEventType != MouseInteraction.MouseOver && _lastEventType != MouseInteraction.MouseUp)
			{
				_newEvent = true;
				_lastEventType = MouseInteraction.MouseOver;
				_lastEvent.type = MouseInteraction.MouseOver;
			}
			else
			{
				_lastEvent.type = MouseInteraction.Nothing;
			}
			_lastEvent.go = hit.transform.gameObject;
			_lastEvent.mousePos = Input.mousePosition;
			_overGO = hit.transform.gameObject;
		}
		else if (_overGO != null)
		{
			_newEvent = true;
			if (_dragging)
			{
				_lastEventType = MouseInteraction.DragOut;
				_lastEvent.type = MouseInteraction.DragOut;
			}
			else
			{
				_lastEventType = MouseInteraction.MouseOut;
				_lastEvent.type = MouseInteraction.MouseOut;
			}
			_lastEvent.go = _overGO;
			_lastEvent.mousePos = Input.mousePosition;
			_overGO = null;
		}
	}

	public static GuiEvent GetLastEvent()
	{
		return GetLastEvent(1, clearEvent: false);
	}

	public static GuiEvent GetLastEvent(int layerNum)
	{
		return GetLastEvent(layerNum, clearEvent: false);
	}

	public static GuiEvent GetLastEvent(int layerNum, GameObject go)
	{
		return GetLastEvent(layerNum, go, clearEvent: false);
	}

	public static GuiEvent GetLastEvent(int layerNum, bool clearEvent)
	{
		_instance._layerNum = layerNum;
		if (_instance != null)
		{
			if (_instance._dragOutEvent != null)
			{
				GuiEvent dragOutEvent = _instance._dragOutEvent;
				_instance._dragOutEvent = null;
				return dragOutEvent;
			}
			if (_instance._newEvent)
			{
				if (clearEvent)
				{
					_instance._newEvent = false;
				}
				return _instance._lastEvent;
			}
		}
		return null;
	}

	public static GuiEvent GetLastEvent(int layerNum, GameObject go, bool clearEvent)
	{
		_instance._layerNum = layerNum;
		if (_instance != null)
		{
			if (_instance._dragOutEvent != null)
			{
				GuiEvent dragOutEvent = _instance._dragOutEvent;
				_instance._dragOutEvent = null;
				return dragOutEvent;
			}
			if (_instance._newEvent && _instance._lastEvent.go == go)
			{
				if (clearEvent)
				{
					_instance._newEvent = false;
				}
				return _instance._lastEvent;
			}
		}
		return null;
	}

	private bool isPicking(int layerNum, out RaycastHit hit)
	{
		getPickingVectors(out var forward, out var pointAtCamera);
		return Physics.Raycast(pointAtCamera, forward, out hit, float.PositiveInfinity, 1 << layerNum);
	}

	private void getPickingVectors(out Vector3 forward, out Vector3 pointAtCamera)
	{
		Camera obj = cam;
		Vector3 position = new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0f);
		pointAtCamera = obj.ScreenToWorldPoint(position);
		if (!cam.orthographic)
		{
			Camera obj2 = cam;
			Vector3 position2 = new Vector3(Input.mousePosition.x, Input.mousePosition.y, 100f);
			Vector3 vector = obj2.ScreenToWorldPoint(position2);
			forward = vector - pointAtCamera;
			forward.Normalize();
		}
		else
		{
			forward = cam.transform.forward;
		}
	}
}
