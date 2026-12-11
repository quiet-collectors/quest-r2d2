using UnityEngine;

public class ExternalFnCallTest : MonoBehaviour
{
	private string msg = "No parameters received.";

	private void OnGUI()
	{
		Rect position = new Rect(10f, 10f, 200f, 40f);
		if (GUI.Button(position, "Get parameters"))
		{
			Application.ExternalCall("sendParameters", "Parameters received");
		}
		if (msg != string.Empty)
		{
			Rect position2 = new Rect(10f, 60f, 400f, 400f);
			GUI.Label(position2, msg);
		}
	}

	public void SetParamaters(string p)
	{
		msg = p;
	}
}
