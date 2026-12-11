using UnityEngine;

[ExecuteInEditMode]
public class CinematicTimelineHelper : MonoBehaviour
{
	public Texture2D timelineTopLeft;

	public Texture2D timelineLayer;

	public Texture2D timelineTopFrames;

	public Texture2D timelineFrames;

	public Texture2D timelineKFBegin;

	public Texture2D timelineKFMiddle;

	public Texture2D timelineKFEnd;

	public Texture2D timelineKFUnique;

	public Texture2D playhead;

	public Texture2D playheadLine;

	public bool mouseDown;

	private int a;

	private int b;

	private void Awake()
	{
		mouseDown = false;
	}

	private void Update()
	{
		mouseDown = Input.GetMouseButton(0);
	}

	private void OnMouseDown()
	{
		Debug.Log("Mouse Down");
	}

	private void OnMouseUp()
	{
		Debug.Log("Mouse Up");
	}
}
