using UnityEngine;

[ExecuteInEditMode]
public class TileDecal : MonoBehaviour
{
	public enum LightType
	{
		NONE,
		PANEL,
		YELLOW_NEON,
		NEON,
		NEON_FLICK
	}

	private const int CONFIG_COUNT = 11;

	private static int[,] configNumbers = new int[4, 2]
	{
		{ 0, 1 },
		{ 2, 2 },
		{ 3, 6 },
		{ 7, 10 }
	};

	public static string[] configNames = new string[11]
	{
		"glow", "flick", "yellow", "red", "purple", "blue", "green", "red flick", "purple flick", "blue flick",
		"green flick"
	};

	public string decalName;

	public bool decalEnabled = true;

	public LightType lightType1;

	public LightType lightType2;

	public int lightConfig1 = -1;

	public int lightConfig2 = -1;

	private int _activeConfig1;

	private int _activeConfig2;

	private static bool configAdded = false;

	private static Color[] _color1 = new Color[11];

	private static Color[] _color2 = new Color[11];

	private static float[] _minInt = new float[11];

	private static float[] _maxInt = new float[11];

	private static int[] _times = new int[11];

	private static int[] _timeInt = new int[11];

	private static string[] _toSet = new string[11];

	private void Awake()
	{
		if (lightType1 != LightType.NONE)
		{
			_activeConfig1 = configNumbers[(int)(lightType1 - 1), 0];
		}
		if (lightType2 != LightType.NONE)
		{
			_activeConfig2 = configNumbers[(int)(lightType2 - 1), 0];
		}
		if (!configAdded)
		{
			addConfigs();
			configAdded = true;
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (!configAdded)
		{
			addConfigs();
			configAdded = true;
		}
		if (lightType1 != LightType.NONE && lightConfig1 != -1 && _activeConfig1 != lightConfig1)
		{
			_activeConfig1 = lightConfig1;
			setRandomColor1();
			_activeConfig2 = -1;
			lightConfig2 = -1;
		}
		if (lightType2 != LightType.NONE && lightConfig2 != -1 && _activeConfig2 != lightConfig2)
		{
			_activeConfig2 = lightConfig2;
			setRandomColor2();
			_activeConfig1 = -1;
			lightConfig1 = -1;
		}
	}

	private void addConfigs()
	{
		addConfiguration(0, getColor(255, 255, 255, 255), getColor(255, 255, 255, 60), 0f, 0f, 400, 0, "_TintColor");
		addConfiguration(1, getColor(255, 255, 255, 255), getColor(255, 255, 255, 70), 100f, 500f, 1000, 100, "_TintColor");
		addConfiguration(2, getColor(255, 206, 12, 87), getColor(255, 206, 12, 37), 0f, 0f, 500, 0, "_TintColor");
		addConfiguration(3, getColor(247, 13, 13, 80), getColor(247, 13, 13, 40), 0f, 0f, 500, 0, "_TintColor");
		addConfiguration(4, getColor(135, 8, 182, 80), getColor(135, 8, 182, 40), 0f, 0f, 500, 0, "_TintColor");
		addConfiguration(5, getColor(3, 24, 226, 180), getColor(3, 24, 226, 50), 0f, 0f, 500, 0, "_TintColor");
		addConfiguration(6, getColor(0, 255, 35, 50), getColor(0, 255, 35, 30), 0f, 0f, 500, 0, "_TintColor");
		addConfiguration(7, getColor(247, 13, 13, 80), getColor(247, 13, 13, 40), 110f, 100f, 1000, 0, "_TintColor");
		addConfiguration(8, getColor(135, 8, 182, 80), getColor(135, 8, 182, 40), 110f, 100f, 1000, 0, "_TintColor");
		addConfiguration(9, getColor(3, 24, 226, 180), getColor(3, 24, 226, 50), 110f, 100f, 1000, 0, "_TintColor");
		addConfiguration(10, getColor(0, 255, 35, 50), getColor(0, 255, 35, 30), 110f, 100f, 1000, 0, "_TintColor");
	}

	private void setRandomColor1()
	{
		if (_activeConfig1 != -1)
		{
			RandomColor randomColor = base.gameObject.GetComponent(typeof(RandomColor)) as RandomColor;
			if (randomColor != null)
			{
				randomColor.color1 = _color1[_activeConfig1];
				randomColor.color2 = _color2[_activeConfig1];
				randomColor.minInterpolationVariation = _minInt[_activeConfig1];
				randomColor.maxInterpolationVariation = _maxInt[_activeConfig1];
				randomColor.timeToInterpolate = _times[_activeConfig1];
				randomColor.timeInterpolationVariation = _timeInt[_activeConfig1];
				randomColor.colorToSet = _toSet[_activeConfig1];
			}
		}
	}

	private void setRandomColor2()
	{
		if (_activeConfig2 != -1)
		{
			RandomColor randomColor = base.gameObject.GetComponent(typeof(RandomColor)) as RandomColor;
			if (lightConfig2 != -1)
			{
				_activeConfig2 = lightConfig2;
			}
			if (randomColor != null)
			{
				randomColor.color1 = _color1[_activeConfig2];
				randomColor.color2 = _color2[_activeConfig2];
				randomColor.minInterpolationVariation = _minInt[_activeConfig2];
				randomColor.maxInterpolationVariation = _maxInt[_activeConfig2];
				randomColor.timeToInterpolate = _times[_activeConfig2];
				randomColor.timeInterpolationVariation = _timeInt[_activeConfig2];
				randomColor.colorToSet = _toSet[_activeConfig2];
			}
		}
	}

	private void addConfiguration(int idx, Color c1, Color c2, float min, float max, int time, int tInt, string cSet)
	{
		_color1[idx] = c1;
		_color2[idx] = c2;
		_minInt[idx] = min;
		_maxInt[idx] = max;
		_times[idx] = time;
		_timeInt[idx] = tInt;
		_toSet[idx] = cSet;
	}

	private Color getColor(int r, int g, int b, int a)
	{
		return new Color((float)r / 255f, (float)g / 255f, (float)b / 255f, (float)a / 255f);
	}

	public void SetNextConfig(int num)
	{
		if (num == 0 && lightType1 != LightType.NONE)
		{
			int num2 = configNumbers[(int)(lightType1 - 1), 1];
			int num3 = configNumbers[(int)(lightType1 - 1), 0];
			if (lightConfig1 < num3)
			{
				lightConfig1 = num3;
			}
			else if (lightConfig1 < num2)
			{
				lightConfig1++;
			}
			else
			{
				lightConfig1 = num3;
			}
		}
		else if (num == 1 && lightType2 != LightType.NONE)
		{
			int num4 = configNumbers[(int)(lightType2 - 1), 1];
			int num5 = configNumbers[(int)(lightType2 - 1), 0];
			if (lightConfig2 < num5)
			{
				lightConfig2 = num5;
			}
			else if (lightConfig2 < num4)
			{
				lightConfig2++;
			}
			else
			{
				lightConfig2 = num5;
			}
		}
	}

	public void SetPrevConfig(int num)
	{
		if (num == 0 && lightType1 != LightType.NONE)
		{
			int num2 = configNumbers[(int)(lightType1 - 1), 1];
			int num3 = configNumbers[(int)(lightType1 - 1), 0];
			if (lightConfig1 > num3)
			{
				lightConfig1--;
			}
			else
			{
				lightConfig1 = num2;
			}
		}
		else if (num == 1 && lightType2 != LightType.NONE)
		{
			int num4 = configNumbers[(int)(lightType2 - 1), 1];
			int num5 = configNumbers[(int)(lightType2 - 1), 0];
			if (lightConfig2 > num5)
			{
				lightConfig2--;
			}
			else
			{
				lightConfig2 = num4;
			}
		}
	}

	public void ChangeConfig1(int newConfig)
	{
		if (lightType1 != LightType.NONE && lightConfig1 != -1)
		{
			lightConfig1 = newConfig;
			_activeConfig1 = newConfig;
			setRandomColor1();
		}
	}

	public void ChangeConfigColor(int newConfig)
	{
		if (lightType1 != LightType.NONE)
		{
			lightConfig1 = newConfig;
			_activeConfig1 = newConfig;
			setRandomColor1();
		}
	}
}
