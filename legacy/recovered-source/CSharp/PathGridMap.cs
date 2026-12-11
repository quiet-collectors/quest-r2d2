using UnityEngine;

[ExecuteInEditMode]
public class PathGridMap : MonoBehaviour
{
	private static Vector3[] _sol;

	public void Resolve()
	{
		GameObject gameObject = GameObject.Find("PathMap");
		if (gameObject != null)
		{
			GameObject gameObject2 = GameObject.Find("CubeStart");
			GameObject gameObject3 = GameObject.Find("CubeEnd");
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			_sol = DroidBrainMaster.ResolvePath(gameObject2.transform.position, gameObject3.transform.position, 100);
			float num = Time.realtimeSinceStartup - realtimeSinceStartup;
			if (_sol != null)
			{
				Debug.Log($"Solution Found. Time: {num}");
			}
			else
			{
				Debug.Log($"No Solution. Time: {num}");
			}
		}
	}

	private void Update()
	{
		if (_sol != null)
		{
			for (int i = 1; i < _sol.Length; i++)
			{
				Debug.DrawLine(_sol[i - 1], _sol[i], Color.red);
			}
		}
	}
}
