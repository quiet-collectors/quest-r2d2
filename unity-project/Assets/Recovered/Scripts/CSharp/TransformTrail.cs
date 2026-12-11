using UnityEngine;

public class TransformTrail : MonoBehaviour
{
	public Material trailMaterial;

	public float width = 0.2f;

	public float dec = 0.05f;

	public int length = 9;

	public float minAngle = 5f;

	public float minDistance = 0.05f;

	public Transform tranformFollowed;

	private MeshFilter trailMesh;

	private Vector3[] point;

	private Vector3[] vertices;

	private Vector2[] uv;

	private Color[] colors;

	private int[] triangles;

	private Mesh m;

	private float deltaRot;

	private Vector3 dif1;

	private Vector3 dif2;

	private Vector3 left;

	private Vector3 right;

	private Matrix4x4 localSpaceTransform;

	private float deltaTimeDec;

	public float updateTime = 0.01f;

	private void Start()
	{
		trailMesh = base.gameObject.GetComponent(typeof(MeshFilter)) as MeshFilter;
		if (trailMesh == null)
		{
			trailMesh = base.gameObject.AddComponent(typeof(MeshFilter)) as MeshFilter;
		}
		m = new Mesh();
		m.Clear();
		point = new Vector3[length * 2];
		vertices = new Vector3[length * 2];
		colors = new Color[length * 2];
		for (int i = 0; i < length * 2; i++)
		{
			ref Vector3 reference = ref vertices[i];
			reference = new Vector3(i / 2, 0f, i % 2);
			ref Color reference2 = ref colors[i];
			reference2 = new Color(1f, 1f, 1f, 1f);
		}
		uv = new Vector2[length * 2];
		for (int j = 0; j < length * 2; j++)
		{
			ref Vector2 reference3 = ref uv[j];
			reference3 = new Vector2(0.5f, j % 2);
		}
		triangles = new int[(length - 1) * 2 * 3];
		int num = 0;
		for (int k = 0; k < (length - 1) * 2; k++)
		{
			if (k % 2 == 0)
			{
				triangles[k * 3 + 0] = num;
				triangles[k * 3 + 1] = num + 1;
				triangles[k * 3 + 2] = num + 2;
			}
			else
			{
				triangles[k * 3 + 0] = num + 2;
				triangles[k * 3 + 1] = num + 1;
				triangles[k * 3 + 2] = num;
			}
			num++;
		}
		m.vertices = vertices;
		m.colors = colors;
		m.uv = uv;
		m.triangles = triangles;
		trailMesh.mesh = m;
		Bounds bounds = trailMesh.mesh.bounds;
		Vector3 min = new Vector3(-1000f, -1000f, -1000f);
		Vector3 max = new Vector3(1000f, 1000f, 1000f);
		bounds.SetMinMax(min, max);
		MeshRenderer meshRenderer = base.gameObject.GetComponent(typeof(MeshRenderer)) as MeshRenderer;
		if (meshRenderer == null)
		{
			meshRenderer = base.gameObject.AddComponent(typeof(MeshRenderer)) as MeshRenderer;
		}
		if ((bool)trailMaterial)
		{
			meshRenderer.material = trailMaterial;
		}
		ref Vector3 reference4 = ref left;
		reference4 = new Vector3(width, 0f, 0f);
		ref Vector3 reference5 = ref right;
		reference5 = new Vector3(0f - width, 0f, 0f);
	}

	private void LateUpdate()
	{
	}

	private void FixedUpdate()
	{
		if (!(tranformFollowed == null))
		{
			base.transform.position = tranformFollowed.position;
			base.transform.rotation = tranformFollowed.rotation;
			deltaTimeDec = Time.deltaTime * dec;
			for (int num = length * 2 - 1; num > 2; num--)
			{
				dif1 = point[num - 2] + (point[num - 3] - point[num - 2]) * (1f - deltaTimeDec);
				dif2 = point[num - 2] + (point[num - 3] - point[num - 2]) * deltaTimeDec;
				ref Vector3 reference = ref point[num - 2];
				reference = dif2;
				ref Vector3 reference2 = ref point[num - 3];
				reference2 = dif1;
			}
			ref Vector3 reference3 = ref point[0];
			reference3 = base.transform.position + base.transform.rotation * left;
			ref Vector3 reference4 = ref point[1];
			reference4 = base.transform.position + base.transform.rotation * right;
			localSpaceTransform = base.transform.worldToLocalMatrix;
			for (int i = 0; i < length * 2; i++)
			{
				ref Vector3 reference5 = ref vertices[i];
				reference5 = localSpaceTransform.MultiplyPoint(point[i]);
			}
			m.vertices = vertices;
			trailMesh.mesh = m;
			for (int num2 = length * 2 - 1; num2 > 2; num2--)
			{
				ref Vector3 reference6 = ref point[num2];
				reference6 = point[num2 - 2];
				ref Vector3 reference7 = ref point[num2 - 1];
				reference7 = point[num2 - 3];
			}
		}
	}

	public void Begin()
	{
		for (int i = 0; i < length; i++)
		{
			ref Vector3 reference = ref vertices[i * 2 + 0];
			reference = base.transform.position + base.transform.rotation * left;
			ref Vector3 reference2 = ref vertices[i * 2 + 1];
			reference2 = base.transform.position + base.transform.rotation * right;
		}
		m.vertices = vertices;
		m.uv = uv;
		m.triangles = triangles;
		trailMesh.mesh = m;
		trailMesh.GetComponent<Renderer>().enabled = true;
	}

	public void End()
	{
		trailMesh.GetComponent<Renderer>().enabled = false;
	}
}
