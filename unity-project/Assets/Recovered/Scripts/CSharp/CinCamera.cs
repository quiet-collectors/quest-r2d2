using UnityEngine;

[ExecuteInEditMode]
public class CinCamera : CinObject
{
	private string[] camNumber = new string[11]
	{
		"camera.png", "camera1.png", "camera2.png", "camera3.png", "camera4.png", "camera5.png", "camera6.png", "camera7.png", "camera8.png", "camera9.png",
		"cameramore.png"
	};

	public Camera cinematicCamera;

	private new void Awake()
	{
		base.Awake();
	}

	private new void Update()
	{
		base.Update();
	}

	private void OnDrawGizmos()
	{
		if (drawOrigin)
		{
			Gizmos.color = Color.blue;
			Vector3 position = base.gameObject.transform.position;
			Vector3 size = new Vector3(0.1f, 0.1f, 0.1f);
			Gizmos.DrawCube(position, size);
		}
		Component[] componentsInChildren = GetComponentsInChildren(typeof(CinObjectNode), includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			CinObjectNode cinObjectNode = componentsInChildren[i] as CinObjectNode;
			Gizmos.DrawIcon(point[i].position, camNumber[(cinObjectNode.nodeNumber >= 10) ? 10 : cinObjectNode.nodeNumber]);
		}
	}

	public override void StartCinematic()
	{
		base.StartCinematic();
		if (cinematicCamera == null)
		{
			cinematicCamera = Camera.main;
		}
	}
}
