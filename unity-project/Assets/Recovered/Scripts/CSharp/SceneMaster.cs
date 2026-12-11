using UnityEngine;

public class SceneMaster : MonoBehaviour
{
	public string splash;

	public string loader;

	public string level;

	public string gameOver;

	public string missionComplete;

	public static SceneMaster instance;

	public void Awake()
	{
		instance = this;
		Object.DontDestroyOnLoad(this);
	}

	public void LevelLoading(string level)
	{
	}
}
