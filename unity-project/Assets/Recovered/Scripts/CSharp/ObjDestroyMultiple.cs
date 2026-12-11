using UnityEngine;

public class ObjDestroyMultiple : MonoBehaviour, ILevelObjective
{
	private enum State
	{
		NORMAL,
		FLASHING,
		DEATH
	}

	public GameObject[] parts;

	public GameObject explosion;

	public GameObject visor;

	public int initialLifeEnery = 50;

	public GameObject smoke;

	public GameObject[] smokeEmitPos;

	public GameObject marker;

	public StringConsts tipAtDone;

	private float _currentEnergy;

	private float _accumTime;

	private State _state;

	private GameObject[] _particles;

	private void Start()
	{
		_currentEnergy = initialLifeEnery;
		_state = State.NORMAL;
		if (parts != null)
		{
			_particles = new GameObject[parts.Length];
		}
	}

	private void Update()
	{
		if (_state == State.FLASHING && visor != null)
		{
			_accumTime += Time.deltaTime;
			if (_accumTime > 1f && _accumTime < 2f)
			{
				visor.GetComponent<Renderer>().enabled = !visor.GetComponent<Renderer>().enabled;
			}
			else if (_accumTime > 2f)
			{
				_accumTime = 0f;
			}
		}
	}

	public void HitObject(float damage)
	{
		if (_state == State.DEATH)
		{
			return;
		}
		_currentEnergy -= damage;
		_currentEnergy = Mathf.Clamp(_currentEnergy, 0f, initialLifeEnery);
		float num = initialLifeEnery;
		for (int i = 0; i < parts.Length; i++)
		{
			num -= (float)(initialLifeEnery / parts.Length);
			if (_currentEnergy <= num)
			{
				ObjDestroyBreakablePart objDestroyBreakablePart = parts[i].GetComponent(typeof(ObjDestroyBreakablePart)) as ObjDestroyBreakablePart;
				objDestroyBreakablePart.Destroy();
				if (_particles[i] == null && smokeEmitPos != null && i < smokeEmitPos.Length)
				{
					_particles[i] = (GameObject)Object.Instantiate(smoke, smokeEmitPos[i].transform.position, Quaternion.Euler(Vector3.zero));
				}
			}
		}
		if (_currentEnergy < (float)(initialLifeEnery / 2))
		{
			_accumTime = 0f;
			_state = State.FLASHING;
		}
		if (_currentEnergy != 0f)
		{
			return;
		}
		for (int j = 0; j < parts.Length; j++)
		{
			ObjDestroyBreakablePart objDestroyBreakablePart2 = parts[j].GetComponent(typeof(ObjDestroyBreakablePart)) as ObjDestroyBreakablePart;
			objDestroyBreakablePart2.DestroyParticles();
		}
		LevelData.objectiveComplete = true;
		SoundManager.FadeOutMusic(1f, OnAllSoundsStopped);
		for (int k = 0; k < _particles.Length; k++)
		{
			if (_particles[k] != null)
			{
				Object.Destroy(_particles[k]);
			}
		}
		marker.SetActiveRecursively(state: false);
		if (tipAtDone != StringConsts.NOT_DEF)
		{
			GuiHudTooltip.instance.showTooltip(Strings.Get(tipAtDone));
		}
		_state = State.DEATH;
	}

	public void OnAllSoundsStopped()
	{
		SoundManager.PlaySound(base.transform.position, SndId.SND_MUSIC_OBJECTIVE);
	}

	public ObjectiveType GetObjectiveType()
	{
		return ObjectiveType.DESTROY;
	}

	public bool IsObjectiveDone()
	{
		return LevelData.objectiveComplete;
	}
}
