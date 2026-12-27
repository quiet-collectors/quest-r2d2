using System;
using System.Collections;
using UnityEngine;

public class SceneMasterFG : MonoBehaviour
{
	public enum StartLobbyOn
	{
		CHAR_SEL,
		GRID
	}

	public Team playOnSide;

	public string splash;

	public string gameOver;

	public string missionComplete;

	public string lobby;

	public GameObject preloaderObj;

	public GameObject mainGUI;

	public Camera gameCamera;

	public bool simulateLevelLoading = true;

	public int simulateLevelLoadingSecs = 10;

	private int _currentLevel = -1;

	private int _currentRoomIdx = -1;

	private string _loadingScene = string.Empty;

	private GuiPreloaderManager _preloaderManager;

	private GameObject _mainGUIInstance;

	private bool _doingLevel;

	private bool _callInstScene;

	private int _callPostUpdateCounter;

	private bool _loadingFirstRoom;

	private bool _loadingConfigFile;

	private bool _loadingTrivia;

	private bool _extFnCalled;

	private GameObject _player;

	private TriviaManager _triviaMgm;

	private byte[] _starWarsTextBytes;

	private int _starWarsTextTexWidth;

	private int _starWarsTextTexHeight;

	private QuestGameFile _starWarsTextWWW;

	private bool _loadingStarWarsText;

	private string _error = string.Empty;

	private string _error2 = string.Empty;

	private int _errorCounter;

	private StartLobbyOn _startLobbyOn;

	private static SceneMasterFG _instance;

	private static float _accumTime;

	public static event RoomLoadingHandler OnRoomLoaded;

	public static event RoomLoadingHandler OnRoomUnloaded;

	// Keep the handle rooted for the lifetime of this process. The lock file
	// stays in place. Windows releases the handle even on abnormal exit.
	private static System.IO.FileStream campaignSession;
	private bool campaignBlocked;
	private string campaignFailure;

	private bool TryOpenCampaign()
	{
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
		if (campaignSession == null)
		{
			try
			{
				campaignSession = QuestR2D2.Persistence.CampaignProfileStore.OpenSession(
					LegoBackEnd.CampaignDirectory, Application.persistentDataPath);
				Debug.Log("[CampaignSession] acquired");
			}
			catch (Exception error) when (error is System.IO.IOException || error is UnauthorizedAccessException
				|| error is System.IO.InvalidDataException || error is NotSupportedException)
			{
				campaignFailure = error is System.IO.InvalidDataException || error is NotSupportedException
					? "Cannot read this campaign. Check Saves and your previous LocalLow files."
					: "Close any other copy and check that the game can write to Saves.";
				Debug.LogWarning("[CampaignSession] blocked (" + error.GetType().Name + ")");
				return false;
			}
		}
#endif
		return true;
	}

	private void Awake()
	{
		if (!TryOpenCampaign())
		{
			campaignBlocked = true;
			if (preloaderObj != null) preloaderObj.SetActive(false);
			if (Application.isBatchMode)
			{
				enabled = false;
				Application.Quit(19);
			}
			return;
		}
		_instance = this;
		UnityEngine.Object.DontDestroyOnLoad(this);
		_errorCounter = 0;
	}

	private void Start()
	{
		if (campaignBlocked) return;
		_loadingConfigFile = false;
		_loadingStarWarsText = false;
		if (preloaderObj != null)
		{
			_preloaderManager = preloaderObj.GetComponent(typeof(GuiPreloaderManager)) as GuiPreloaderManager;
			preloaderObj.gameObject.SetActiveRecursively(state: true);
		}
		Hashtable hashtable = ParserSrcValue.Parse();
		if (hashtable != null)
		{
			ConfigParams.starWarsTextPath = (string)hashtable["starWarText"];
			ConfigParams.trivia = (string)hashtable["trivia"];
			ConfigParams.returnURL = (string)hashtable["retUrl"];
			string text = (string)hashtable["config"];
			Debug.Log("Loading XML file from parameter (" + text + ")");
			LoadConfigLocalizationFile(text);
			LegoBackEnd.SetURI((string)hashtable["be"]);
			ConfigParams.ObiWanDataPage = (string)hashtable["obiwanURL"];
			ConfigParams.AnakinDataPage = (string)hashtable["anakinURL"];
			ConfigParams.AsajjDataPage = (string)hashtable["asajjURL"];
			ConfigParams.DookuDataPage = (string)hashtable["dookuURL"];
		}
		else
		{
			_error = "Cannot find startup parameters in the HTML file. You should specify config and starWarText parameter.";
			_errorCounter = 20;
		}
		_startLobbyOn = StartLobbyOn.CHAR_SEL;
	}

	private void OnGUI()
	{
		if (campaignBlocked)
		{
			float x = Screen.width * 0.5f;
			float y = Screen.height * 0.5f;
			GUI.Box(new Rect(x - 235, y - 54, 470, 108),
				"Campaign unavailable\n" + campaignFailure);
			if (GUI.Button(new Rect(x - 55, y + 6, 110, 32), "Quit")) Application.Quit(19);
			return;
		}
		if (_error != string.Empty && _errorCounter >= 20)
		{
			Rect position = new Rect(10f, 10f, 600f, 22f);
			GUI.Label(position, _error);
			Rect position2 = new Rect(10f, 34f, 600f, 22f);
			GUI.Label(position2, _error2);
		}
	}

	private void Update()
	{
		if (campaignBlocked) return;
		if (_error != string.Empty && _errorCounter >= 20)
		{
			return;
		}
		if (_loadingConfigFile)
		{
			if (ConfigLocalizationLoader.IsDone())
			{
				if (!ConfigLocalizationLoader.ParseLoadFromWeb())
				{
					_error = ConfigLocalizationLoader.GetErrorMsg();
					Debug.Log(_error);
					_error2 = ConfigLocalizationLoader.GetConfigFileName();
					_errorCounter++;
					ConfigLocalizationLoader.RetryLoadFromWeb();
					return;
				}
				_errorCounter = 0;
				Component[] componentsInChildren = _preloaderManager.gameObject.GetComponentsInChildren(typeof(LocalizeText), includeInactive: true);
				if (componentsInChildren != null)
				{
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						((LocalizeText)componentsInChildren[i]).setText();
					}
				}
				_loadingConfigFile = false;
				LoadTrivia();
			}
		}
		else if (_loadingTrivia)
		{
			if (_instance._triviaMgm.IsDone())
			{
				if (!_instance._triviaMgm.Parse())
				{
					_error = "Error parsing trivia.";
					_errorCounter++;
					_instance._triviaMgm.RetryLoadFromWeb();
					return;
				}
				_errorCounter = 0;
				_loadingTrivia = false;
				LoadStarWarsText();
			}
		}
		else if (_loadingStarWarsText)
		{
			if (_starWarsTextWWW.isDone)
			{
				try
				{
					Debug.Log($"_starWarsTextWWW.progress is {_starWarsTextWWW.progress}");
					_starWarsTextBytes = _starWarsTextWWW.bytes;
					_starWarsTextTexWidth = 2;
					_starWarsTextTexHeight = 2;
					Debug.Log("Load Splash");
					_loadingStarWarsText = false;
					LoadSplash();
				}
				catch (Exception)
				{
					Debug.Log("Cannot load the PNG text image.");
					_error = "Cannot load the PNG text image.";
					_errorCounter++;
					LoadStarWarsText();
					return;
				}
			}
		}
		else if (_loadingScene != string.Empty && !_doingLevel)
		{
			float num = 0f;
			if (simulateLevelLoading)
			{
				_accumTime += Time.deltaTime;
				num = _accumTime / (float)simulateLevelLoadingSecs;
			}
			else
			{
				num = (Application.CanStreamedLevelBeLoaded(_loadingScene) ? 1f : 0f);
			}
			if (num < 1f)
			{
				if (_preloaderManager.enabled)
				{
					_preloaderManager.UpdateProgress(num * 100f);
				}
			}
			else if (_loadingScene == splash)
			{
				_instance._loadingScene = string.Empty;
				if (_preloaderManager.enabled)
				{
					_preloaderManager.UpdateProgress(num * 100f);
				}
			}
			else if (_loadingScene == gameOver)
			{
				showGameOver();
			}
			else if (_loadingScene == missionComplete)
			{
				showMissionComplete();
			}
			else if (_loadingScene == lobby)
			{
				ShowLobby();
			}
			else if (_preloaderManager.enabled)
			{
				_preloaderManager.UpdateProgress(100f);
			}
		}
		if (_callInstScene)
		{
			instScene();
			_callInstScene = false;
		}
		if (_callPostUpdateCounter > 0)
		{
			_callPostUpdateCounter--;
			if (_callPostUpdateCounter == 0)
			{
				roomSceneGoActive();
			}
		}
	}

	public static void StartNextLevel()
	{
		if (_instance._loadingFirstRoom)
		{
			SwitchToFirstRoom();
		}
		else
		{
			showLoadedRoom();
		}
	}

	public StartLobbyOn GetLobbyStartSection()
	{
		return _startLobbyOn;
	}

	private void instScene()
	{
		Debug.Log($"Load New Level: {_loadingScene}");
		UnityEngine.SceneManagement.SceneManager.LoadScene(_loadingScene);
		preloaderObj.gameObject.SetActiveRecursively(state: false);
		if (_instance._mainGUIInstance != null)
		{
			_instance._mainGUIInstance.active = true;
			GuiMaster guiMaster = _instance._mainGUIInstance.GetComponent(typeof(GuiMaster)) as GuiMaster;
			GuiHudManager guiHudManager = guiMaster.topHud.GetComponent(typeof(GuiHudManager)) as GuiHudManager;
			if (guiHudManager != null)
			{
				guiHudManager.showHud();
			}
		}
		_callPostUpdateCounter = 2;
		_loadingScene = string.Empty;
	}

	private int getFirstRoomIdx()
	{
		return 0;
	}

	private int getNextRoomIdx()
	{
		if (playOnSide == Team.REPUBLIC)
		{
			if (_currentRoomIdx < Levels.RoomsRep[_currentLevel].Length - 1)
			{
				return _currentRoomIdx + 1;
			}
			return -1;
		}
		if (_currentRoomIdx < Levels.RoomsSep[_currentLevel].Length - 1)
		{
			return _currentRoomIdx + 1;
		}
		return -1;
	}

	private void roomSceneGoActive()
	{
		if (gameCamera != null)
		{
			gameCamera.enabled = true;
			AudioListener audioListener = gameCamera.gameObject.GetComponent(typeof(AudioListener)) as AudioListener;
			audioListener.enabled = true;
		}
		GameObject gameObject = GameObject.FindGameObjectWithTag("RoomRoot");
		if (gameObject != null)
		{
			SideActivator sideActivator = gameObject.GetComponent(typeof(SideActivator)) as SideActivator;
			if (playOnSide == Team.REPUBLIC)
			{
				sideActivator.EnableRepublicSide(Levels.RoomsRep[_instance._currentLevel][_instance._currentRoomIdx].layer);
			}
			else
			{
				sideActivator.EnableSeparatistSide(Levels.RoomsSep[_instance._currentLevel][_instance._currentRoomIdx].layer);
			}
		}
		else
		{
			Debug.Log("[ERROR] Cannot find the room root tag");
		}
		if (_instance._mainGUIInstance == null)
		{
			GameObject gameObject2 = GameObject.Find("MainGUI");
			if (gameObject2 == null)
			{
				Debug.Log("Create the object mainGUI because I cannot find it");
				_mainGUIInstance = (GameObject)UnityEngine.Object.Instantiate(mainGUI, Vector3.zero, Quaternion.Euler(Vector3.zero));
				_mainGUIInstance.name = "MainGUI";
			}
			else
			{
				_mainGUIInstance = gameObject2;
			}
		}
		preloaderObj.gameObject.SetActiveRecursively(state: false);
		GameObject gameObject3 = ((playOnSide != Team.REPUBLIC) ? GameObject.Find("EntitySpawnPointSeparatist") : GameObject.Find("EntitySpawnPointRepublic"));
		_player = GameObject.FindGameObjectWithTag("Player");
		if (gameObject3 != null)
		{
			playerCharacterOnSpawnPoint(gameObject3.transform);
			gameObject3.GetComponent<Renderer>().enabled = false;
		}
		else
		{
			Debug.Log("[ERROR] Cannot Find Spawn Point");
		}
		if (gameCamera != null)
		{
			SmoothFollow smoothFollow = gameCamera.GetComponent(typeof(SmoothFollow)) as SmoothFollow;
			smoothFollow.LocateCamera(_player);
		}
		CharacterManager characterManager = GameObject.Find("Managers").GetComponent(typeof(CharacterManager)) as CharacterManager;
		if (characterManager != null)
		{
			characterManager.PopulateCharacterList();
		}
		setRoomTileConfig();
		PlayerStateMaster playerStateMaster = _player.GetComponent(typeof(PlayerStateMaster)) as PlayerStateMaster;
		if (_currentRoomIdx == getFirstRoomIdx())
		{
			ScoreManager.Reset();
			if (_player != null)
			{
				playerStateMaster.OnLevelStart();
			}
		}
		else if (_player != null)
		{
			playerStateMaster.OnRoomStart();
		}
		GameObject gameObject4 = GameObject.Find("Root Checkpoint");
		if (gameObject4 != null)
		{
			CheckpointMaster checkpointMaster = gameObject4.GetComponent(typeof(CheckpointMaster)) as CheckpointMaster;
			checkpointMaster.FindCheckpoints();
		}
		_doingLevel = false;
		_loadingFirstRoom = false;
		if (SceneMasterFG.OnRoomLoaded != null)
		{
			SceneMasterFG.OnRoomLoaded();
		}
		PlayerSession.SetCurrentPlayingLevel(_currentLevel);
	}

	private void playerCharacterOnSpawnPoint(Transform spawnPointT)
	{
		bool flag = false;
		if (_player == null)
		{
			GameObject gameObject = GameObject.Find("Characters");
			CharacterActivator characterActivator = gameObject.GetComponent(typeof(CharacterActivator)) as CharacterActivator;
			if (PlayerSession.selectedCharacter == 0)
			{
				_player = characterActivator.obiWan;
			}
			else if (PlayerSession.selectedCharacter == 1)
			{
				_player = characterActivator.anakin;
			}
			else if (PlayerSession.selectedCharacter == 2)
			{
				_player = characterActivator.asajj;
			}
			else if (PlayerSession.selectedCharacter == 3)
			{
				_player = characterActivator.dooku;
			}
			else
			{
				Debug.Log($"PlayerSession.SelectedCharacter is {PlayerSession.selectedCharacter}. Select ANAKIN by default.");
			}
			if (_player == null)
			{
				Debug.Log("Player is null");
			}
			flag = true;
		}
		float y = spawnPointT.position.y;
		CharacterController characterController = _player.GetComponent(typeof(CharacterController)) as CharacterController;
		Vector3 origin = new Vector3(spawnPointT.position.x, spawnPointT.position.y + 50f, spawnPointT.position.z);
		if (Physics.Raycast(origin, Vector3.down, out var hitInfo, 100f, 1048576))
		{
			y = hitInfo.point.y + characterController.height / 2f + 0.1f;
		}
		Transform obj = _player.transform;
		Vector3 position = new Vector3(spawnPointT.position.x, y, spawnPointT.position.z);
		obj.position = position;
		_player.transform.rotation = spawnPointT.rotation;
		if (flag)
		{
			_player.SetActiveRecursively(state: true);
		}
	}

	private void setRoomTileConfig()
	{
		UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfType(typeof(TileFloorBorderWall));
		for (int i = 0; i < array.Length; i++)
		{
			TileFloorBorderWall tileFloorBorderWall = (TileFloorBorderWall)array[i];
			tileFloorBorderWall.gameObject.active = tileFloorBorderWall.borderEnabled;
		}
		UnityEngine.Object[] array2 = UnityEngine.Object.FindObjectsOfType(typeof(TileDecal));
		for (int j = 0; j < array2.Length; j++)
		{
			TileDecal tileDecal = (TileDecal)array2[j];
			tileDecal.gameObject.active = tileDecal.decalEnabled;
			if (tileDecal.decalEnabled && (tileDecal.name == "neon_down_color" || tileDecal.name == "neon_up_color" || tileDecal.name == "circular_neon_color"))
			{
				if (PlayerSession.selectedCharacter == 0 || PlayerSession.selectedCharacter == 1)
				{
					tileDecal.ChangeConfigColor((!(PseudoRandom.GetNextSingle() < 0.5f)) ? 6 : 5);
				}
				else
				{
					tileDecal.ChangeConfigColor((!(PseudoRandom.GetNextSingle() < 0.5f)) ? 4 : 3);
				}
			}
		}
	}

	private void uninitCurrentRoom()
	{
		if (_instance.gameCamera != null)
		{
			_instance.gameCamera.enabled = false;
			AudioListener audioListener = _instance.gameCamera.gameObject.GetComponent(typeof(AudioListener)) as AudioListener;
			audioListener.enabled = false;
		}
		if (_player != null)
		{
			Transform obj = _player.transform;
			Vector3 position = new Vector3(_player.transform.position.x, 1000f, _player.transform.position.z);
			obj.position = position;
		}
		GuiMaster guiMaster = _instance._mainGUIInstance.GetComponent(typeof(GuiMaster)) as GuiMaster;
		guiMaster.topHud.active = false;
	}

	public static Texture GetStarWarsText()
	{
		Texture2D texture2D = new Texture2D(_instance._starWarsTextTexWidth, _instance._starWarsTextTexHeight);
		if (texture2D.LoadImage(_instance._starWarsTextBytes))
		{
			texture2D.filterMode = FilterMode.Bilinear;
			return texture2D;
		}
		return null;
	}

	public static void LoadConfigLocalizationFile(string lang)
	{
		_instance._loadingConfigFile = true;
		ConfigLocalizationLoader.StartLoadFromWeb(lang);
	}

	public static void LoadTrivia()
	{
		_instance._loadingTrivia = true;
		GameObject gameObject = GameObject.Find("Trivia");
		if (gameObject != null)
		{
			_instance._triviaMgm = gameObject.GetComponent(typeof(TriviaManager)) as TriviaManager;
			Debug.Log($"Start Load Trivia ({ConfigParams.trivia})");
			_instance._triviaMgm.StartLoadFromWeb(ConfigParams.trivia);
		}
		else
		{
			Debug.Log("Cannot find the object Trivia");
		}
	}

	public static void LoadStarWarsText()
	{
		Debug.Log($"Should load PNG: {ConfigParams.starWarsTextPath}");
		_instance._starWarsTextWWW = new QuestGameFile(ConfigParams.starWarsTextPath);
		_instance._loadingStarWarsText = true;
	}

	public static void LoadSplash()
	{
		if (_instance.gameCamera != null)
		{
			_instance.gameCamera.enabled = false;
			AudioListener audioListener = _instance.gameCamera.gameObject.GetComponent(typeof(AudioListener)) as AudioListener;
			audioListener.enabled = false;
		}
		GameObject gameObject = GameObject.Find("MainGUI");
		if (gameObject != null)
		{
			Debug.Log("Destroy mainGUI");
			UnityEngine.Object.Destroy(gameObject);
		}
		_instance._loadingScene = _instance.splash;
		if (_instance.simulateLevelLoading)
		{
			_instance.preloaderObj.gameObject.SetActiveRecursively(state: true);
			_instance._preloaderManager.StartAnimations();
		}
		else if ((Application.CanStreamedLevelBeLoaded(_instance._loadingScene) ? 1f : 0f) < 1f)
		{
			_instance.preloaderObj.gameObject.SetActiveRecursively(state: true);
			_instance._preloaderManager.StartAnimations();
		}
		else
		{
			ShowSplash();
		}
	}

	public static void ShowSplash()
	{
		UnityEngine.SceneManagement.SceneManager.LoadScene(_instance.splash);
		_instance.preloaderObj.SetActiveRecursively(state: false);
		_instance._loadingScene = string.Empty;
	}

	public static void ShowLoadLevelPreloader(int levelNum)
	{
		_instance.playOnSide = PlayerSession.GetSelectedCharacterTeam();
		_instance._currentLevel = levelNum;
		_instance._mainGUIInstance = GameObject.Find("MainGUI");
		if (_instance._mainGUIInstance == null)
		{
			Debug.Log("Create the object mainGUI because I cannot find it");
			_instance._mainGUIInstance = (GameObject)UnityEngine.Object.Instantiate(_instance.mainGUI, Vector3.zero, Quaternion.Euler(Vector3.zero));
			_instance._mainGUIInstance.name = "MainGUI";
			_instance._mainGUIInstance.active = false;
		}
		SoundManager.FadeOutMusic(2f, OnLobbyMusicDisabled);
	}

	private static void OnLobbyMusicDisabled()
	{
		GameObject gameObject = GameObject.Find("LobbySceneManager");
		if (gameObject != null)
		{
			LobbySceneManager lobbySceneManager = gameObject.GetComponent(typeof(LobbySceneManager)) as LobbySceneManager;
			Debug.Log("Disable Lobby");
			lobbySceneManager.DisableLobby();
		}
		_instance._currentRoomIdx = _instance.getFirstRoomIdx();
		if (_instance.playOnSide == Team.REPUBLIC)
		{
			_instance._loadingScene = Levels.RoomsRep[_instance._currentLevel][_instance._currentRoomIdx].name;
		}
		else
		{
			_instance._loadingScene = Levels.RoomsSep[_instance._currentLevel][_instance._currentRoomIdx].name;
		}
		Debug.Log("level progress: " + GetSceneLoadProgress());
		if (GetSceneLoadProgress() == 1f)
		{
			StartNextLevel();
		}
		else
		{
			_instance.preloaderObj.SetActiveRecursively(state: true);
			_instance._preloaderManager.StartAnimations();
		}
		_accumTime = 0f;
		_instance._loadingFirstRoom = true;
	}

	public static void LoadLobby()
	{
		if (_instance.gameCamera != null)
		{
			_instance.gameCamera.enabled = false;
			AudioListener audioListener = _instance.gameCamera.gameObject.GetComponent(typeof(AudioListener)) as AudioListener;
			audioListener.enabled = false;
		}
		GameObject gameObject = GameObject.Find("MainGUI");
		if (gameObject != null)
		{
			Debug.Log("Destroy mainGUI");
			UnityEngine.Object.Destroy(gameObject);
		}
		_instance._loadingScene = _instance.lobby;
		if (_instance.simulateLevelLoading)
		{
			_instance.preloaderObj.gameObject.SetActiveRecursively(state: true);
			_instance._preloaderManager.StartAnimations();
		}
		else if ((Application.CanStreamedLevelBeLoaded(_instance._loadingScene) ? 1f : 0f) < 1f)
		{
			_instance.preloaderObj.gameObject.SetActiveRecursively(state: true);
			_instance._preloaderManager.StartAnimations();
		}
		else
		{
			ShowLobby();
		}
	}

	public static void ShowLobby()
	{
		UnityEngine.SceneManagement.SceneManager.LoadScene(_instance.lobby);
		_instance.preloaderObj.SetActiveRecursively(state: false);
		_instance._loadingScene = string.Empty;
	}

	public static void ReturnToLobby()
	{
		if (_instance.gameCamera != null)
		{
			_instance.gameCamera.enabled = false;
			AudioListener audioListener = _instance.gameCamera.gameObject.GetComponent(typeof(AudioListener)) as AudioListener;
			audioListener.enabled = false;
		}
		GameObject gameObject = GameObject.Find("MainGUI");
		if (gameObject != null)
		{
			Debug.Log("Destroy mainGUI");
			UnityEngine.Object.Destroy(gameObject);
		}
		_instance._player.SetActiveRecursively(state: false);
		_instance._startLobbyOn = StartLobbyOn.GRID;
		ShowLobby();
	}

	public static void LoadMissionComplete()
	{
		ScoreManager.SetLevelWon(val: true);
		DisableAllCheats();
		if (_instance.gameCamera != null)
		{
			_instance.gameCamera.enabled = false;
			AudioListener audioListener = _instance.gameCamera.gameObject.GetComponent(typeof(AudioListener)) as AudioListener;
			audioListener.enabled = false;
		}
		if (!((Application.CanStreamedLevelBeLoaded(_instance.missionComplete) ? 1f : 0f) >= 1f) || _instance.simulateLevelLoading)
		{
			_instance._loadingScene = _instance.missionComplete;
			TransitionPlane.SetVisible(val: false);
		}
		else
		{
			showMissionComplete();
		}
	}

	private static void showMissionComplete()
	{
		if (SceneMasterFG.OnRoomUnloaded != null)
		{
			SceneMasterFG.OnRoomUnloaded();
		}
		if (_instance._mainGUIInstance != null)
		{
			GuiMaster guiMaster = _instance._mainGUIInstance.GetComponent(typeof(GuiMaster)) as GuiMaster;
			GuiHudManager guiHudManager = guiMaster.topHud.GetComponent(typeof(GuiHudManager)) as GuiHudManager;
			if (guiHudManager != null)
			{
				guiHudManager.hideHud();
			}
		}
		SoundManager.FadeOutAll(1f, OnFadeOutAllComplete);
	}

	private static void OnFadeOutAllComplete()
	{
		_instance._player.SetActiveRecursively(state: false);
		_instance._loadingScene = string.Empty;
		UnityEngine.SceneManagement.SceneManager.LoadScene(_instance.missionComplete);
		_instance._startLobbyOn = StartLobbyOn.GRID;
	}

	public static void LoadGameOver()
	{
		ScoreManager.SetLevelWon(val: false);
		DisableAllCheats();
		if (_instance.gameCamera != null)
		{
			_instance.gameCamera.enabled = false;
			AudioListener audioListener = _instance.gameCamera.gameObject.GetComponent(typeof(AudioListener)) as AudioListener;
			audioListener.enabled = false;
		}
		if (!((Application.CanStreamedLevelBeLoaded(_instance.gameOver) ? 1f : 0f) >= 1f) || _instance.simulateLevelLoading)
		{
			_instance._loadingScene = _instance.gameOver;
			TransitionPlane.SetVisible(val: false);
		}
		else
		{
			showGameOver();
		}
	}

	private static void showGameOver()
	{
		if (SceneMasterFG.OnRoomUnloaded != null)
		{
			SceneMasterFG.OnRoomUnloaded();
		}
		if (_instance._mainGUIInstance != null)
		{
			GuiMaster guiMaster = _instance._mainGUIInstance.GetComponent(typeof(GuiMaster)) as GuiMaster;
			GuiHudManager guiHudManager = guiMaster.topHud.GetComponent(typeof(GuiHudManager)) as GuiHudManager;
			if (guiHudManager != null)
			{
				guiHudManager.hideHud();
			}
		}
		_instance._player.SetActiveRecursively(state: false);
		_instance._loadingScene = string.Empty;
		UnityEngine.SceneManagement.SceneManager.LoadScene(_instance.gameOver);
		_instance._startLobbyOn = StartLobbyOn.GRID;
	}

	public static float GetSceneLoadProgress()
	{
		if (_instance == null)
		{
			Debug.Log("SceneMaster instance is null");
			return 1f;
		}
		if (_instance._loadingScene != string.Empty)
		{
			if (_instance.simulateLevelLoading)
			{
				_accumTime += Time.deltaTime;
				return _accumTime / (float)_instance.simulateLevelLoadingSecs;
			}
			return (Application.CanStreamedLevelBeLoaded(_instance._loadingScene) ? 1f : 0f);
		}
		Debug.Log("GetSceneLoadProgress was called but no scene is being loaded.");
		return -1f;
	}

	public static string GetLoadingScene()
	{
		return _instance._loadingScene;
	}

	public static void SwitchToFirstRoom()
	{
		Debug.Log($"SwitchToFirstRoom on level: {_instance._currentLevel}");
		_instance._currentRoomIdx = _instance.getFirstRoomIdx();
		if (_instance.playOnSide == Team.REPUBLIC)
		{
			_instance._loadingScene = Levels.RoomsRep[_instance._currentLevel][_instance._currentRoomIdx].name;
		}
		else
		{
			_instance._loadingScene = Levels.RoomsSep[_instance._currentLevel][_instance._currentRoomIdx].name;
		}
		_accumTime = 0f;
		showLoadedRoom();
	}

	private static void showLoadedRoom()
	{
		Debug.Log($"Instancing room scene: {_instance._loadingScene}");
		if (_instance._currentRoomIdx != _instance.getFirstRoomIdx())
		{
			_instance.preloaderObj.SetActiveRecursively(state: false);
			TransitionPlane.FadeOut();
		}
		_instance._doingLevel = true;
		_instance._callInstScene = true;
	}

	public static void SwitchToNextRoom()
	{
		if (_instance._player != null)
		{
			PlayerStateMaster playerStateMaster = _instance._player.GetComponent(typeof(PlayerStateMaster)) as PlayerStateMaster;
			playerStateMaster.inputLocked = true;
		}
		SoundManager.FadeOutAll(1f, null);
		TransitionPlane.FadeIn(_instance.ContinueSwitchingToNextRoom);
	}

	public static void DisableAllCheats()
	{
		if (_instance._player != null)
		{
			Debug.Log("The Helmet was disabled");
			HelmetCheat helmetCheat = _instance._player.GetComponent(typeof(HelmetCheat)) as HelmetCheat;
			helmetCheat.DisableHelmet();
		}
		CheatMaster.ClearAllCheats();
	}

	public void ContinueSwitchingToNextRoom(object sender)
	{
		if (SceneMasterFG.OnRoomUnloaded != null)
		{
			SceneMasterFG.OnRoomUnloaded();
		}
		int nextRoomIdx = _instance.getNextRoomIdx();
		if (nextRoomIdx != -1)
		{
			Debug.Log("Switch to next room");
			if (_instance._mainGUIInstance != null)
			{
				GuiMaster guiMaster = _instance._mainGUIInstance.GetComponent(typeof(GuiMaster)) as GuiMaster;
				GuiHudManager guiHudManager = guiMaster.topHud.GetComponent(typeof(GuiHudManager)) as GuiHudManager;
				if (guiHudManager != null)
				{
					guiHudManager.hideHud();
				}
			}
			_instance._currentRoomIdx = nextRoomIdx;
		}
		_instance.uninitCurrentRoom();
		if (playOnSide == Team.REPUBLIC)
		{
			_instance._loadingScene = Levels.RoomsRep[_instance._currentLevel][_instance._currentRoomIdx].name;
		}
		else
		{
			_instance._loadingScene = Levels.RoomsSep[_instance._currentLevel][_instance._currentRoomIdx].name;
		}
		_accumTime = 0f;
		if (!((Application.CanStreamedLevelBeLoaded(_instance._loadingScene) ? 1f : 0f) >= 1f) || _instance.simulateLevelLoading)
		{
			_instance.preloaderObj.SetActiveRecursively(state: true);
			_instance._preloaderManager.StartAnimations();
		}
		else
		{
			showLoadedRoom();
		}
	}

	public static bool IsFirstRoom()
	{
		if (_instance == null)
		{
			return false;
		}
		return _instance._currentRoomIdx == 0;
	}

	public static bool IsFinalRoom()
	{
		if (_instance.playOnSide == Team.REPUBLIC)
		{
			return _instance._currentRoomIdx == Levels.RoomsRep[_instance._currentLevel].Length - 1;
		}
		return _instance._currentRoomIdx == Levels.RoomsSep[_instance._currentLevel].Length - 1;
	}

	public static void UnlockCheat(string type)
	{
		if (string.Compare(type, "NEXTNOW", ignoreCase: true) == 0)
		{
			Options.OnPause = false;
			SwitchToNextRoom();
		}
		else if (string.Compare(type, "WINNOW", ignoreCase: true) == 0)
		{
			Options.OnPause = false;
			LoadMissionComplete();
		}
		else if (string.Compare(type, "LOSENOW", ignoreCase: true) == 0)
		{
			Options.OnPause = false;
			LoadGameOver();
		}
		else if (string.Compare(type, "MASTERNOW", ignoreCase: true) == 0)
		{
			ConfigParams.godMode = !ConfigParams.godMode;
		}
	}
}
