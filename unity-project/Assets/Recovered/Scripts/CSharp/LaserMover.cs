using UnityEngine;

[ExecuteInEditMode]
public class LaserMover : MonoBehaviour
{
	private enum MoveState
	{
		Forward,
		Back
	}

	public enum LaserColor
	{
		Red = 3,
		Purple,
		Blue,
		Green
	}

	private const int LASER_COUNT = 3;

	private const float BAR_X_POS_MULTIPLIER = 2f;

	private const float BAR_INI_Z_POS = -0.2f;

	public GameObject[] laserObjs;

	public float speed = 5f;

	public float laserWidth = 1f;

	public float laserPathLong = 17f;

	public float initialRelPosition;

	public bool laserTop = true;

	public bool laserMiddle = true;

	public bool laserBottom = true;

	public LaserColor laserColor;

	public float touchDamage = 20f;

	private Vector3[] _offsetObjs;

	private GameObject _pntFrom;

	private GameObject _pntTo;

	private float _accumTime;

	private MoveState _moveState;

	private float _totalTime;

	private GameObject[] _lasers;

	private GameObject _leftBar;

	private GameObject _rightBar;

	private GameObject[] _barBase;

	private GameObject[] _laserTop;

	private GameObject[] _laserMiddle;

	private GameObject[] _laserBottom;

	private TileDecal[] _laserLights;

	private void Start()
	{
		_lasers = new GameObject[6];
		int num = 0;
		_barBase = new GameObject[2];
		int num2 = 0;
		_laserTop = new GameObject[2];
		int num3 = 0;
		_laserMiddle = new GameObject[2];
		int num4 = 0;
		_laserBottom = new GameObject[2];
		int num5 = 0;
		_laserLights = new TileDecal[3];
		int num6 = 0;
		Component[] componentsInChildren = base.gameObject.GetComponentsInChildren(typeof(Transform));
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (string.Compare(componentsInChildren[i].gameObject.name, "laser_left_bar") == 0)
			{
				Transform obj = componentsInChildren[i].gameObject.transform;
				Vector3 localPosition = new Vector3(0f, 0f, -0.2f);
				obj.localPosition = localPosition;
			}
			else if (string.Compare(componentsInChildren[i].gameObject.name, "laser_right_bar") == 0)
			{
				Transform obj2 = componentsInChildren[i].gameObject.transform;
				Vector3 localPosition2 = new Vector3(0f, 0f, -0.2f);
				obj2.localPosition = localPosition2;
			}
			else if (string.Compare(componentsInChildren[i].gameObject.name, "laser_bar_lasers") == 0)
			{
				Transform obj3 = componentsInChildren[i].gameObject.transform;
				Vector3 localPosition3 = new Vector3(0f, 0.27f, 0.225f);
				obj3.localPosition = localPosition3;
			}
			if (string.Compare(componentsInChildren[i].gameObject.name, "pntFrom") == 0)
			{
				_pntFrom = componentsInChildren[i].gameObject;
			}
			else if (string.Compare(componentsInChildren[i].gameObject.name, "pntTo") == 0)
			{
				_pntTo = componentsInChildren[i].gameObject;
			}
			else if (string.Compare(componentsInChildren[i].gameObject.name, "laser_color_bottom") == 0 || string.Compare(componentsInChildren[i].gameObject.name, "laser_color_middle") == 0 || string.Compare(componentsInChildren[i].gameObject.name, "laser_color_top") == 0)
			{
				_lasers[num++] = componentsInChildren[i].gameObject;
			}
			else if (string.Compare(componentsInChildren[i].gameObject.name, "laser_white_bottom") == 0 || string.Compare(componentsInChildren[i].gameObject.name, "laser_white_middle") == 0 || string.Compare(componentsInChildren[i].gameObject.name, "laser_white_top") == 0)
			{
				_lasers[num++] = componentsInChildren[i].gameObject;
			}
			else if (string.Compare(componentsInChildren[i].gameObject.name, "laser_left") == 0)
			{
				_leftBar = componentsInChildren[i].gameObject;
			}
			else if (string.Compare(componentsInChildren[i].gameObject.name, "laser_right") == 0)
			{
				_rightBar = componentsInChildren[i].gameObject;
			}
			else if (string.Compare(componentsInChildren[i].gameObject.name, "laser_bar_base") == 0)
			{
				_barBase[num2++] = componentsInChildren[i].gameObject;
			}
			if (string.Compare(componentsInChildren[i].gameObject.name, "laser_color_bottom", ignoreCase: true) == 0)
			{
				_laserBottom[num5++] = componentsInChildren[i].gameObject;
				_laserLights[num6++] = componentsInChildren[i].gameObject.GetComponent(typeof(TileDecal)) as TileDecal;
			}
			else if (string.Compare(componentsInChildren[i].gameObject.name, "laser_color_middle") == 0)
			{
				_laserMiddle[num4++] = componentsInChildren[i].gameObject;
				_laserLights[num6++] = componentsInChildren[i].gameObject.GetComponent(typeof(TileDecal)) as TileDecal;
			}
			else if (string.Compare(componentsInChildren[i].gameObject.name, "laser_color_top") == 0)
			{
				_laserTop[num3++] = componentsInChildren[i].gameObject;
				_laserLights[num6++] = componentsInChildren[i].gameObject.GetComponent(typeof(TileDecal)) as TileDecal;
			}
			else if (string.Compare(componentsInChildren[i].gameObject.name, "laser_white_bottom") == 0)
			{
				_laserBottom[num5++] = componentsInChildren[i].gameObject;
			}
			else if (string.Compare(componentsInChildren[i].gameObject.name, "laser_white_middle") == 0)
			{
				_laserMiddle[num4++] = componentsInChildren[i].gameObject;
			}
			else if (string.Compare(componentsInChildren[i].gameObject.name, "laser_white_top") == 0)
			{
				_laserTop[num3++] = componentsInChildren[i].gameObject;
			}
			else if (string.Compare(componentsInChildren[i].gameObject.name, "glow_plane") == 0 && Application.isPlaying)
			{
				LaserBarGlow laserBarGlow = componentsInChildren[i].gameObject.GetComponent(typeof(LaserBarGlow)) as LaserBarGlow;
				if (laserColor == LaserColor.Blue)
				{
					laserBarGlow.SetLightColor(LaserBarGlow.LightType.BLUE);
					componentsInChildren[i].gameObject.GetComponent<Renderer>().enabled = true;
				}
				else if (laserColor == LaserColor.Red)
				{
					laserBarGlow.SetLightColor(LaserBarGlow.LightType.RED);
					componentsInChildren[i].gameObject.GetComponent<Renderer>().enabled = true;
				}
			}
		}
		if (laserObjs != null)
		{
			_offsetObjs = new Vector3[laserObjs.Length];
			for (int j = 0; j < laserObjs.Length; j++)
			{
				ref Vector3 reference = ref _offsetObjs[j];
				reference = laserObjs[j].transform.position - _pntFrom.transform.position;
			}
		}
		_moveState = MoveState.Forward;
		_totalTime = laserPathLong / speed;
		_laserLights[0].lightConfig1 = (int)laserColor;
		_laserLights[1].lightConfig1 = (int)laserColor;
		_laserLights[2].lightConfig1 = (int)laserColor;
		_accumTime = initialRelPosition * _totalTime;
		if (Application.isPlaying)
		{
			for (int k = 0; k < 2; k++)
			{
				_laserBottom[k].active = laserBottom;
				_laserMiddle[k].active = laserMiddle;
				_laserTop[k].active = laserTop;
			}
		}
	}

	private void Update()
	{
		if (!Application.isPlaying)
		{
			if (_pntFrom != null && _pntTo != null)
			{
				Debug.DrawLine(_pntFrom.transform.position, _pntTo.transform.position, Color.blue);
			}
			for (int i = 0; i < 6; i++)
			{
				Transform obj = _lasers[i].transform;
				Vector3 localScale = new Vector3(laserWidth, _lasers[i].transform.localScale.y, _lasers[i].transform.localScale.z);
				obj.localScale = localScale;
			}
			Transform obj2 = _leftBar.transform;
			Vector3 localPosition = new Vector3(laserWidth * 2f * -1f, _leftBar.transform.localPosition.y, _leftBar.transform.localPosition.z);
			obj2.localPosition = localPosition;
			Transform obj3 = _rightBar.transform;
			Vector3 localPosition2 = new Vector3(laserWidth * 2f, _rightBar.transform.localPosition.y, _rightBar.transform.localPosition.z);
			obj3.localPosition = localPosition2;
			Transform obj4 = _barBase[0].transform;
			Vector3 localScale2 = new Vector3(_barBase[0].transform.localScale.x, laserPathLong, _barBase[0].transform.localScale.z);
			obj4.localScale = localScale2;
			Transform obj5 = _barBase[1].transform;
			Vector3 localScale3 = new Vector3(_barBase[0].transform.localScale.x, laserPathLong, _barBase[1].transform.localScale.z);
			obj5.localScale = localScale3;
			Transform obj6 = _pntTo.transform;
			Vector3 localPosition3 = new Vector3(_pntTo.transform.localPosition.x, _pntTo.transform.localPosition.y, -1f * laserPathLong * 0.2f);
			obj6.localPosition = localPosition3;
			for (int j = 0; j < 2; j++)
			{
				_laserBottom[j].GetComponent<Renderer>().enabled = laserBottom;
				_laserMiddle[j].GetComponent<Renderer>().enabled = laserMiddle;
				_laserTop[j].GetComponent<Renderer>().enabled = laserTop;
			}
			_laserLights[0].ChangeConfig1((int)laserColor);
			_laserLights[1].ChangeConfig1((int)laserColor);
			_laserLights[2].ChangeConfig1((int)laserColor);
			return;
		}
		switch (_moveState)
		{
		case MoveState.Forward:
		{
			_accumTime += Time.deltaTime;
			for (int l = 0; l < laserObjs.Length; l++)
			{
				laserObjs[l].transform.position = _offsetObjs[l] + Vector3.Lerp(_pntFrom.transform.position, _pntTo.transform.position, _accumTime / _totalTime);
			}
			if (_accumTime >= _totalTime)
			{
				_moveState = MoveState.Back;
			}
			break;
		}
		case MoveState.Back:
		{
			_accumTime -= Time.deltaTime;
			for (int k = 0; k < laserObjs.Length; k++)
			{
				laserObjs[k].transform.position = _offsetObjs[k] + Vector3.Lerp(_pntFrom.transform.position, _pntTo.transform.position, _accumTime / _totalTime);
			}
			if (_accumTime <= 0f)
			{
				_moveState = MoveState.Forward;
			}
			break;
		}
		}
	}

	private void OnDrawGizmos()
	{
		if (_pntFrom != null && _pntTo != null)
		{
			Gizmos.color = Color.blue;
			Vector3 position = _pntFrom.transform.position;
			Vector3 size = new Vector3(0.1f, 0.1f, 0.1f);
			Gizmos.DrawCube(position, size);
			Vector3 position2 = _pntTo.transform.position;
			Vector3 size2 = new Vector3(0.1f, 0.1f, 0.1f);
			Gizmos.DrawCube(position2, size2);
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
