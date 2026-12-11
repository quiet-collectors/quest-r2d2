using UnityEngine;

public class PickerTest : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		GuiEvent lastEvent = Picker3D.GetLastEvent(0);
		if (lastEvent != null)
		{
			Debug.Log($"{lastEvent.type} on {lastEvent.go.name}");
		}
	}
}
