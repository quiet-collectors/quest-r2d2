using UnityEngine;

public class TransitionPlane : MonoBehaviour
{
	private enum Effects
	{
		BasicFadeIn,
		BasicFadeOut
	}

	public GameObject plane;

	public Vector3 fadeOutFrom;

	public Vector3 fadeOutTo;

	public Vector3 fadeInFrom;

	public Vector3 fadeInTo;

	public float fadeTime = 5f;

	private Vector3 _posFrom;

	private Vector3 _posTo;

	private bool _fading;

	private float _accumTime;

	private Camera _cam;

	private static TransitionPlane _instance;

	private event TransitionHandler transitionEnd;

	private void Awake()
	{
		_instance = this;
		_cam = base.gameObject.GetComponentInChildren(typeof(Camera)) as Camera;
		_cam.enabled = false;
		_fading = false;
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (!_fading)
		{
			return;
		}
		_accumTime += Time.deltaTime;
		plane.transform.localPosition = Vector3.Lerp(_posFrom, _posTo, _accumTime / fadeTime);
		if (_accumTime >= fadeTime)
		{
			_fading = false;
			_cam.enabled = false;
			if (this.transitionEnd != null)
			{
				this.transitionEnd(this);
				this.transitionEnd = null;
			}
		}
	}

	public static void FadeIn(TransitionHandler end)
	{
		_instance.transitionEnd = end;
		FadeIn();
	}

	public static void FadeIn()
	{
		if (!(_instance == null))
		{
			_instance._cam.enabled = true;
			_instance._posFrom = _instance.fadeInFrom;
			_instance._posTo = _instance.fadeInTo;
			_instance._fading = true;
			_instance._accumTime = 0f;
			_instance.plane.transform.rotation = Quaternion.Euler(_instance.plane.transform.rotation.eulerAngles.x, 180f, _instance.plane.transform.rotation.eulerAngles.z);
		}
	}

	public static void FadeOut(TransitionHandler end)
	{
		_instance.transitionEnd = end;
		FadeOut();
	}

	public static void FadeOut()
	{
		if (!(_instance == null))
		{
			_instance._cam.enabled = true;
			_instance._posFrom = _instance.fadeOutFrom;
			_instance._posTo = _instance.fadeOutTo;
			_instance._fading = true;
			_instance._accumTime = 0f;
			_instance.plane.transform.rotation = Quaternion.Euler(_instance.plane.transform.rotation.eulerAngles.x, 0f, _instance.plane.transform.rotation.eulerAngles.z);
		}
	}

	public static void SetVisible(bool val)
	{
		_instance.plane.active = val;
	}
}
