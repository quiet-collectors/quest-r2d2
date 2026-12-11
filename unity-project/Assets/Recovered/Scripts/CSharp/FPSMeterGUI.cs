using UnityEngine;

public class FPSMeterGUI : MonoBehaviour
{
	private FpsMeter _fpsMeter = new FpsMeter();

	private float[] _fpsArray;

	private int _fixedUpdateCounter;

	private float _fps;

	private float _minFps;

	private float _avgFps;

	private float _maxFps;

	private bool _isVisible;

	private void Start()
	{
		_fpsArray = new float[3600];
		_fixedUpdateCounter = 0;
		_minFps = float.MaxValue;
	}

	private void OnGUI()
	{
		if (_isVisible)
		{
			Rect position = new Rect(Screen.width - 210, 10f, 200f, 200f);
			GUI.BeginGroup(position);
			Rect position2 = new Rect(0f, 0f, 180f, 120f);
			GUI.Box(position2, "");
			Rect position3 = new Rect(10f, 0f, 180f, 22f);
			GUI.Label(position3, "Game Stats (press 6 to hide)");
			if (_fpsMeter.HasFPS())
			{
				Rect position4 = new Rect(10f, 20f, 180f, 22f);
				GUI.Label(position4, string.Format("fps: {0}", _fps.ToString("f2")));
				Rect position5 = new Rect(10f, 32f, 180f, 22f);
				GUI.Label(position5, string.Format("min fps: {0}", _minFps.ToString("f2")));
				Rect position6 = new Rect(10f, 44f, 180f, 22f);
				GUI.Label(position6, string.Format("max fps: {0}", _maxFps.ToString("f2")));
				Rect position7 = new Rect(10f, 56f, 180f, 22f);
				GUI.Label(position7, string.Format("avg fps: {0}", _avgFps.ToString("f2")));
				Rect position8 = new Rect(10f, 68f, 180f, 22f);
				GUI.Label(position8, $"update counter: {_fixedUpdateCounter}");
			}
			else
			{
				Rect position9 = new Rect(10f, 20f, 180f, 22f);
				GUI.Label(position9, $"Calculando fps...");
			}
			GUI.EndGroup();
		}
	}

	private void Update()
	{
		_fpsMeter.Update();
		if (_fpsMeter.HasFPS())
		{
			_fps = _fpsMeter.GetFPS();
			if (_fixedUpdateCounter > 10 && _fps < _minFps)
			{
				_minFps = _fps;
			}
			if (_fixedUpdateCounter > 10 && _fps > _maxFps)
			{
				_maxFps = _fps;
			}
			if (_fixedUpdateCounter < _fpsArray.Length)
			{
				_fpsArray[_fixedUpdateCounter] = _fps;
				_avgFps = MathUtil.GetAverage(_fpsArray, _fixedUpdateCounter);
				_fixedUpdateCounter++;
			}
		}
	}
}
