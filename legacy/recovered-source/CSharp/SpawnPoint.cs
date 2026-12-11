using UnityEngine;

[ExecuteInEditMode]
public class SpawnPoint : MonoBehaviour
{
	private void Start()
	{
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.blue;
		Vector3 position = base.transform.position;
		Vector3 size = new Vector3(0.2f, 1f, 0.2f);
		Gizmos.DrawCube(position, size);
	}
}
