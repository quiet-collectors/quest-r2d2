using UnityEngine;

public class SceneTemplateActivator : MonoBehaviour
{
	public GameObject[] goToActive;

	public void Enable(bool val)
	{
		for (int i = 0; i < goToActive.Length; i++)
		{
			goToActive[i].active = val;
		}
	}
}
