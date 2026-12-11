using UnityEngine;

[ExecuteInEditMode]
public class LaserWallSwitch : MonoBehaviour
{
	private enum WallState
	{
		TurnOn,
		TurnOff,
		Flickering
	}

	private const int WALL_POS_X_MULTIPLIER = 2;

	public float touchDamage;

	public float wallWidth = 1f;

	public float maxTurnedOnTime;

	public float maxTurnedOffTime;

	public float maxFlickeringTime;

	private float onTimer;

	private float offTimer;

	private float flickeringTimer;

	private WallState _currentState = WallState.TurnOff;

	private GameObject _leftColumn;

	private GameObject _rightColumn;

	private GameObject[] _laserWall;

	private GameObject _wall;

	private bool flicker = true;

	private bool stateSwitch;

	private void Start()
	{
		onTimer = maxTurnedOnTime;
		offTimer = maxTurnedOffTime;
		flickeringTimer = maxFlickeringTime;
		_laserWall = new GameObject[2];
		Component[] componentsInChildren = base.gameObject.GetComponentsInChildren(typeof(Transform));
		int num = componentsInChildren.Length;
		for (int i = 0; i < num; i++)
		{
			Transform transform = (Transform)componentsInChildren[i];
			if (transform.gameObject.name == "laser_column_small_base_a")
			{
				_leftColumn = transform.gameObject;
			}
			else if (transform.gameObject.name == "laser_column_small_base_b")
			{
				_rightColumn = transform.gameObject;
			}
			else if (transform.gameObject.name == "laser_column_small_base_glow")
			{
				_laserWall[0] = transform.gameObject;
			}
			else if (transform.gameObject.name == "laser_column_small_base_glowline")
			{
				_laserWall[1] = transform.gameObject;
			}
			else if (transform.gameObject.name == "wall")
			{
				_wall = transform.gameObject;
			}
		}
	}

	private void Update()
	{
		if (!Application.isPlaying)
		{
			Transform obj = _laserWall[0].transform;
			Vector3 localScale = new Vector3(wallWidth, _laserWall[0].transform.localScale.y, _laserWall[0].transform.localScale.z);
			obj.localScale = localScale;
			Transform obj2 = _laserWall[1].transform;
			Vector3 localScale2 = new Vector3(wallWidth, _laserWall[1].transform.localScale.y, _laserWall[1].transform.localScale.z);
			obj2.localScale = localScale2;
			Transform obj3 = _leftColumn.transform;
			Vector3 localPosition = new Vector3(wallWidth * -2f, _leftColumn.transform.localPosition.y, _leftColumn.transform.localPosition.z);
			obj3.localPosition = localPosition;
			Transform obj4 = _rightColumn.transform;
			Vector3 localPosition2 = new Vector3(wallWidth * 2f, _leftColumn.transform.localPosition.y, _leftColumn.transform.localPosition.z);
			obj4.localPosition = localPosition2;
			return;
		}
		switch (_currentState)
		{
		case WallState.TurnOff:
			_wall.SetActiveRecursively(state: false);
			onTimer -= Time.deltaTime;
			if (onTimer < 0f)
			{
				_currentState = WallState.Flickering;
				onTimer = maxTurnedOnTime;
			}
			break;
		case WallState.TurnOn:
			_wall.SetActiveRecursively(state: true);
			offTimer -= Time.deltaTime;
			if (offTimer < 0f)
			{
				_currentState = WallState.Flickering;
				offTimer = maxTurnedOffTime;
			}
			break;
		case WallState.Flickering:
			_wall.SetActiveRecursively(flicker);
			flicker = !flicker;
			flickeringTimer -= Time.deltaTime;
			if (flickeringTimer < 0f)
			{
				_currentState = (stateSwitch ? WallState.TurnOff : WallState.TurnOn);
				stateSwitch = !stateSwitch;
				flickeringTimer = maxFlickeringTime;
			}
			break;
		}
	}

	public void HitCharacter()
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		if (gameObject != null)
		{
			PlayerStateMaster playerStateMaster = gameObject.GetComponent(typeof(PlayerStateMaster)) as PlayerStateMaster;
			if (playerStateMaster != null)
			{
				playerStateMaster.Hit(base.gameObject, touchDamage);
			}
		}
	}
}
