using UnityEngine;

public class DisableDashRenderer : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		if (base.gameObject.GetComponent<Renderer>().enabled)
		{
			base.gameObject.GetComponent<Renderer>().enabled = false;
		}
	}
}
