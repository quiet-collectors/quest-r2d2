using UnityEngine;

public class AnimScrollingText : MonoBehaviour
{
	public float speed = 5f;

	private void Update()
	{
		base.transform.position += base.transform.forward * -1f * (speed * Time.deltaTime);
	}
}
