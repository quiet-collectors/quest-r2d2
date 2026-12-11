using UnityEngine;

[ExecuteInEditMode]
public class GuiParameters : MonoBehaviour
{
	public bool release;

	public bool printScreenSize;

	public static int nativeScreenWidth = 750;

	public static int nativeScreenHeight = 500;

	public static float scaleFactorX = 1f;

	public static float scaleFactorY = 1f;

	public static bool allowFullScreen = true;

	private static bool isInitialized;

	private Texture2D cursorTexture;

	private Color cursorDefaultColor;

	private Color cursorTriggeredColor;

	private bool _showCursorPNG;

	private Vector3 _prevMousePosition;

	private float _mouseNotMovingTimer;

	public static GuiObjectInteractive focusedControl;

	[HideInInspector]
	public GuiObjectContainer baseContainer;

	[HideInInspector]
	public static bool mouseTriggered;

	[HideInInspector]
	public static GuiObject previousMouseObject;

	[HideInInspector]
	public static MouseInteraction previousMouseInteraction;

	public static bool IsInitialized => isInitialized;

	public GuiParameters()
	{
		ref Color reference = ref cursorDefaultColor;
		reference = new Color(1f, 0.945f, 0f, 1f);
		cursorDefaultColor = cursorDefaultColor;
		cursorTriggeredColor = Color.white;
		base._002Ector();
	}

	private void OnEnable()
	{
		baseContainer = (GuiObjectContainer)base.gameObject.GetComponent(typeof(GuiObjectContainer));
		isInitialized = true;
		Component[] componentsInChildren = GetComponentsInChildren(typeof(GuiObject));
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			GuiObject guiObject = (GuiObject)componentsInChildren[i];
			if (guiObject.gameObject != base.gameObject)
			{
				guiObject.OnEnable();
			}
		}
	}

	private void Start()
	{
		cursorTexture = (Texture2D)Resources.Load("cursor");
		_showCursorPNG = true;
	}

	private void Update()
	{
		if (printScreenSize)
		{
			MonoBehaviour.print(Screen.width + " x " + Screen.height);
		}
		if (Screen.fullScreen || !release)
		{
			scaleFactorX = (float)Screen.width / (float)nativeScreenWidth;
			scaleFactorY = (float)Screen.height / (float)nativeScreenHeight;
		}
		else
		{
			scaleFactorX = 1f;
			scaleFactorY = 1f;
		}
		if (allowFullScreen && ConfigParams.canGoFullScreen && Input.GetKeyUp(KeyCode.F))
		{
			if (!Screen.fullScreen)
			{
				Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, fullscreen: true);
			}
			else
			{
				Screen.fullScreen = false;
			}
		}
	}

	private void OnApplicationQuit()
	{
		scaleFactorX = 1f;
		scaleFactorY = 1f;
	}

	private void OnGUI()
	{
		mouseTriggered = false;
		if (baseContainer != null && baseContainer.visible && baseContainer.enabled)
		{
			baseContainer.GuiPreDraw();
			baseContainer.CheckMouseInput();
			baseContainer.GuiDraw();
			baseContainer.GuiPostDraw();
		}
		if (focusedControl != null && focusedControl.enabled && focusedControl.visible)
		{
			GUI.FocusControl(focusedControl.name);
		}
		GUI.color = Color.white;
		if (mouseTriggered)
		{
			GUI.color = cursorTriggeredColor;
		}
		else
		{
			GUI.color = cursorDefaultColor;
		}
		if (Vector3.Distance(Input.mousePosition, _prevMousePosition) > 1f)
		{
			_showCursorPNG = true;
			_mouseNotMovingTimer = 0f;
			_prevMousePosition = Input.mousePosition;
			return;
		}
		_mouseNotMovingTimer += Time.deltaTime;
		if (_mouseNotMovingTimer > 10f)
		{
			_showCursorPNG = false;
		}
	}

	private void OnDisable()
	{
		isInitialized = false;
	}
}
