using UnityEngine;

public class Preloader : MonoBehaviour
{
	public Texture2D preloadTexture;

	public Texture2D loadingBar;

	public void Start()
	{
		Debug.Log("Preloader Start");
		SceneMaster.instance.LevelLoading(SceneMaster.instance.level);
	}

	public void OnGUI()
	{
		Rect position = new Rect(0f, 0f, Screen.width, Screen.height);
		GUI.BeginGroup(position);
		Rect position2 = new Rect(0f, 0f, Screen.width, Screen.height);
		GUI.DrawTexture(position2, preloadTexture);
		float streamProgressForLevel = (Application.CanStreamedLevelBeLoaded(SceneMaster.instance.level) ? 1f : 0f);
		Rect position3 = new Rect(Screen.width / 2 - 50, Screen.height - Screen.height / 4, 100f * streamProgressForLevel, 10f);
		GUI.DrawTexture(position3, loadingBar);
		GUI.EndGroup();
	}
}
