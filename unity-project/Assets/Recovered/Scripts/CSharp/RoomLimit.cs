using UnityEngine;

public class RoomLimit : MonoBehaviour
{
	public enum LimitType
	{
		Min,
		Max
	}

	public LimitType type;

	private void Start()
	{
		if (type == LimitType.Min)
		{
			SmoothFollow.roomMin = base.gameObject.transform.position;
		}
		else
		{
			SmoothFollow.roomMax = base.gameObject.transform.position;
		}
		Object.Destroy(base.gameObject);
	}
}
