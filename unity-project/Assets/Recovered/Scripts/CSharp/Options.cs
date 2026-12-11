using UnityEngine;

public class Options : MonoBehaviour
{
	private static bool _onPause;

	public static Options instance;

	public static bool optionsEnabled;

	public float lastInput;

	public static bool OnPause
	{
		get
		{
			return _onPause;
		}
		set
		{
			if (value)
			{
				if (instance.GamePaused != null)
				{
					instance.GamePaused(instance);
				}
				Time.timeScale = 0f;
			}
			else
			{
				if (GuiPauseManager.instance != null)
				{
					GuiPauseManager.instance.hidePause();
				}
				if (instance.GameResumed != null)
				{
					instance.GameResumed(instance);
				}
				Time.timeScale = 1f;
			}
			_onPause = value;
		}
	}

	public event OptionsHandler GamePaused;

	public event OptionsHandler GameResumed;

	public void Awake()
	{
		instance = this;
		OnPause = false;
		optionsEnabled = false;
	}

	private void OnApplicationPause(bool pause)
	{
	}

	public void Update()
	{
		if (optionsEnabled && Input.GetButtonDown("Pause"))
		{
			if (Time.timeScale == 1f)
			{
				OnPause = true;
			}
			else if (GuiPauseManager.instance.pAvailable)
			{
				OnPause = false;
			}
		}
	}
}
