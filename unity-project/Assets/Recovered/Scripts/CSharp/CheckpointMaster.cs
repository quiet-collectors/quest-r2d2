using System.Collections.Generic;
using UnityEngine;

public class CheckpointMaster : MonoBehaviour
{
	private List<Checkpoint> _pool;

	public static CheckpointMaster instance;

	public Team fakeTeam;

	public void Awake()
	{
		instance = this;
	}

	public void Start()
	{
		if (PlayerStateMaster.instance != null)
		{
			FindCheckpoints();
		}
	}

	public void FindCheckpoints()
	{
		Component[] componentsInChildren = base.gameObject.GetComponentsInChildren(typeof(Checkpoint));
		_pool = new List<Checkpoint>();
		Checkpoint checkpoint = null;
		List<Checkpoint> list = new List<Checkpoint>();
		Component[] array = componentsInChildren;
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			Component component = array[i];
			list.Add(component as Checkpoint);
		}
		for (int j = 0; j < componentsInChildren.Length; j++)
		{
			checkpoint = list[0];
			List<Checkpoint>.Enumerator enumerator = list.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					Checkpoint current = enumerator.Current;
					if (PlayerStateMaster.instance.team == Team.REPUBLIC)
					{
						if (!_pool.Contains(current) && current.transform.position.x < checkpoint.transform.position.x)
						{
							checkpoint = current;
						}
					}
					else if (!_pool.Contains(current) && current.transform.position.x > checkpoint.transform.position.x)
					{
						checkpoint = current;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			_pool.Add(checkpoint);
			list.Remove(checkpoint);
		}
	}

	public Vector3 GetClosestCheckpoint(Vector3 playerPos)
	{
		if (_pool == null)
		{
			FindCheckpoints();
		}
		if (PlayerStateMaster.instance.team == Team.REPUBLIC)
		{
			for (int i = 0; i < _pool.Count - 1; i++)
			{
				if (_pool[i].transform.position.x <= playerPos.x && _pool[i + 1].transform.position.x > playerPos.x)
				{
					Debug.Log("currentCheckpoint " + i);
					return _pool[i].transform.position;
				}
			}
			if (playerPos.x < _pool[0].transform.position.x)
			{
				Debug.Log("after first checkpoint");
				return _pool[0].transform.position;
			}
			Debug.Log("before last checkpoint");
			return _pool[_pool.Count - 1].transform.position;
		}
		for (int j = 0; j < _pool.Count - 1; j++)
		{
			if (_pool[j].transform.position.x >= playerPos.x && _pool[j + 1].transform.position.x < playerPos.x)
			{
				Debug.Log("currentCheckpoint " + j);
				return _pool[j].transform.position;
			}
		}
		if (playerPos.x > _pool[0].transform.position.x)
		{
			Debug.Log("after first checkpoint");
			return _pool[0].transform.position;
		}
		Debug.Log("before last checkpoint");
		return _pool[_pool.Count - 1].transform.position;
	}
}
