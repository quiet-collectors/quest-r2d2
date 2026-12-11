using System.Collections.Generic;
using UnityEngine;

public class CharacterManager : MonoBehaviour
{
	private static CharacterManager _instance;

	private List<LegoCharacterProps> _republicChrList = new List<LegoCharacterProps>();

	private List<LegoCharacterProps> _separatistChrList = new List<LegoCharacterProps>();

	private void Awake()
	{
		_instance = this;
	}

	private void Start()
	{
		PopulateCharacterList();
	}

	private void Update()
	{
	}

	public void PopulateCharacterList()
	{
		_republicChrList.Clear();
		_separatistChrList.Clear();
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		if (gameObject != null)
		{
			addLegoCharacterProps(gameObject);
		}
		Object[] array = Object.FindObjectsOfType(typeof(BattleDroid));
		if (array != null)
		{
			Object[] array2 = array;
			int num = array2.Length;
			for (int i = 0; i < num; i++)
			{
				Object obj = array2[i];
				GameObject go = ((BattleDroid)obj).gameObject;
				addLegoCharacterProps(go);
			}
		}
	}

	private void addLegoCharacterProps(GameObject go)
	{
		LegoCharacterProps legoCharacterProps = go.GetComponent(typeof(LegoCharacterProps)) as LegoCharacterProps;
		if (legoCharacterProps != null)
		{
			if (legoCharacterProps.team == Team.REPUBLIC)
			{
				_republicChrList.Add(legoCharacterProps);
			}
			else
			{
				_separatistChrList.Add(legoCharacterProps);
			}
		}
		else
		{
			Debug.LogError($"The go {go.name} is tagged as character but it does not has a LegoCharacterProps script attached.");
		}
	}

	public static GameObject[] GetCharacterList(Team team)
	{
		if (team == Team.REPUBLIC)
		{
			GameObject[] array = new GameObject[_instance._republicChrList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _instance._republicChrList[i].gameObject;
			}
			return array;
		}
		GameObject[] array2 = new GameObject[_instance._separatistChrList.Count];
		for (int j = 0; j < array2.Length; j++)
		{
			array2[j] = _instance._separatistChrList[j].gameObject;
		}
		return array2;
	}

	public static GameObject[] GetEnemyList(Team enemyOfTeam)
	{
		GameObject[] array = null;
		int num = 0;
		array = ((enemyOfTeam != Team.REPUBLIC) ? GetCharacterList(Team.REPUBLIC) : GetCharacterList(Team.SEPARATIST));
		for (int i = 0; i < array.Length; i++)
		{
			if (!IsDead(array[i]))
			{
				num++;
			}
		}
		int num2 = 0;
		GameObject[] array2 = new GameObject[num];
		for (int j = 0; j < array.Length; j++)
		{
			if (!IsDead(array[j]))
			{
				array2[num2++] = array[j];
			}
		}
		return array2;
	}

	public static bool IsDead(GameObject chrGO)
	{
		BattleDroid battleDroid = chrGO.GetComponent(typeof(BattleDroid)) as BattleDroid;
		if (battleDroid != null)
		{
			return battleDroid.IsDead();
		}
		PlayerStateMaster playerStateMaster = chrGO.GetComponent(typeof(PlayerStateMaster)) as PlayerStateMaster;
		if (playerStateMaster != null)
		{
			return playerStateMaster.IsDead();
		}
		return true;
	}

	public static bool IsAnEnemy(Team myTeam, GameObject myEnemy)
	{
		if (myTeam == Team.REPUBLIC)
		{
			LegoCharacterProps item = myEnemy.GetComponent(typeof(LegoCharacterProps)) as LegoCharacterProps;
			return _instance._separatistChrList.Contains(item);
		}
		LegoCharacterProps item2 = myEnemy.GetComponent(typeof(LegoCharacterProps)) as LegoCharacterProps;
		return _instance._republicChrList.Contains(item2);
	}

	public static void AddCharacter(GameObject go)
	{
		if (_instance == null)
		{
			Debug.Log("Warning trying to add a character but the CharacterManager is null.");
		}
		else
		{
			_instance.addLegoCharacterProps(go);
		}
	}

	public static bool AreAllDeath(Team sideToCheck)
	{
		if (_instance == null)
		{
			return false;
		}
		GameObject[] characterList = GetCharacterList(sideToCheck);
		for (int i = 0; i < characterList.Length; i++)
		{
			if (!IsDead(characterList[i]))
			{
				return false;
			}
		}
		return true;
	}
}
