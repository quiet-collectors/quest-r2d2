using UnityEngine;

public class ObjDestroy : MonoBehaviour, ILevelObjective
{
	private enum State
	{
		NORMAL,
		FLASHING,
		DEATH
	}

	public int totalPanelCount = 6;

	public GameObject explosion;

	public GameObject gem;

	public GameObject[] marker;

	public BreakableObject[] alsoDestroyThis;

	public GameObject visor;

	public StringConsts tipAtDone;

	private float _accumTime;

	private State _state;

	private int _panelDestroyCounter;

	private void Start()
	{
		Component[] componentsInChildren = base.gameObject.GetComponentsInChildren(typeof(Transform));
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (string.Compare(componentsInChildren[i].name, "objective_1_visor") == 0)
			{
				visor = componentsInChildren[i].gameObject;
			}
		}
		_state = State.NORMAL;
		_panelDestroyCounter = 0;
	}

	private void Update()
	{
		if (_state != State.FLASHING)
		{
			return;
		}
		_accumTime += Time.deltaTime;
		if (_accumTime > 1f && _accumTime < 2f)
		{
			if (!(visor != null))
			{
				return;
			}
			if (visor.GetComponent<Renderer>() != null)
			{
				visor.GetComponent<Renderer>().enabled = !visor.GetComponent<Renderer>().enabled;
			}
			if (visor.transform.childCount > 0)
			{
				Component[] componentsInChildren = visor.GetComponentsInChildren(typeof(Renderer));
				int num = componentsInChildren.Length;
				for (int i = 0; i < num; i++)
				{
					Renderer renderer = (Renderer)componentsInChildren[i];
					renderer.enabled = !renderer.enabled;
				}
			}
		}
		else if (_accumTime > 2f)
		{
			_accumTime = 0f;
		}
	}

	public void NotifyPanelDestroy()
	{
		Debug.Log("NotifyPanelDestroy");
		_panelDestroyCounter++;
		if (_panelDestroyCounter == totalPanelCount / 2)
		{
			_state = State.FLASHING;
		}
		else
		{
			if (_panelDestroyCounter != totalPanelCount)
			{
				return;
			}
			_state = State.DEATH;
			if (visor != null)
			{
				if (visor.GetComponent<Renderer>() != null)
				{
					visor.GetComponent<Renderer>().enabled = false;
				}
				if (visor.transform.childCount > 0)
				{
					Component[] componentsInChildren = visor.GetComponentsInChildren(typeof(Renderer));
					int num = componentsInChildren.Length;
					for (int i = 0; i < num; i++)
					{
						Renderer renderer = (Renderer)componentsInChildren[i];
						renderer.enabled = false;
					}
				}
			}
			GameObject[] array = marker;
			int num2 = array.Length;
			for (int j = 0; j < num2; j++)
			{
				GameObject gameObject = array[j];
				gameObject.SetActiveRecursively(state: false);
			}
			BreakableObject[] array2 = alsoDestroyThis;
			int num3 = array2.Length;
			for (int k = 0; k < num3; k++)
			{
				BreakableObject breakableObject = array2[k];
				Debug.Log("Destroy antena");
				breakableObject.Destroy();
				breakableObject.gameObject.SetActiveRecursively(state: false);
			}
			LevelData.objectiveComplete = true;
			SoundManager.FadeOutMusic(1f, OnAllSoundsStopped);
			if (tipAtDone != StringConsts.NOT_DEF)
			{
				GuiHudTooltip.instance.showTooltip(Strings.Get(tipAtDone));
			}
		}
	}

	public void OnAllSoundsStopped()
	{
		SoundManager.PlaySound(base.transform.position, SndId.SND_MUSIC_OBJECTIVE);
	}

	public bool IsObjectiveDone()
	{
		return _panelDestroyCounter == totalPanelCount;
	}

	public ObjectiveType GetObjectiveType()
	{
		return ObjectiveType.DESTROY;
	}
}
