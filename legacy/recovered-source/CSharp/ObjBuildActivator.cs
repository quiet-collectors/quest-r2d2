using UnityEngine;

public class ObjBuildActivator : MonoBehaviour
{
	public ObjBuild build;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider c)
	{
		build.StartBuilding();
	}

	private void OnTriggerExit(Collider c)
	{
		build.StopBuilding();
	}
}
