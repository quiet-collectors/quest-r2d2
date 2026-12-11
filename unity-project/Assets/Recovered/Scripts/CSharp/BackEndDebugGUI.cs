using UnityEngine;

public class BackEndDebugGUI : MonoBehaviour
{
	public bool visible;

	private GuiLevelGridManager gridGO;

	private string[] dbgCode = new string[4] { "d", "b", "g", "5" };

	private int dbgCodeCurrent;

	private void Start()
	{
		visible = false;
	}

	private void OnGUI()
	{
		if (!visible)
		{
			return;
		}
		Rect position = new Rect(10f, 50f, Screen.width, Screen.height);
		GUI.BeginGroup(position);
		Rect position2 = new Rect(0f, 0f, 200f, 22f);
		GUI.Label(position2, $"Selected Character: {Characters.GetFirstName(PlayerSession.selectedCharacter)}");
		Rect position3 = new Rect(0f, 22f, 200f, 22f);
		GUI.Label(position3, $"Game: {ConfigParams.GameVersion} StrXml: {ConfigParams.XmlVersion}");
		Rect position4 = new Rect(0f, 48f, 50f, 22f);
		if (GUI.Button(position4, "Brick!"))
		{
			PlayerSession.characterPrg[PlayerSession.selectedCharacter].bricksToAssign++;
			if (gridGO == null)
			{
				getGridGameObject();
			}
			gridGO.refreshGrid();
		}
		if (PlayerSession.selectedCharacter != -1)
		{
			int num = 80;
			for (int i = 0; i < 15; i++)
			{
				if (LevelUnLockRules.GetLevelStatus(i + 1) == LevelStatus.AVAILABLE)
				{
					Rect position5 = new Rect(0f, num, 60f, 22f);
					GUI.Label(position5, $"L{i + 1} UL");
					Rect position6 = new Rect(60f, num, 50f, 22f);
					if (GUI.Button(position6, "Lck"))
					{
						LevelUnLockRules.LockLevel(i + 1);
						if (gridGO == null)
						{
							getGridGameObject();
						}
						gridGO.refreshGrid();
					}
				}
				else
				{
					Rect position7 = new Rect(0f, num, 60f, 22f);
					GUI.Label(position7, $"L{i + 1} L");
					Rect position8 = new Rect(60f, num, 50f, 22f);
					if (GUI.Button(position8, "Unlck"))
					{
						LevelUnLockRules.UnlockLevel(i + 1);
						if (gridGO == null)
						{
							getGridGameObject();
						}
						gridGO.refreshGrid();
					}
				}
				if (!PlayerSession.characterPrg[PlayerSession.selectedCharacter].levelProgress[i].won)
				{
					Rect position9 = new Rect(110f, num, 20f, 22f);
					if (GUI.Button(position9, "W"))
					{
						PlayerSession.characterPrg[PlayerSession.selectedCharacter].levelProgress[i].won = true;
						if (gridGO == null)
						{
							getGridGameObject();
						}
						gridGO.refreshGrid();
					}
				}
				else
				{
					Rect position10 = new Rect(110f, num, 20f, 22f);
					if (GUI.Button(position10, "L"))
					{
						PlayerSession.characterPrg[PlayerSession.selectedCharacter].levelProgress[i].won = false;
						if (gridGO == null)
						{
							getGridGameObject();
						}
						gridGO.refreshGrid();
					}
				}
				num += 22;
			}
		}
		GUI.EndGroup();
	}

	private void Update()
	{
		if (dbgCodeCurrent < dbgCode.Length)
		{
			if (string.Compare(Input.inputString, dbgCode[dbgCodeCurrent], ignoreCase: true) == 0)
			{
				dbgCodeCurrent++;
			}
			else if (Input.inputString != "")
			{
				dbgCodeCurrent = 0;
			}
		}
		if (dbgCode.Length == dbgCodeCurrent)
		{
			dbgCodeCurrent = 0;
			visible = !visible;
		}
	}

	private void getGridGameObject()
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag("GridGameObject");
		if (gameObject != null)
		{
			gridGO = gameObject.GetComponent(typeof(GuiLevelGridManager)) as GuiLevelGridManager;
		}
	}
}
