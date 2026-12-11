using UnityEngine;

public class ObjBuild : MonoBehaviour, ILevelObjective
{
	private enum State
	{
		IDLE,
		BUILDING,
		BUILT
	}

	public GameObject marker;

	public GameObject forceMarker;

	public Object_rotator[] rotators;

	public float radiusForForceMarker = 6f;

	public string animName;

	public StringConsts tipAtDone;

	private int _updateCountStop = 2;

	private bool _animationStopped;

	private float _accumTime;

	private State _state;

	private bool _isReadyForBuilding;

	private GameObject _player;

	private void Start()
	{
		enableRotators(val: false);
		base.gameObject.GetComponent<Animation>().Play();
		_state = State.IDLE;
		_isReadyForBuilding = false;
		if (forceMarker != null)
		{
			forceMarker.SetActiveRecursively(state: false);
		}
		_player = GameObject.FindGameObjectWithTag("Player");
	}

	private void Update()
	{
		if (!_animationStopped)
		{
			_updateCountStop--;
			if (_updateCountStop == 0)
			{
				base.gameObject.GetComponent<Animation>().Stop();
				_animationStopped = true;
			}
		}
		switch (_state)
		{
		case State.IDLE:
			if (_player == null)
			{
				_player = GameObject.FindGameObjectWithTag("Player");
			}
			if (_player != null)
			{
				_isReadyForBuilding = Vector3.Distance(_player.transform.position, base.gameObject.transform.position) < radiusForForceMarker;
				if (forceMarker != null)
				{
					forceMarker.SetActiveRecursively(_isReadyForBuilding);
				}
			}
			break;
		case State.BUILDING:
			_accumTime += Time.deltaTime;
			if (_accumTime >= base.gameObject.GetComponent<Animation>()[animName].length)
			{
				enableRotators(val: true);
				LevelData.objectiveComplete = true;
				SoundManager.FadeOutMusic(1f, OnAllSoundsStopped);
				if (marker != null)
				{
					marker.SetActiveRecursively(state: false);
				}
				if (forceMarker != null)
				{
					forceMarker.SetActiveRecursively(state: false);
				}
				if (tipAtDone != StringConsts.NOT_DEF)
				{
					GuiHudTooltip.instance.showTooltip(Strings.Get(tipAtDone));
				}
				_state = State.BUILT;
			}
			break;
		}
	}

	public void OnAllSoundsStopped()
	{
		SoundManager.PlaySound(base.transform.position, SndId.SND_MUSIC_OBJECTIVE);
	}

	public ObjectiveType GetObjectiveType()
	{
		return ObjectiveType.BUILD;
	}

	public bool IsObjectiveDone()
	{
		return IsBuilt();
	}

	public void StartBuilding()
	{
		if (_state == State.IDLE)
		{
			base.gameObject.GetComponent<Animation>().Rewind();
			base.gameObject.GetComponent<Animation>()[animName].speed = 1f;
			base.gameObject.GetComponent<Animation>().Play();
			_accumTime = 0f;
			_state = State.BUILDING;
		}
	}

	public void StopBuilding()
	{
		if (_state == State.BUILDING)
		{
			base.gameObject.GetComponent<Animation>()[animName].speed = -1f;
			base.gameObject.GetComponent<Animation>().Play();
			_state = State.IDLE;
		}
	}

	private void enableRotators(bool val)
	{
		for (int i = 0; i < rotators.Length; i++)
		{
			rotators[i].enabled = val;
		}
	}

	public bool IsReadyForBuilding()
	{
		return _isReadyForBuilding;
	}

	public bool IsBuilt()
	{
		return _state == State.BUILT;
	}
}
