using UnityEngine;

public class Splash : MonoBehaviour
{
	public Texture2D splashTexture;

	public Texture2D splashButton;

	public void OnGUI()
	{
		Rect position = new Rect(0f, 0f, Screen.width, Screen.height);
		GUI.BeginGroup(position);
		Rect position2 = new Rect(0f, 0f, Screen.width, Screen.height);
		GUI.DrawTexture(position2, splashTexture);
		if (Input.GetKeyDown(KeyCode.Space))
		{
			SceneMasterFG.LoadLobby();
		}
		GUI.EndGroup();
	}
}
