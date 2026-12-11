using UnityEngine;

public class TextureUVMover : MonoBehaviour
{
	public GameObject go;

	public float valx;

	public float valy;

	private float texx;

	private float texy;

	private void Update()
	{
		texx += valx * Time.deltaTime;
		texy += valy * Time.deltaTime;
		Material material = go.GetComponent<Renderer>().material;
		Vector2 mainTextureOffset = new Vector2(texx, texy);
		material.mainTextureOffset = mainTextureOffset;
	}
}
