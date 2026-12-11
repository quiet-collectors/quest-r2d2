using UnityEngine;

[ExecuteInEditMode]
public class CinMovObject : CinObject
{
	private string[] objNumber = new string[11]
	{
		"movobj.png", "movobj1.png", "movobj2.png", "movobj3.png", "movobj4.png", "movobj5.png", "movobj6.png", "movobj7.png", "movobj8.png", "movobj9.png",
		"movobjmore.png"
	};

	private new void Awake()
	{
		base.Awake();
		lineColor = Color.red;
		splineColor = Color.yellow;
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
			Gizmos.DrawIcon(point[i].position, objNumber[(cinObjectNode.nodeNumber >= 10) ? 10 : cinObjectNode.nodeNumber]);
		}
	}

	public override void StartCinematic()
	{
		base.StartCinematic();
	}
}
