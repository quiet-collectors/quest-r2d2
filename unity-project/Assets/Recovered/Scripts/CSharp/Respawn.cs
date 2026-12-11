using UnityEngine;

public class Respawn : BaseState
{
	private enum CameraState
	{
		DISABLE_SMOOTH,
		WAITING_TO_LOCATE,
		LOCATING,
		WAITING_RESPAWN
	}

	private const float TIME_WAIT_TO_LOCATE = 0.5f;

	private const float TIME_WAIT_TO_RESPAWN = 0f;

	private const float TIME_LOCATING = 2f;

	private Camera _gameCamera;

	private CameraState _camState;

	private float _accumTime;

	private Vector3 posFrom;

	private Vector3 posTo;

	private Vector3 _checkpointPos;

	public override void Falling()
	{
	}

	public override void Awake()
	{
		base.Awake();
	}

	public override void Start()
	{
		_name = 6;
	}

	public override void Wake()
	{
		_camState = CameraState.DISABLE_SMOOTH;
		_accumTime = 0f;
		BaseState.direction = Vector3.zero;
	}

	public override void Update()
	{
		if (Options.OnPause)
		{
			return;
		}
		switch (_camState)
		{
		case CameraState.DISABLE_SMOOTH:
			if (_gameCamera == null)
			{
				GameObject gameObject = GameObject.FindGameObjectWithTag("GameCamera");
				if (gameObject != null)
				{
					_gameCamera = gameObject.GetComponent<Camera>();
				}
			}
			if (_gameCamera != null)
			{
				SmoothFollow smoothFollow3 = _gameCamera.GetComponent(typeof(SmoothFollow)) as SmoothFollow;
				smoothFollow3.SetEnable(val: false);
				_checkpointPos = CheckpointMaster.instance.GetClosestCheckpoint(player.transform.position);
				Vector3 position = new Vector3(1000f, 1000f, 1000f);
				player.transform.position = position;
				_accumTime = 0f;
				_camState = CameraState.WAITING_TO_LOCATE;
			}
			break;
		case CameraState.WAITING_TO_LOCATE:
			_accumTime += Time.deltaTime;
			if (_accumTime > 0.5f)
			{
				if (CheckpointMaster.instance == null)
				{
					Debug.Log("CheckpointMaster.instance is null. Is the CheckpointMaster active in scene?");
					break;
				}
				SmoothFollow smoothFollow2 = _gameCamera.GetComponent(typeof(SmoothFollow)) as SmoothFollow;
				posFrom = _gameCamera.transform.position;
				posTo = _checkpointPos;
				ref Vector3 reference = ref posTo;
				reference = new Vector3(posTo.x - smoothFollow2.distanceFromPlayer.x, posTo.y + smoothFollow2.distanceFromPlayer.y, posTo.z - (smoothFollow2.distanceFromPlayer.z - 0.7f));
				_accumTime = 0f;
				_camState = CameraState.LOCATING;
			}
			break;
		case CameraState.LOCATING:
			if (_gameCamera != null)
			{
				_accumTime += Time.deltaTime;
				Vector3 vector = Vector3.Lerp(posFrom, posTo, _accumTime / 2f);
				Transform transform3 = _gameCamera.transform;
				Vector3 position2 = new Vector3(vector.x, vector.y, vector.z);
				transform3.position = position2;
				if (_accumTime >= 2f)
				{
					_accumTime = 0f;
					_camState = CameraState.WAITING_RESPAWN;
				}
			}
			break;
		case CameraState.WAITING_RESPAWN:
			_accumTime += Time.deltaTime;
			if (!(_accumTime > 0.5f))
			{
				break;
			}
			if (_gameCamera != null)
			{
				player.transform.position = _checkpointPos;
				LegoCharacterProps legoCharacterProps = player.GetComponent(typeof(LegoCharacterProps)) as LegoCharacterProps;
				if (legoCharacterProps != null)
				{
					if (legoCharacterProps.team == Team.REPUBLIC)
					{
						Transform transform = player.transform;
						Vector3 euler = new Vector3(0f, 90f, 0f);
						transform.rotation = Quaternion.Euler(euler);
					}
					else
					{
						Transform transform2 = player.transform;
						Vector3 euler2 = new Vector3(0f, 180f, 0f);
						transform2.rotation = Quaternion.Euler(euler2);
					}
				}
				SmoothFollow smoothFollow = _gameCamera.GetComponent(typeof(SmoothFollow)) as SmoothFollow;
				smoothFollow.SetEnable(val: true);
			}
			PlayerStateMaster.instance.hitted = true;
			SwapState(0);
			break;
		}
	}
}
