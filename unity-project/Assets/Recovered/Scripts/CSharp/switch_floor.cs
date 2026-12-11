using System.Collections.Generic;
using UnityEngine;

public class switch_floor : MonoBehaviour
{
	public int config = -1;

	private static List<string> unique = new List<string>();

	private static List<Color> color1 = new List<Color>();

	private static List<Color> color2 = new List<Color>();

	private static List<float> minInt = new List<float>();

	private static List<float> maxInt = new List<float>();

	private static List<int> times = new List<int>();

	private static List<int> timeInt = new List<int>();

	private static List<string> toSet = new List<string>();

	private uint activeConfig;

	private void Awake()
	{
		AddConfiguration(getColor(84, 0, 0, 165), getColor(82, 11, 11, 255), 0f, 0f, 300, 0, "_TintColor");
		AddConfiguration(getColor(214, 90, 3, 67), getColor(214, 108, 3, 84), 0f, 0f, 300, 0, "_TintColor");
		AddConfiguration(getColor(17, 255, 8, 165), getColor(17, 255, 8, 180), 0f, 0f, 300, 0, "_TintColor");
		AddConfiguration(getColor(11, 82, 126, 50), getColor(11, 82, 129, 90), 0f, 0f, 300, 0, "_TintColor");
		AddConfiguration(getColor(84, 0, 0, 50), getColor(82, 11, 11, 155), 0f, 0f, 300, 0, "_TintColor");
	}

	private void Start()
	{
		if (config != -1)
		{
			activeConfig = (uint)config;
		}
		SetConfiguration(activeConfig);
	}

	private void AddConfiguration(Color c1, Color c2, float min, float max, int time, int tInt, string cSet)
	{
		string item = c1.ToString() + c2.ToString() + min + max + time + tInt + cSet;
		if (unique.IndexOf(item) == -1)
		{
			color1.Add(c1);
			color2.Add(c2);
			minInt.Add(min);
			maxInt.Add(max);
			times.Add(time);
			timeInt.Add(tInt);
			toSet.Add(cSet);
			unique.Add(item);
		}
	}

	public void SetConfiguration(uint config)
	{
		activeConfig = config;
		RandomColor randomColor = (RandomColor)base.gameObject.GetComponent(typeof(RandomColor));
		if (randomColor != null)
		{
			randomColor.color1 = color1[(int)activeConfig];
			randomColor.color2 = color2[(int)activeConfig];
			randomColor.minInterpolationVariation = minInt[(int)activeConfig];
			randomColor.maxInterpolationVariation = maxInt[(int)activeConfig];
			randomColor.timeToInterpolate = times[(int)activeConfig];
			randomColor.timeInterpolationVariation = timeInt[(int)activeConfig];
			randomColor.colorToSet = toSet[(int)activeConfig];
		}
	}

	private Color getColor(int r, int g, int b, int a)
	{
		return new Color((float)r / 255f, (float)g / 255f, (float)b / 255f, (float)a / 255f);
	}
}
