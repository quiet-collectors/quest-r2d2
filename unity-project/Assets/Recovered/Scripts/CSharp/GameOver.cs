using UnityEngine;

public class GameOver : MonoBehaviour
{
	public Texture2D gameOverTexture;

	public void OnGUI()
	{
		Rect position = new Rect(0f, 0f, Screen.width, Screen.height);
		GUI.BeginGroup(position);
		Rect position2 = new Rect(0f, 0f, Screen.width, Screen.height);
		GUI.DrawTexture(position2, gameOverTexture);
		if (Input.GetKeyDown(KeyCode.Space))
		{
			Debug.Log("GameOver. Show the How To Play");
			SceneMasterFG.LoadLobby();
		}
		GUI.EndGroup();
	}
}
