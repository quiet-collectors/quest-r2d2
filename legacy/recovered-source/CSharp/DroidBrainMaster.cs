using UnityEngine;

public class DroidBrainMaster : MonoBehaviour
{
	private static AStar _pathFinder;

	private static PathGrid _map;

	private static int _maxDepth;

	private void Awake()
	{
		if (_pathFinder == null)
		{
			_pathFinder = new AStar();
		}
		GameObject gameObject = GameObject.Find("PathMap");
		if (gameObject != null)
		{
			_map = gameObject.GetComponent(typeof(PathGrid)) as PathGrid;
		}
	}

	private void Update()
	{
		if (_map == null)
		{
			GameObject gameObject = GameObject.Find("PathMap");
			if (gameObject != null)
			{
				_map = gameObject.GetComponent(typeof(PathGrid)) as PathGrid;
			}
		}
	}

	public static Vector3[] ResolvePath(Vector3 start, Vector3 end, int maxDepth)
	{
		_maxDepth = maxDepth;
		if (_pathFinder == null)
		{
			_pathFinder = new AStar();
		}
		if (_map == null)
		{
			_map = GameObject.Find("PathMap").GetComponent(typeof(PathGrid)) as PathGrid;
		}
		Vector3[] array = null;
		if (_pathFinder.Resolve(_map, start, end))
		{
			array = new Vector3[_pathFinder.GetSolutionStepCount()];
			int num = 0;
			if (_pathFinder.GetFirstSolutionPos(out var pnt))
			{
				array[num++] = pnt;
				while (_pathFinder.GetNextSolutionPos(out pnt))
				{
					array[num++] = pnt;
				}
			}
			return array;
		}
		return null;
	}

	public static void Attack(GameObject from, Team team)
	{
		Attack(from, team, 0f, isComboAttack: false);
	}

	public static bool Attack(GameObject from, Team team, float damage, bool isComboAttack)
	{
		GameObject[] enemyList = CharacterManager.GetEnemyList(team);
		GameObject[] array = enemyList;
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			GameObject gameObject = array[i];
			if (Vector3.Distance(gameObject.transform.position, from.transform.position) <= 1.4f)
			{
				(gameObject.transform.position - from.transform.position).Normalize();
				BattleDroid battleDroid = gameObject.GetComponent(typeof(BattleDroid)) as BattleDroid;
				battleDroid.Hit(from, damage, isComboAttack);
				return true;
			}
		}
		return false;
	}

	public static GameObject GetClosestEnemy(GameObject from, Team team, out float distance)
	{
		float num = float.MaxValue;
		GameObject result = null;
		GameObject[] enemyList = CharacterManager.GetEnemyList(team);
		GameObject[] array = enemyList;
		int num2 = array.Length;
		for (int i = 0; i < num2; i++)
		{
			GameObject gameObject = array[i];
			float num3 = Vector3.Distance(gameObject.transform.position, from.transform.position);
			if (num3 < num)
			{
				num = num3;
				result = gameObject;
			}
		}
		distance = num;
		return result;
	}
}
