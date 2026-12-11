using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class CinematicManager : MonoBehaviour
{
	private static Dictionary<string, Cinematic> _cinematics;

	private void Awake()
	{
		Component[] componentsInChildren = GetComponentsInChildren(typeof(Cinematic), includeInactive: true);
		_cinematics = new Dictionary<string, Cinematic>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			_cinematics.Add(componentsInChildren[i].gameObject.name, (Cinematic)componentsInChildren[i]);
		}
	}

	public static void PlayCinematic(string cinematicName)
	{
		if (_cinematics.ContainsKey(cinematicName))
		{
			_cinematics[cinematicName].Play();
		}
	}

	public static Cinematic GetCinematic(string cinematicName)
	{
		if (_cinematics.ContainsKey(cinematicName))
		{
			return _cinematics[cinematicName];
		}
		return null;
	}
}
