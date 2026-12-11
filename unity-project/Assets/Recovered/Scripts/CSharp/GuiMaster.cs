using UnityEngine;

public class GuiMaster : MonoBehaviour
{
	public static GuiMaster instance;

	public GameObject fadeToBlack;

	public GameObject howToPlay;

	public GameObject topHud;

	public GameObject pause;

	public GameObject pupMissionObjective;

	public GameObject currentPopUp;

	private GuiLabel _timeCounter;

	private GuiHudManager _guiHudManager;

	private GuiPauseManager _pauseManager;

	private GuiHowToManager _guiHowToManager;

	public GuiHudManager TopHud => _guiHudManager;

	public GameObject Pause => pause;

	private void Awake()
	{
		if (instance != null)
		{
			Object.Destroy(instance);
		}
		instance = this;
		_guiHudManager = topHud.GetComponent(typeof(GuiHudManager)) as GuiHudManager;
		_pauseManager = pause.GetComponent(typeof(GuiPauseManager)) as GuiPauseManager;
	}

	public void Start()
	{
		if (Options.instance == null)
		{
			Debug.Log("Cannot find the Options instance.");
			return;
		}
		Options.instance.GamePaused += OnPause;
		Options.instance.GameResumed += OnResume;
	}

	public void OnLevelLoaded()
	{
		if (SceneMasterFG.IsFirstRoom())
		{
			ShowFade();
		}
	}

	public void SetActiveTopHud(bool active)
	{
		topHud.SetActiveRecursively(active);
	}

	public void OnPause(object sender)
	{
		_pauseManager.showPause();
		_guiHudManager.showItemsNow();
		ScoreManager.PauseTimer(val: true);
		SoundManager.PauseAll(pauseThem: true);
	}

	public void OnResume(object sender)
	{
		_pauseManager.hidePause();
		_guiHudManager.hideItemsNow();
		ScoreManager.PauseTimer(val: false);
		SoundManager.PauseAll(pauseThem: false);
	}

	public bool IsFading()
	{
		return fadeToBlack.active;
	}

	public void ShowFade()
	{
		GameObject gameObject = Object.Instantiate(fadeToBlack) as GameObject;
		gameObject.transform.parent = instance.gameObject.transform;
	}

	public void ShowPopUp(PopUps type)
	{
		if (type == PopUps.MISSION_OBJECTIVE)
		{
			currentPopUp = Object.Instantiate(pupMissionObjective) as GameObject;
			currentPopUp.transform.parent = base.gameObject.transform;
		}
	}
}
