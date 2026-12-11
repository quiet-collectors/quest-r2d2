using UnityEngine;

public class AnimStarLight3D : MonoBehaviour
{
	private void Update()
	{
		Material material = base.GetComponent<Renderer>().material;
		Color color = new Color(1f, 1f, 1f, Random.Range(0.25f, 0.85f));
		material.color = color;
	}
}
