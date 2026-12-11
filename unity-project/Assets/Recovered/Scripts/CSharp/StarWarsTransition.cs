using UnityEngine;

public class StarWarsTransition : Tweenable
{
	private Texture2D screenTex;

	private bool trans;

	private Material mat;

	private GameObject plane;

	private Mesh transitionMesh;

	public event TransitionHandler TransitionFinished;

	public event TransitionHandler TransitionStarted;

	public event TransitionHandler NewRoomReady;

	private void Awake()
	{
		Object.DontDestroyOnLoad(this);
	}

	private System.Collections.IEnumerator Start()
	{
		t = new Tween(this, None.easeNone, 0f, 0.5f, 1.5f, useSeconds: true);
		Debug.Log("transition starts here");
		plane = new GameObject("plane");
		Mesh mesh = transitionMesh = new Mesh();
		MeshFilter filter = plane.AddComponent<MeshFilter>();
		MeshRenderer display = plane.AddComponent<MeshRenderer>();
		display.enabled = false;
		Vector3[] vertices = new Vector3[4]
		{
			screenPos(0f, 0f),
			screenPos(Screen.width, 0f),
			screenPos(0f, Screen.height),
			screenPos(Screen.width, Screen.height)
		};
		Vector2[] uv = new Vector2[4]
		{
			getUv(0f, 0f),
			getUv(1f, 0f),
			getUv(0f, 1f),
			getUv(1f, 1f)
		};
		int[] triangles = new int[6] { 0, 2, 3, 0, 3, 1 };
		mesh.vertices = vertices;
		mesh.normals = new Vector3[4];
		mesh.uv = transitionUV();
		mesh.uv2 = uv;
		mesh.triangles = triangles;
		mesh.RecalculateNormals();
		filter.sharedMesh = mesh;
		yield return new WaitForEndOfFrame();
		TakeSnapshot();
		if (this.NewRoomReady != null)
		{
			this.NewRoomReady(this);
		}
		setMaterial();
		plane.transform.parent = base.transform;
		plane.transform.localScale = Vector3.one;
		display.enabled = true;
		Invoke("start", 4f);
	}

	public override void onMotionStarted(Tween tween)
	{
		if (this.TransitionStarted != null)
		{
			this.TransitionStarted(this);
		}
	}

	public override void onMotionChanged(Tween tween)
	{
		if (mat == null)
		{
			setMaterial();
		}
		Material material = mat;
		Vector2 vector = new Vector2(value, 0f);
		material.SetTextureOffset("_AlphaTex", vector);
	}

	public override void onMotionFinished(Tween tween)
	{
		Material material = mat;
		Vector2 vector = new Vector2(0f - value, 0f);
		material.SetTextureOffset("_AlphaTex", vector);
		if (this.TransitionFinished != null)
		{
			this.TransitionFinished(this);
		}
		Object.Destroy(this);
	}

	private void Update()
	{
		update();
	}

	private void setMaterial()
	{
		Shader shader = Resources.Load<Shader>("QuestImageEffects/TransitionPlane");
		mat = new Material(shader);
		mat.SetTexture("_MainTex", screenTex);
		mat.SetTexture("_AlphaTex", Resources.Load<Texture2D>("TransitionTransparency"));
		mat.SetColor("_Color", Color.white);
		mat.SetTextureOffset("_AlphaTex", new Vector2(t.begin, 0f));
		plane.GetComponent<MeshRenderer>().sharedMaterial = mat;
	}

	private void OnDestroy()
	{
		if (mat) Destroy(mat);
		if (screenTex) Destroy(screenTex);
		if (transitionMesh) Destroy(transitionMesh);
		if (plane) Destroy(plane);
	}

	private Vector3 screenPos(float posX, float posY)
	{
		Camera obj = base.GetComponent<Camera>();
		Vector3 position = new Vector3(posX, posY, base.GetComponent<Camera>().nearClipPlane + 1f);
		return obj.ScreenToWorldPoint(position);
	}

	private Vector2 getUv(float x, float y)
	{
		return new Vector2(x, y);
	}

	private Vector2[] transitionUV()
	{
		int num = Random.RandomRange(0, 7);
		Vector2[] result = new Vector2[0];
		float num2 = 0.53f;
		float x = 1f - (1f - num2) / 2f;
		switch (num)
		{
		case 0:
			result = new Vector2[4]
			{
				getUv(num2, 0f),
				getUv(1f, 0f),
				getUv(num2, 1f),
				getUv(1f, 1f)
			};
			t.begin = 0f;
			t.finish = -0.5f;
			break;
		case 1:
			result = new Vector2[4]
			{
				getUv(1f, 0f),
				getUv(num2, 0f),
				getUv(1f, 1f),
				getUv(num2, 1f)
			};
			t.begin = 0f;
			t.finish = -0.5f;
			break;
		case 2:
			result = new Vector2[4]
			{
				getUv(num2, 1f),
				getUv(num2, 0f),
				getUv(1f, 1f),
				getUv(1f, 0f)
			};
			t.begin = 0f;
			t.finish = -0.5f;
			break;
		case 3:
			result = new Vector2[4]
			{
				getUv(1f, 0f),
				getUv(1f, 1f),
				getUv(num2, 0f),
				getUv(num2, 1f)
			};
			t.begin = 0f;
			t.finish = -0.5f;
			break;
		case 4:
			result = new Vector2[4]
			{
				getUv(num2, 0.5f),
				getUv(x, 0f),
				getUv(x, 1f),
				getUv(1f, 0.5f)
			};
			t.begin = 0f;
			t.finish = -0.5f;
			break;
		case 5:
			result = new Vector2[4]
			{
				getUv(x, 1f),
				getUv(1f, 0.5f),
				getUv(x, 0f),
				getUv(num2, 0.5f)
			};
			t.begin = 0f;
			t.finish = -0.5f;
			break;
		case 6:
			result = new Vector2[4]
			{
				getUv(x, 1f),
				getUv(num2, 0.5f),
				getUv(num2, 0.5f),
				getUv(x, 0f)
			};
			t.begin = 0f;
			t.finish = -0.3f;
			break;
		}
		return result;
	}

	public void TakeSnapshot()
	{
		screenTex = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, mipChain: false);
		Texture2D texture2D = screenTex;
		Rect source = new Rect(0f, 0f, Screen.width, Screen.height);
		texture2D.ReadPixels(source, 0, 0, recalculateMipMaps: false);
		screenTex.wrapMode = TextureWrapMode.Clamp;
		screenTex.anisoLevel = 10;
		screenTex.filterMode = FilterMode.Trilinear;
		screenTex.Apply();
	}
}
