using UnityEngine;

public class Lightsaber : MonoBehaviour
{
	private const float updateTime = 0.015f;

	public SaberMaterials defaultMaterial;

	public float largoMax = 1f;

	public float largo = 1f;

	public float radio = 0.1f;

	public bool generateTrail = true;

	public float thickness;

	public Material[] saberMaterials;

	public int haloCount = 2;

	private bool generateTrailPrev;

	private int trail = 10;

	private int prevCount = 2;

	private int interpolationCount = 3;

	private int count = 2;

	[HideInInspector]
	public MeshFilter lightsaberFilter;

	private Mesh lightsaberMesh;

	private Vector3[] corner = new Vector3[10];

	private Vector3[] positions;

	private Quaternion[] rotations;

	private Vector3[] finalPositions;

	private Quaternion[] finalRotations;

	private Vector3[] vertex;

	private Vector3[] point;

	private int[] index;

	private Vector3[] normal;

	private Vector2[] uv;

	private Color[] color;

	private MeshRenderer mRenderer;

	private Matrix4x4 localSpaceTransform;

	private float deltaTimeDec;

	private GameObject[] haloGo;

	private HaloGenerator[] halo;

	public bool turnSaber;

	public Light saberLight;

	private float time = 0.015f;

	private float dif;

	private int place;

	private Vector3 tmp;

	private void Start()
	{
		CreateLightSaber();
		turnSaber = true;
		GenerateLightsaber();
	}

	public void DestroyLightsabers()
	{
		Component[] componentsInChildren = base.gameObject.GetComponentsInChildren(typeof(HaloGenerator));
		int num = componentsInChildren.Length;
		for (int i = 0; i < num; i++)
		{
			Component component = componentsInChildren[i];
			Object.Destroy(component.gameObject);
		}
	}

	public void CreateLightSaber()
	{
		generateTrailPrev = generateTrail;
		lightsaberFilter = base.gameObject.GetComponent(typeof(MeshFilter)) as MeshFilter;
		if (lightsaberFilter == null)
		{
			lightsaberFilter = base.gameObject.AddComponent(typeof(MeshFilter)) as MeshFilter;
		}
		count = prevCount * (interpolationCount + 1) + 1;
		positions = new Vector3[prevCount + 1 + 2];
		rotations = new Quaternion[prevCount + 1];
		finalPositions = new Vector3[count];
		finalRotations = new Quaternion[count];
		trail = count;
		for (int i = 0; i < prevCount + 1; i++)
		{
			ref Quaternion reference = ref rotations[i];
			reference = Quaternion.identity;
		}
		haloGo = new GameObject[haloCount * 2];
		halo = new HaloGenerator[haloCount * 2];
		float num = (float)(-haloCount) * thickness;
		for (int j = 0; j < haloCount * 2; j++)
		{
			haloGo[j] = new GameObject("Halo" + j);
			haloGo[j].transform.parent = base.transform;
			haloGo[j].transform.position = base.transform.position;
			haloGo[j].transform.rotation = base.transform.rotation;
			haloGo[j].transform.localScale = base.transform.localScale;
			halo[j] = haloGo[j].AddComponent(typeof(HaloGenerator)) as HaloGenerator;
			if (num == 0f)
			{
				num += thickness;
			}
			halo[j].thickness = num;
			num += thickness;
			halo[j].lightsaber = base.gameObject;
			halo[j].lightsaberMaterial = saberMaterials[(int)defaultMaterial];
		}
		lightsaberMesh = new Mesh();
		lightsaberMesh.Clear();
		point = new Vector3[trail * 6 + 4];
		vertex = new Vector3[trail * 6 + 4];
		normal = new Vector3[trail * 6 + 4];
		color = new Color[trail * 6 + 4];
		uv = new Vector2[trail * 6 + 4];
		index = new int[(trail - 1) * 12 * 3 + 48];
		for (int k = 0; k < trail; k++)
		{
			ref Vector3 reference2 = ref vertex[k * 6 + 0];
			reference2 = new Vector3(0f - radio, 0f, 0f);
			ref Vector3 reference3 = ref vertex[k * 6 + 1];
			reference3 = new Vector3(0f, 0f - radio, 0f);
			ref Vector3 reference4 = ref vertex[k * 6 + 2];
			reference4 = new Vector3(radio, 0f, 0f);
			ref Vector3 reference5 = ref vertex[k * 6 + 3];
			reference5 = new Vector3(radio, largoMax, 0f);
			ref Vector3 reference6 = ref vertex[k * 6 + 4];
			reference6 = new Vector3(0f, largoMax + radio, 0f);
			ref Vector3 reference7 = ref vertex[k * 6 + 5];
			reference7 = new Vector3(0f - radio, largoMax, 0f);
			ref Vector3 reference8 = ref normal[k * 6 + 0];
			reference8 = new Vector3(-1f, -1f, 0f);
			ref Vector3 reference9 = ref normal[k * 6 + 1];
			reference9 = new Vector3(0f, -1f, 0f);
			ref Vector3 reference10 = ref normal[k * 6 + 2];
			reference10 = new Vector3(1f, -1f, 0f);
			ref Vector3 reference11 = ref normal[k * 6 + 3];
			reference11 = new Vector3(1f, 1f, 0f);
			ref Vector3 reference12 = ref normal[k * 6 + 4];
			reference12 = new Vector3(0f, 1f, 0f);
			ref Vector3 reference13 = ref normal[k * 6 + 5];
			reference13 = new Vector3(-1f, 1f, 0f);
			ref Color reference14 = ref color[k * 6 + 0];
			reference14 = Color.white;
			ref Color reference15 = ref color[k * 6 + 1];
			reference15 = Color.white;
			ref Color reference16 = ref color[k * 6 + 2];
			reference16 = Color.white;
			ref Color reference17 = ref color[k * 6 + 3];
			reference17 = Color.white;
			ref Color reference18 = ref color[k * 6 + 4];
			reference18 = Color.white;
			ref Color reference19 = ref color[k * 6 + 5];
			reference19 = Color.white;
			ref Vector2 reference20 = ref uv[k * 6 + 0];
			reference20 = new Vector2(0f, 0f);
			ref Vector2 reference21 = ref uv[k * 6 + 1];
			reference21 = new Vector2(0f, 0f);
			ref Vector2 reference22 = ref uv[k * 6 + 2];
			reference22 = new Vector2(0f, 0f);
			ref Vector2 reference23 = ref uv[k * 6 + 3];
			reference23 = new Vector2(0f, 0f);
			ref Vector2 reference24 = ref uv[k * 6 + 4];
			reference24 = new Vector2(0f, 0f);
			ref Vector2 reference25 = ref uv[k * 6 + 5];
			reference25 = new Vector2(0f, 0f);
		}
		ref Vector3 reference26 = ref vertex[trail * 6 + 0];
		reference26 = new Vector3(0f, largoMax, 0f - radio);
		ref Vector3 reference27 = ref vertex[trail * 6 + 1];
		reference27 = new Vector3(0f, 0f, 0f - radio);
		ref Vector3 reference28 = ref normal[trail * 6 + 0];
		reference28 = new Vector3(0f, 0f, -1f);
		ref Vector3 reference29 = ref normal[trail * 6 + 1];
		reference29 = new Vector3(0f, 0f, -1f);
		ref Vector3 reference30 = ref vertex[trail * 6 + 2];
		reference30 = new Vector3(0f, largoMax, radio);
		ref Vector3 reference31 = ref vertex[trail * 6 + 3];
		reference31 = new Vector3(0f, 0f, radio);
		ref Vector3 reference32 = ref normal[trail * 6 + 2];
		reference32 = new Vector3(0f, 0f, 1f);
		ref Vector3 reference33 = ref normal[trail * 6 + 3];
		reference33 = new Vector3(0f, 0f, 1f);
		int num2 = (trail - 1) * 12 * 3;
		int num3 = trail * 6;
		index[num2 + 0] = num3 + 0;
		index[num2 + 3] = num3 + 1;
		index[num2 + 6] = num3 + 1;
		index[num2 + 1] = 4;
		index[num2 + 4] = num3 + 0;
		index[num2 + 7] = 3;
		index[num2 + 2] = 3;
		index[num2 + 5] = 3;
		index[num2 + 8] = 2;
		index[num2 + 9] = num3 + 1;
		index[num2 + 12] = 5;
		index[num2 + 15] = 5;
		index[num2 + 10] = 2;
		index[num2 + 13] = 4;
		index[num2 + 16] = num3 + 0;
		index[num2 + 11] = 1;
		index[num2 + 14] = num3 + 0;
		index[num2 + 17] = num3 + 1;
		index[num2 + 18] = 5;
		index[num2 + 21] = 0;
		index[num2 + 19] = num3 + 1;
		index[num2 + 22] = num3 + 1;
		index[num2 + 20] = 0;
		index[num2 + 23] = 1;
		num2 += 24;
		index[num2 + 0] = num3 - 2;
		index[num2 + 3] = num3 - 3;
		index[num2 + 6] = num3 - 3;
		index[num2 + 2] = num3 + 2;
		index[num2 + 5] = num3 + 2;
		index[num2 + 8] = num3 + 3;
		index[num2 + 1] = num3 - 3;
		index[num2 + 4] = num3 + 3;
		index[num2 + 7] = num3 - 4;
		index[num2 + 9] = num3 - 4;
		index[num2 + 12] = num3 - 2;
		index[num2 + 15] = num3 + 2;
		index[num2 + 11] = num3 + 3;
		index[num2 + 14] = num3 - 1;
		index[num2 + 17] = num3 - 1;
		index[num2 + 10] = num3 - 5;
		index[num2 + 13] = num3 + 2;
		index[num2 + 16] = num3 - 6;
		index[num2 + 18] = num3 + 2;
		index[num2 + 21] = num3 + 3;
		index[num2 + 20] = num3 - 6;
		index[num2 + 23] = num3 - 6;
		index[num2 + 19] = num3 + 3;
		index[num2 + 22] = num3 - 5;
		num2 = 0;
		int num4 = 6;
		for (int l = 0; l < trail - 1; l++)
		{
			for (int m = 0; m < num4; m++)
			{
				index[num2 + 0] = (l + 0) * num4 + m + 0;
				index[num2 + 1] = (l + 0) * num4 + (m + 1) % 6;
				index[num2 + 2] = (l + 1) * num4 + m + 0;
				index[num2 + 3] = (l + 0) * num4 + (m + 1) % 6;
				index[num2 + 4] = (l + 1) * num4 + (m + 1) % 6;
				index[num2 + 5] = (l + 1) * num4 + m + 0;
				num2 += 6;
			}
		}
		lightsaberMesh.vertices = vertex;
		lightsaberMesh.colors = color;
		lightsaberMesh.uv = uv;
		lightsaberMesh.normals = normal;
		lightsaberMesh.triangles = index;
		lightsaberMesh.RecalculateBounds();
		lightsaberMesh.RecalculateNormals();
		lightsaberFilter.mesh = lightsaberMesh;
		ref Vector3 reference34 = ref corner[0];
		reference34 = Vector3.left * radio;
		ref Vector3 reference35 = ref corner[1];
		reference35 = Vector3.down * radio;
		ref Vector3 reference36 = ref corner[2];
		reference36 = Vector3.right * radio;
		ref Vector3 reference37 = ref corner[3];
		reference37 = Vector3.right * radio + Vector3.up * largoMax;
		ref Vector3 reference38 = ref corner[4];
		reference38 = Vector3.up * (largoMax + radio);
		ref Vector3 reference39 = ref corner[5];
		reference39 = Vector3.left * radio + Vector3.up * largoMax;
		ref Vector3 reference40 = ref corner[7];
		reference40 = Vector3.back * radio;
		ref Vector3 reference41 = ref corner[6];
		reference41 = Vector3.back * radio + Vector3.up * largoMax;
		ref Vector3 reference42 = ref corner[9];
		reference42 = Vector3.forward * radio;
		ref Vector3 reference43 = ref corner[8];
		reference43 = Vector3.forward * radio + Vector3.up * largoMax;
		for (int n = 0; n < prevCount + 2; n++)
		{
			ref Vector3 reference44 = ref positions[n];
			reference44 = base.transform.position;
		}
		for (int num5 = 0; num5 < prevCount; num5++)
		{
			ref Quaternion reference45 = ref rotations[num5];
			reference45 = base.transform.rotation;
		}
		for (int num6 = 0; num6 < count; num6++)
		{
			ref Vector3 reference46 = ref finalPositions[num6];
			reference46 = base.transform.position;
		}
		for (int num7 = 0; num7 < count; num7++)
		{
			ref Quaternion reference47 = ref finalRotations[num7];
			reference47 = base.transform.rotation;
		}
	}

	private Vector3 CubicInterpolate(Vector3 v0, Vector3 v1, Vector3 v2, Vector3 v3, float mu)
	{
		float num = mu * mu;
		float num2 = v3.x - v2.x - v0.x + v1.x;
		float num3 = v0.x - v1.x - num2;
		float num4 = v2.x - v0.x;
		float x = v1.x;
		Vector3 result = default(Vector3);
		result.x = num2 * mu * num + num3 * num + num4 * mu + x;
		num2 = v3.y - v2.y - v0.y + v1.y;
		num3 = v0.y - v1.y - num2;
		num4 = v2.y - v0.y;
		x = v1.y;
		result.y = num2 * mu * num + num3 * num + num4 * mu + x;
		num2 = v3.z - v2.z - v0.z + v1.z;
		num3 = v0.z - v1.z - num2;
		num4 = v2.z - v0.z;
		x = v1.z;
		result.z = num2 * mu * num + num3 * num + num4 * mu + x;
		return result;
	}

	private void GenerateTrail()
	{
		time += Time.deltaTime;
		if (!(time > 0.015f))
		{
			return;
		}
		time -= 0.015f;
		for (int num = prevCount + 1; num > 1; num--)
		{
			ref Vector3 reference = ref positions[num];
			reference = positions[num - 1];
		}
		for (int num2 = prevCount; num2 > 0; num2--)
		{
			ref Quaternion reference2 = ref rotations[num2];
			reference2 = rotations[num2 - 1];
		}
		ref Vector3 reference3 = ref positions[1];
		reference3 = base.transform.position;
		ref Vector3 reference4 = ref positions[0];
		reference4 = positions[1] - (positions[2] - positions[1]) * 0.25f + (positions[3] - positions[2]) * 0.75f;
		ref Vector3 reference5 = ref positions[prevCount + 2];
		reference5 = positions[prevCount + 1] + (positions[prevCount + 1] - positions[prevCount + 0]) / 2f - (positions[2] - positions[1]) / 2f;
		ref Quaternion reference6 = ref rotations[0];
		reference6 = base.transform.rotation;
		dif = 1f / (float)(interpolationCount + 1);
		for (int i = 1; i < prevCount + 1; i++)
		{
			for (int j = 0; j < interpolationCount + 1; j++)
			{
				place = (i - 1) * (interpolationCount + 1) + j;
				ref Vector3 reference7 = ref finalPositions[place];
				reference7 = CubicInterpolate(positions[i - 1], positions[i - 0], positions[i + 1], positions[i + 2], dif * (float)j);
			}
		}
		ref Vector3 reference8 = ref finalPositions[count - 1];
		reference8 = positions[prevCount + 1];
		ref Quaternion reference9 = ref finalRotations[count - 1];
		reference9 = rotations[prevCount];
		for (int k = 0; k < prevCount; k++)
		{
			for (int l = 0; l < interpolationCount + 1; l++)
			{
				place = k * (interpolationCount + 1) + l;
				ref Quaternion reference10 = ref finalRotations[place];
				reference10 = Quaternion.Slerp(rotations[k], rotations[k + 1], dif * (float)l);
			}
		}
	}

	public void GenerateLightsaber()
	{
		if (lightsaberMesh == null)
		{
			DestroyLightsabers();
			CreateLightSaber();
			turnSaber = true;
		}
		for (int i = 0; i < count; i++)
		{
			ref Vector3 reference = ref point[i * 6 + 0];
			reference = finalPositions[i] + finalRotations[i] * corner[0];
			ref Vector3 reference2 = ref point[i * 6 + 1];
			reference2 = finalPositions[i] + finalRotations[i] * corner[1];
			ref Vector3 reference3 = ref point[i * 6 + 2];
			reference3 = finalPositions[i] + finalRotations[i] * corner[2];
			tmp.x = corner[3].x;
			tmp.y = corner[3].y * largo;
			tmp.z = corner[3].z;
			ref Vector3 reference4 = ref point[i * 6 + 3];
			reference4 = finalPositions[i] + finalRotations[i] * tmp;
			ref Vector3 reference5 = ref point[i * 6 + 4];
			reference5 = finalPositions[i] + finalRotations[i] * corner[4] * largo;
			tmp.x = corner[5].x;
			tmp.y = corner[5].y * largo;
			tmp.z = corner[5].z;
			ref Vector3 reference6 = ref point[i * 6 + 5];
			reference6 = finalPositions[i] + finalRotations[i] * tmp;
		}
		tmp.x = corner[6].x;
		tmp.y = corner[6].y * largo;
		tmp.z = corner[6].z;
		ref Vector3 reference7 = ref point[count * 6 + 0];
		reference7 = finalPositions[0] + finalRotations[0] * tmp;
		ref Vector3 reference8 = ref point[count * 6 + 1];
		reference8 = finalPositions[0] + finalRotations[0] * corner[7];
		tmp.x = corner[8].x;
		tmp.y = corner[8].y * largo;
		tmp.z = corner[8].z;
		ref Vector3 reference9 = ref point[count * 6 + 2];
		reference9 = finalPositions[count - 1] + finalRotations[count - 1] * tmp;
		ref Vector3 reference10 = ref point[count * 6 + 3];
		reference10 = finalPositions[count - 1] + finalRotations[count - 1] * corner[9];
		localSpaceTransform = base.transform.worldToLocalMatrix;
		for (int j = 0; j < count; j++)
		{
			ref Vector3 reference11 = ref vertex[j * 6 + 0];
			reference11 = localSpaceTransform.MultiplyPoint(point[j * 6 + 0]);
			ref Vector3 reference12 = ref vertex[j * 6 + 1];
			reference12 = localSpaceTransform.MultiplyPoint(point[j * 6 + 1]);
			ref Vector3 reference13 = ref vertex[j * 6 + 2];
			reference13 = localSpaceTransform.MultiplyPoint(point[j * 6 + 2]);
			ref Vector3 reference14 = ref vertex[j * 6 + 3];
			reference14 = localSpaceTransform.MultiplyPoint(point[j * 6 + 3]);
			ref Vector3 reference15 = ref vertex[j * 6 + 4];
			reference15 = localSpaceTransform.MultiplyPoint(point[j * 6 + 4]);
			ref Vector3 reference16 = ref vertex[j * 6 + 5];
			reference16 = localSpaceTransform.MultiplyPoint(point[j * 6 + 5]);
		}
		ref Vector3 reference17 = ref vertex[count * 6 + 0];
		reference17 = localSpaceTransform.MultiplyPoint(point[count * 6 + 0]);
		ref Vector3 reference18 = ref vertex[count * 6 + 1];
		reference18 = localSpaceTransform.MultiplyPoint(point[count * 6 + 1]);
		ref Vector3 reference19 = ref vertex[count * 6 + 2];
		reference19 = localSpaceTransform.MultiplyPoint(point[count * 6 + 2]);
		ref Vector3 reference20 = ref vertex[count * 6 + 3];
		reference20 = localSpaceTransform.MultiplyPoint(point[count * 6 + 3]);
		lightsaberMesh.vertices = vertex;
		lightsaberFilter.mesh = lightsaberMesh;
		lightsaberMesh.RecalculateNormals();
		for (int k = 0; k < halo.Length; k++)
		{
			if (halo[k] != null)
			{
				halo[k].SetMesh();
			}
		}
	}

	private void Update()
	{
		if (generateTrail != generateTrailPrev)
		{
			if (generateTrail)
			{
				for (int i = 0; i < prevCount + 2; i++)
				{
					ref Vector3 reference = ref positions[i];
					reference = base.transform.position;
				}
				for (int j = 0; j < prevCount; j++)
				{
					ref Quaternion reference2 = ref rotations[j];
					reference2 = base.transform.rotation;
				}
			}
			else
			{
				for (int k = 0; k < prevCount + 2; k++)
				{
					ref Vector3 reference3 = ref positions[k];
					reference3 = base.transform.position;
				}
				for (int l = 0; l < prevCount; l++)
				{
					ref Quaternion reference4 = ref rotations[l];
					reference4 = base.transform.rotation;
				}
				time = 0.015f;
				GenerateTrail();
			}
			generateTrailPrev = generateTrail;
		}
		if (generateTrail)
		{
			GenerateTrail();
		}
		else
		{
			for (int m = 0; m < count; m++)
			{
				ref Vector3 reference5 = ref finalPositions[m];
				reference5 = base.transform.position;
			}
			for (int n = 0; n < count; n++)
			{
				ref Quaternion reference6 = ref finalRotations[n];
				reference6 = base.transform.rotation;
			}
		}
		GenerateLightsaber();
		if (turnSaber)
		{
			if (largo > 0f)
			{
				EnableRenderers(value: true);
			}
			largo += 0.1f;
			if (largo > largoMax)
			{
				largo = largoMax;
			}
		}
		else
		{
			largo -= 0.05f;
			if (largo < 0f)
			{
				largo = 0f;
				EnableRenderers(value: false);
			}
		}
	}

	private void EnableRenderers(bool value)
	{
		base.GetComponent<Renderer>().enabled = value;
		for (int i = 0; i < halo.Length; i++)
		{
			if (halo[i] != null)
			{
				halo[i].GetComponent<Renderer>().enabled = value;
			}
		}
	}

	public void SetSaberMaterial(SaberMaterials type)
	{
		for (int i = 0; i < haloCount * 2; i++)
		{
			halo[i].SetMaterial(saberMaterials[(int)type]);
		}
		defaultMaterial = type;
		saberLight.color = saberMaterials[(int)type].color;
	}
}
