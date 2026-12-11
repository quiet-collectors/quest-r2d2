using UnityEngine;

[ExecuteInEditMode]
public class TileFloorBorderWall : MonoBehaviour
{
	public bool useNegativeVOffsets;

	public string borderName;

	public bool borderEnabled = true;

	public int textureFlavor;

	public int flavorsPerRow = 2;

	public int flavorsPerCol = 2;

	public Mesh originalMesh;

	private int _prevTextureFlavor;

	private MeshFilter _mf;

	private void Start()
	{
		setUVs();
	}

	private void Update()
	{
		if (!Application.isPlaying && _prevTextureFlavor != textureFlavor)
		{
			setUVs();
		}
	}

	private void setUVs()
	{
#if UNITY_EDITOR
		if (UnityEditor.BuildPipeline.isBuildingPlayer) return;
#endif
		if (originalMesh == null)
		{
			Debug.Log("originalMesh of " + base.gameObject.name + "(" + base.gameObject.transform.parent.gameObject.name + ") is null");
			return;
		}
		textureFlavor %= flavorsPerCol * flavorsPerRow;
		int num = textureFlavor / flavorsPerCol;
		int num2 = textureFlavor % flavorsPerCol;
		float num3 = (float)num2 * (1f / (float)flavorsPerCol);
		float num4 = (float)num * (1f / (float)flavorsPerRow) * (float)((!useNegativeVOffsets) ? 1 : (-1));
		if (_mf == null)
		{
			_mf = GetComponent(typeof(MeshFilter)) as MeshFilter;
		}
		Vector2[] array = new Vector2[originalMesh.uv.Length];
		for (int i = 0; i < array.Length; i++)
		{
			ref Vector2 reference = ref array[i];
			reference = new Vector2(originalMesh.uv[i].x + num3, originalMesh.uv[i].y + num4);
		}
		_mf.mesh = originalMesh;
		_mf.mesh.uv = array;
		_mf.mesh.name = "Custom Mesh";
		_prevTextureFlavor = textureFlavor;
	}
}
