using UnityEngine;

public class StateMachineDebugger : MonoBehaviour
{
	private Transform _trnf;

	private string _state = string.Empty;

	private string _msg;

	private void OnGUI()
	{
		if (_state != string.Empty && _trnf != null && Camera.main != null)
		{
			Vector3 vector = Camera.main.WorldToScreenPoint(_trnf.position);
			Rect position = new Rect(vector.x, (float)Screen.height - vector.y - 40f, 360f, 36f);
			GUI.Box(position, $"{_state}\n{_msg}");
		}
	}

	public void SetTransform(Transform trnf)
	{
		_trnf = trnf;
	}

	public void Notify(string stateFrom, string str)
	{
		_state = stateFrom;
		_msg = str;
	}
}
