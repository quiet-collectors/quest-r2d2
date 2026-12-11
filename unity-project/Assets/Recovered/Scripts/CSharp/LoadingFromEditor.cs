using UnityEngine;

public class LoadingFromEditor : MonoBehaviour
{
	public bool standAloneLevel;

	public Team playOnSideStandalone;

	public GameObject[] objsToActiveStandalone;

	public GameObject[] objsToDisableStandalone;

	public GameObject anakin;

	public GameObject asajj;

	public GameObject repSide;

	public GameObject sepSide;

	public bool activeSide = true;

	private void Awake()
	{
		if (!Application.isEditor)
		{
			return;
		}
		setRoomTileConfig();
		if (!standAloneLevel)
		{
			return;
		}
		if (playOnSideStandalone == Team.REPUBLIC)
		{
			anakin.SetActiveRecursively(state: true);
		}
		else
		{
			asajj.SetActiveRecursively(state: true);
		}
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		PlayerStateMaster playerStateMaster = gameObject.GetComponent(typeof(PlayerStateMaster)) as PlayerStateMaster;
		playerStateMaster.inputLocked = false;
		playerStateMaster.OnLevelStart();
		playerStateMaster.inputLocked = false;
		if (objsToDisableStandalone != null)
		{
			for (int i = 0; i < objsToDisableStandalone.Length; i++)
			{
				objsToDisableStandalone[i].SetActiveRecursively(state: false);
			}
		}
		if (objsToActiveStandalone != null)
		{
			for (int j = 0; j < objsToActiveStandalone.Length; j++)
			{
				objsToActiveStandalone[j].SetActiveRecursively(state: true);
			}
		}
		GameObject gameObject2 = GameObject.Find("MainGUI");
		if (gameObject2 != null)
		{
			GuiMaster guiMaster = gameObject2.GetComponent(typeof(GuiMaster)) as GuiMaster;
			guiMaster.topHud.active = false;
			guiMaster.fadeToBlack.active = false;
			guiMaster.pause.active = true;
			guiMaster.howToPlay.active = false;
		}
	}

	private void Start()
	{
		if (!standAloneLevel || !Application.isEditor)
		{
			return;
		}
		if (activeSide)
		{
			if (repSide != null)
			{
				repSide.SetActiveRecursively(playOnSideStandalone == Team.REPUBLIC);
			}
			if (sepSide != null)
			{
				sepSide.SetActiveRecursively(playOnSideStandalone != Team.REPUBLIC);
			}
		}
		GameObject gameObject = GameObject.Find("Managers");
		CharacterManager characterManager = gameObject.GetComponent(typeof(CharacterManager)) as CharacterManager;
		characterManager.PopulateCharacterList();
		GameObject gameObject2 = GameObject.Find("EntitySpawnPointRepublic");
		if (gameObject2 != null)
		{
			gameObject2.GetComponent<Renderer>().enabled = false;
		}
		GameObject gameObject3 = GameObject.Find("EntitySpawnPointSeparatist");
		if (gameObject3 != null)
		{
			gameObject3.GetComponent<Renderer>().enabled = false;
		}
	}

	private void Update()
	{
		if (Input.GetKeyUp(KeyCode.S))
		{
			ScoreManager.DumpScore();
		}
	}

	private void placeCharacter()
	{
		GameObject gameObject = ((playOnSideStandalone != Team.REPUBLIC) ? GameObject.Find("EntitySpawnPointSeparatist") : GameObject.Find("EntitySpawnPointRepublic"));
		if (gameObject != null)
		{
			Vector3 position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, gameObject.transform.position.z);
			if (playOnSideStandalone == Team.REPUBLIC)
			{
				anakin.transform.position = position;
				anakin.transform.rotation = gameObject.transform.rotation;
				anakin.SetActiveRecursively(state: true);
			}
			else
			{
				asajj.transform.position = position;
				asajj.transform.rotation = gameObject.transform.rotation;
				asajj.SetActiveRecursively(state: true);
			}
		}
		else
		{
			Debug.Log("Spanwpoint is null");
		}
	}

	private void setRoomTileConfig()
	{
		Object[] array = Object.FindObjectsOfType(typeof(TileFloorBorderWall));
		for (int i = 0; i < array.Length; i++)
		{
			TileFloorBorderWall tileFloorBorderWall = (TileFloorBorderWall)array[i];
			tileFloorBorderWall.gameObject.active = tileFloorBorderWall.borderEnabled;
		}
		Object[] array2 = Object.FindObjectsOfType(typeof(TileDecal));
		for (int j = 0; j < array2.Length; j++)
		{
			TileDecal tileDecal = (TileDecal)array2[j];
			tileDecal.gameObject.active = tileDecal.decalEnabled;
		}
	}
}
