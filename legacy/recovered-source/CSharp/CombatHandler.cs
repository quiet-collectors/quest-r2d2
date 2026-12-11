using System.Collections.Generic;
using UnityEngine;

public class CombatHandler : MonoBehaviour
{
	public static CombatHandler instance;

	public List<GameObject> activeEnemies;

	public void Awake()
	{
		instance = this;
		activeEnemies = new List<GameObject>();
	}
}
