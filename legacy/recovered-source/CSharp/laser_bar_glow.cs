using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class laser_bar_glow : MonoBehaviour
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
		AddConfiguration(getColor(0, 60, 130, 17), getColor(0, 60, 130, 25), 0f, 0f, 300, 0, "_TintColor");
		AddConfiguration(getColor(130, 60, 0, 17), getColor(130, 60, 0, 25), 0f, 0f, 300, 0, "_TintColor");
	}

	private void Start()
	{
		if (config != -1)
		{
			activeConfig = (uint)config;
		}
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

	private void SetConfiguration(uint config)
	{
		activeConfig = config;
	}

	private Color getColor(int r, int g, int b, int a)
	{
		return new Color((float)r / 255f, (float)g / 255f, (float)b / 255f, (float)a / 255f);
	}
}
