using UnityEngine;

public class NPCGroup : MonoBehaviour
{
	public bool leaderIsThePlayer;

	public GameObject leader;

	public GameObject[] followers;

	private DroidStateMaster[] _sms;

	private void Start()
	{
		if (leaderIsThePlayer)
		{
			leader = GameObject.FindGameObjectWithTag("Player");
		}
		_sms = new DroidStateMaster[followers.Length];
		for (int i = 0; i < followers.Length; i++)
		{
			_sms[i] = followers[i].GetComponentInChildren(typeof(DroidStateMaster)) as DroidStateMaster;
			if (_sms[i] != null)
			{
				_sms[i].SetSquadGroup(this, i);
			}
		}
	}

	private void Update()
	{
	}

	public GameObject GetLeader()
	{
		return leader;
	}

	public Vector3 GetPositionInFormation(int memberNumber)
	{
		if (leader == null)
		{
			return Vector3.zero;
		}
		float num = 2f;
		switch (memberNumber)
		{
		case 0:
			return leader.transform.position + leader.transform.forward * -1f * num + leader.transform.right;
		case 1:
			return leader.transform.position + leader.transform.forward * -1f * num - leader.transform.right;
		default:
			return Vector3.zero;
		}
	}

	public bool CanMove(Vector3 pos, Vector3 dir, int memberNumber, float minDistance)
	{
		if (Vector3.Distance(leader.transform.position, pos) < minDistance)
		{
			return false;
		}
		for (int i = 0; i < memberNumber; i++)
		{
			if (Vector3.Distance(followers[i].transform.position, pos) < minDistance)
			{
				return false;
			}
		}
		return true;
	}

	public void AddFollower(GameObject go)
	{
		int num = 0;
		if (followers != null)
		{
			num = followers.Length;
		}
		GameObject[] array = new GameObject[num + 1];
		for (int i = 0; i < num; i++)
		{
			array[i] = followers[i];
		}
		array[num] = go;
		followers = array;
		DroidStateMaster droidStateMaster = go.GetComponentInChildren(typeof(DroidStateMaster)) as DroidStateMaster;
		if (droidStateMaster != null)
		{
			droidStateMaster.SetSquadGroup(this, num);
		}
	}
}
