using UnityEngine;

public class CharacterActivator : MonoBehaviour
{
	public GameObject anakin;

	public GameObject asajj;

	public GameObject obiWan;

	public GameObject dooku;

	private void Awake()
	{
		Object.DontDestroyOnLoad(this);
	}
}
