using UnityEngine;

public class FXManager : MonoBehaviour
{
	public GameObject[] _pool;

	public static FXManager instance;

	public void Start()
	{
		instance = this;
	}

	public void GetFX(FXID type, Vector3 pos, Quaternion rot)
	{
		Object.Instantiate(_pool[(int)type], pos, rot);
	}

	public GameObject GetFXWithCopy(FXID type, Vector3 pos, Quaternion rot)
	{
		return Object.Instantiate(_pool[(int)type], pos, rot) as GameObject;
	}
}
