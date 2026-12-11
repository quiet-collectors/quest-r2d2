using UnityEngine;

public class MissionComplete : MonoBehaviour
{
	public Texture2D missionCompleteTexture;

	public void OnGUI()
	{
		Rect position = new Rect(0f, 0f, Screen.width, Screen.height);
		GUI.BeginGroup(position);
		Rect position2 = new Rect(0f, 0f, Screen.width, Screen.height);
		GUI.DrawTexture(position2, missionCompleteTexture);
		if (Input.GetKeyDown(KeyCode.Space))
		{
			Debug.Log("Mission Complete. Show How to Play");
			SceneMasterFG.LoadLobby();
		}
		GUI.EndGroup();
	}
}
