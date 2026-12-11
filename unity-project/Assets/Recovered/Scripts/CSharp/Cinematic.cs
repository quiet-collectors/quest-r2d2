using UnityEngine;

[ExecuteInEditMode]
public class Cinematic : MonoBehaviour
{
	public bool leaveElementsAtLastPoint;

	private bool play;

	private CinObject[] _cinObjs;

	private void Awake()
	{
		Component[] componentsInChildren = GetComponentsInChildren(typeof(CinObject));
		if (componentsInChildren != null)
		{
			_cinObjs = new CinObject[componentsInChildren.Length];
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				_cinObjs[i] = componentsInChildren[i] as CinObject;
			}
		}
	}

	private void LateUpdate()
	{
		if (!Application.isPlaying)
		{
			Component[] componentsInChildren = GetComponentsInChildren(typeof(CinObject));
			if (componentsInChildren != null)
			{
				_cinObjs = new CinObject[componentsInChildren.Length];
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					_cinObjs[i] = componentsInChildren[i] as CinObject;
				}
			}
			else
			{
				_cinObjs = null;
			}
		}
		if (play && _cinObjs != null)
		{
			CinObject[] cinObjs = _cinObjs;
			int num = cinObjs.Length;
			for (int j = 0; j < num; j++)
			{
				CinObject cinObject = cinObjs[j];
				cinObject.UpdateCinematic();
			}
		}
	}

	public void Play()
	{
		CinObject[] cinObjs = _cinObjs;
		int num = cinObjs.Length;
		for (int i = 0; i < num; i++)
		{
			CinObject cinObject = cinObjs[i];
			cinObject.StartCinematic();
		}
		play = true;
	}

	public void Play(GameObject objectToTransform)
	{
		CinObject[] cinObjs = _cinObjs;
		int num = cinObjs.Length;
		for (int i = 0; i < num; i++)
		{
			CinObject cinObject = cinObjs[i];
			cinObject.objectToTransform = objectToTransform;
			cinObject.StartCinematic();
		}
		play = true;
	}

	public void Stop()
	{
		play = false;
	}

	public bool IsPlaying()
	{
		return play;
	}

	public void GoToFrame(int frameNumber)
	{
		CinObject[] cinObjs = _cinObjs;
		int num = cinObjs.Length;
		for (int i = 0; i < num; i++)
		{
			CinObject cinObject = cinObjs[i];
			cinObject.GoToFrame(frameNumber);
		}
	}

	public CinObject[] GetCinObjects()
	{
		return _cinObjs;
	}
}
