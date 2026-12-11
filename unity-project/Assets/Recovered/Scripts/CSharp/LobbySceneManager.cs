using UnityEngine;

public class LobbySceneManager : MonoBehaviour
{
	public GameObject[] objsToDisable;

	public void DisableLobby()
	{
		for (int i = 0; i < objsToDisable.Length; i++)
		{
			objsToDisable[i].SetActiveRecursively(state: false);
		}
	}
}
