using UnityEngine;

public class offset : MonoBehaviour
{
	public GameObject go;

	public float valx;

	public float valy;

	private float texx;

	private float texy;

	private void Start()
	{
	}

	private void Update()
	{
		texx += valx;
		texy += valy;
		Material material = go.GetComponent<Renderer>().material;
		Vector2 mainTextureOffset = new Vector2(texx, texy);
		material.mainTextureOffset = mainTextureOffset;
	}
}
