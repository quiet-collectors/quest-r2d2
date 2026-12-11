using UnityEngine;

public class ChangeUV : MonoBehaviour
{
	public float tilingX = 1f;

	public float tilingY = 1f;

	public float offsetX;

	public float offsetY;

	private void Start()
	{
		MeshFilter meshFilter = (MeshFilter)GetComponent(typeof(MeshFilter));
		Vector2[] uv = meshFilter.mesh.uv;
		for (int i = 0; i < uv.Length; i++)
		{
			ref Vector2 reference = ref uv[i];
			reference = new Vector2(uv[i].x * tilingX + offsetX, uv[i].y * tilingY + offsetY);
		}
		meshFilter.mesh.uv = uv;
	}
}
