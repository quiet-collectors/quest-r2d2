using UnityEngine;

public class test2 : MonoBehaviour
{
	public GameObject particles;

	private void Start()
	{
	}

	private void OnGUI()
	{
		Rect position = new Rect(10f, 10f, 100f, 100f);
		if (GUI.Button(position, "click"))
		{
			GameObject gameObject = (GameObject)Object.Instantiate(particles, base.transform.position, base.transform.rotation);
			gameObject.GetComponent<QuestLegacyEmitter>().Emit();
		}
	}
}
