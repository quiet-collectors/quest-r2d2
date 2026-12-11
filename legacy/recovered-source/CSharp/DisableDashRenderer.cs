using UnityEngine;

public class DisableDashRenderer : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		if (base.gameObject.renderer.enabled)
		{
			base.gameObject.renderer.enabled = false;
		}
	}
}
