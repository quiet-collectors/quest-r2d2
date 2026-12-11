using UnityEngine;

public class UVAnimator : MonoBehaviour
{
	public int colCount;

	public int rowCount;

	public int colStart;

	public int rowStart;

	public int totalCells;

	public int fps;

	public bool restartEveryWake;

	private Vector2 offset;

	private Vector2 size;

	private int index;

	private float uIndex;

	private float vIndex;

	private float time;

	private void Update()
	{
		time += Time.deltaTime;
		index = (int)(time * (float)fps);
		index %= totalCells;
		size.x = 1f / (float)colCount;
		size.y = 1f / (float)rowCount;
		uIndex = index % colCount;
		vIndex = index / colCount;
		offset.x = (uIndex + (float)colStart) * size.x;
		offset.y = 1f - size.y - (vIndex + (float)rowStart) * size.y;
		base.GetComponent<Renderer>().material.SetTextureOffset("_MainTex", offset);
		base.GetComponent<Renderer>().material.SetTextureScale("_MainTex", size);
	}

	private void OnEnable()
	{
		if (restartEveryWake)
		{
			time = 0f;
		}
	}
}
