using UnityEngine;

public class Checkpoint : MonoBehaviour
{
	public void OnDrawGizmos()
	{
		Vector3 position = base.gameObject.transform.position;
		Vector3 size = new Vector3(1f, 1f, 1f);
		Gizmos.DrawCube(position, size);
	}
}
