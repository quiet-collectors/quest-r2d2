using UnityEngine;

public class CinMovCharacter : CinObject
{
	private string[] chrNumber = new string[11]
	{
		"actor.png", "actor1.png", "actor2.png", "actor3.png", "actor4.png", "actor5.png", "actor6.png", "actor7.png", "actor8.png", "actor9.png",
		"actormore.png"
	};

	private bool setPosition;

	private new void Awake()
	{
		base.Awake();
		lineColor = Color.yellow;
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
			Gizmos.DrawIcon(point[i].position, chrNumber[(cinObjectNode.nodeNumber >= 10) ? 10 : cinObjectNode.nodeNumber]);
		}
	}

	public override void StartCinematic()
	{
		base.StartCinematic();
		setPosition = false;
	}

	protected override void updatePosition(Vector3 pos)
	{
		if (!setPosition)
		{
			objectToTransform.transform.position = pos;
			setPosition = true;
		}
		else
		{
			CharacterController characterController = objectToTransform.GetComponent(typeof(CharacterController)) as CharacterController;
			float num = (float)frameNumbers[0] / (Vector3.Distance(point[0].position, point[1].position) * (float)frameRate);
			characterController.SimpleMove(_translationDir * num * 1.25f);
		}
	}
}
