using UnityEngine;

[ExecuteInEditMode]
public class LaserBarGlow : MonoBehaviour
{
	public enum LightType
	{
		BLUE,
		RED
	}

	private const int CONFIG_COUNT = 2;

	public LightType lightType;

	private int _activeConfig;

	private static bool configAdded = false;

	private static Color[] _color1 = new Color[2];

	private static Color[] _color2 = new Color[2];

	private static float[] _minInt = new float[2];

	private static float[] _maxInt = new float[2];

	private static int[] _times = new int[2];

	private static int[] _timeInt = new int[2];

	private static string[] _toSet = new string[2];

	private void Start()
	{
		if (!configAdded)
		{
			addConfigs();
			configAdded = true;
		}
	}

	private void Update()
	{
	}

	private void setRandomColor()
	{
		RandomColor randomColor = base.gameObject.GetComponent(typeof(RandomColor)) as RandomColor;
		if (randomColor != null)
		{
			randomColor.color1 = _color1[_activeConfig];
			randomColor.color2 = _color2[_activeConfig];
			randomColor.minInterpolationVariation = _minInt[_activeConfig];
			randomColor.maxInterpolationVariation = _maxInt[_activeConfig];
			randomColor.timeToInterpolate = _times[_activeConfig];
			randomColor.timeInterpolationVariation = _timeInt[_activeConfig];
			randomColor.colorToSet = _toSet[_activeConfig];
		}
	}

	private void addConfigs()
	{
		addConfiguration(0, getColor(0, 60, 130, 17), getColor(0, 60, 130, 25), 0f, 0f, 300, 0, "_TintColor");
		addConfiguration(1, getColor(255, 0, 0, 10), getColor(255, 0, 0, 8), 0f, 0f, 300, 0, "_TintColor");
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

	public void SetLightColor(LightType lt)
	{
		_activeConfig = (int)lt;
		setRandomColor();
	}
}
