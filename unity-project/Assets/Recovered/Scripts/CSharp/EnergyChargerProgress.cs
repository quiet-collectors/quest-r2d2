using System;
using UnityEngine;

public class EnergyChargerProgress : MonoBehaviour
{
	public GameObject[] lights;

	public Color lightOn;

	public Color lightOff;

	public EnergyChargerProgress()
	{
		ref Color reference = ref lightOn;
		reference = new Color(0f, 0.51f, 0f);
		lightOn = lightOn;
		ref Color reference2 = ref lightOff;
		reference2 = new Color(0f, 0.12f, 0f);
		lightOff = lightOff;
	}

	public void SetChargerLevel(float energy, float maxEnergy)
	{
		if (lights != null)
		{
			float fraction = maxEnergy > 0f ? Mathf.Clamp01(energy / maxEnergy) : 0f;
			int num = Convert.ToInt32(fraction * lights.Length);
			for (int i = 0; i < num; i++)
			{
				lights[i].GetComponent<Renderer>().material.color = lightOn;
			}
			for (int j = num; j < lights.Length; j++)
			{
				lights[j].GetComponent<Renderer>().material.color = lightOff;
			}
		}
	}
}
