using UnityEngine;

public class LightSaberRay : MonoBehaviour
{
	public float autoDisableTimeSecs = 0.05f;

	public bool drawDebugLine;

	private float _accumTime;

	private bool _enabled;

	private bool _hitSomething;

	private bool _isComboAttack;

	private GameObject _player;

	private Team _team;

	public float currentDamage;

	private Vector3 rayBasePos;

	private Vector3 rayEndPos;

	private Vector3 lastRayBasePos = Vector3.zero;

	private void Start()
	{
		_player = GameObject.FindGameObjectWithTag("Player");
		if (_player != null)
		{
			LegoCharacterProps legoCharacterProps = _player.GetComponent(typeof(LegoCharacterProps)) as LegoCharacterProps;
			_team = legoCharacterProps.team;
		}
	}

	private void FixedUpdate()
	{
		if (!_enabled)
		{
			return;
		}
		_accumTime += Time.deltaTime;
		if (_accumTime >= autoDisableTimeSecs)
		{
			_enabled = false;
			lastRayBasePos = Vector3.zero;
			return;
		}
		if (_player == null)
		{
			_player = GameObject.FindGameObjectWithTag("Player");
			if (!(_player != null))
			{
				return;
			}
			LegoCharacterProps legoCharacterProps = _player.GetComponent(typeof(LegoCharacterProps)) as LegoCharacterProps;
			_team = legoCharacterProps.team;
		}
		Transform obj = base.gameObject.transform;
		Vector3 position = new Vector3(0f, 0.05f, 0f);
		Vector3 vector = obj.TransformPoint(position);
		Transform obj2 = base.gameObject.transform;
		Vector3 position2 = new Vector3(0f, 2.4f, 0f);
		Vector3 vector2 = obj2.TransformPoint(position2);
		Vector3 vector3 = new Vector3(0f, 0.2f, 0f);
		Vector3 start = vector - vector3;
		Vector3 vector4 = new Vector3(0f, 0.2f, 0f);
		Vector3 end = vector2 - vector4;
		Transform obj3 = base.gameObject.transform;
		Vector3 position3 = new Vector3(0f, 0.05f, 0f);
		rayBasePos = obj3.TransformPoint(position3);
		Transform obj4 = base.gameObject.transform;
		Vector3 position4 = new Vector3(0f, 1.4f, 0f);
		rayEndPos = obj4.TransformPoint(position4);
		if (drawDebugLine)
		{
			Debug.DrawLine(rayBasePos, rayEndPos, Color.red);
			Debug.DrawLine(start, end, Color.red);
			Debug.DrawLine(rayEndPos, lastRayBasePos);
		}
		if (!_hitSomething)
		{
			if (Physics.Linecast(rayBasePos, rayEndPos, out var hitInfo, 20971520) || Physics.Linecast(rayEndPos, rayBasePos, out hitInfo, 20971520) || Physics.Linecast(start, end, out hitInfo, 20971520) || Physics.Linecast(rayEndPos, lastRayBasePos, out hitInfo, 20971520))
			{
				BattleDroid battleDroid = hitInfo.collider.gameObject.GetComponent(typeof(BattleDroid)) as BattleDroid;
				if (battleDroid != null)
				{
					DroidBrainMaster.Attack(_player, _team, currentDamage, _isComboAttack);
					_hitSomething = true;
					_player.transform.LookAt(hitInfo.collider.transform.position);
					Transform obj5 = _player.transform;
					Vector3 eulerAngles = new Vector3(0f, _player.transform.eulerAngles.y, 0f);
					obj5.eulerAngles = eulerAngles;
					return;
				}
				if (hitInfo.collider.gameObject.transform.parent != null && hitInfo.collider.gameObject.transform.parent.parent != null && hitInfo.collider.gameObject.transform.parent.parent.GetComponent(typeof(TurretStateMaster)) != null)
				{
					TurretStateMaster turretStateMaster = hitInfo.collider.gameObject.transform.parent.parent.GetComponent(typeof(TurretStateMaster)) as TurretStateMaster;
					turretStateMaster.Hit(hitInfo.collider.gameObject.transform.parent.parent.gameObject, currentDamage);
					_player.transform.LookAt(hitInfo.collider.transform.position);
					Transform obj6 = _player.transform;
					Vector3 eulerAngles2 = new Vector3(0f, _player.transform.eulerAngles.y, 0f);
					obj6.eulerAngles = eulerAngles2;
					_hitSomething = true;
					return;
				}
				BreakableObject breakableObject = hitInfo.collider.gameObject.GetComponent(typeof(BreakableObject)) as BreakableObject;
				if (breakableObject != null)
				{
					breakableObject.HitObject(10f);
					_hitSomething = true;
					_player.transform.LookAt(hitInfo.collider.transform.position);
					Transform obj7 = _player.transform;
					Vector3 eulerAngles3 = new Vector3(0f, _player.transform.eulerAngles.y, 0f);
					obj7.eulerAngles = eulerAngles3;
					return;
				}
				ObjDestroyBreakablePart objDestroyBreakablePart = hitInfo.collider.gameObject.GetComponent(typeof(ObjDestroyBreakablePart)) as ObjDestroyBreakablePart;
				if (objDestroyBreakablePart != null)
				{
					objDestroyBreakablePart.HitObject(10f);
					_hitSomething = true;
					_player.transform.LookAt(hitInfo.collider.transform.position);
					Transform obj8 = _player.transform;
					Vector3 eulerAngles4 = new Vector3(0f, _player.transform.eulerAngles.y, 0f);
					obj8.eulerAngles = eulerAngles4;
					return;
				}
				float distance;
				GameObject closestEnemy = DroidBrainMaster.GetClosestEnemy(_player, _team, out distance);
				if (closestEnemy != null && distance < 2f)
				{
					if (DroidBrainMaster.Attack(_player, _team, currentDamage, _isComboAttack))
					{
						_hitSomething = true;
					}
					_player.transform.LookAt(closestEnemy.transform.position);
					Transform obj9 = _player.transform;
					Vector3 eulerAngles5 = new Vector3(0f, _player.transform.eulerAngles.y, 0f);
					obj9.eulerAngles = eulerAngles5;
				}
				return;
			}
			GameObject[] enemyList = CharacterManager.GetEnemyList(PlayerStateMaster.instance.team);
			for (int i = 0; i < enemyList.Length; i++)
			{
				if (CharacterSight.IsEnemyInsideCone(_player, enemyList[i], 0.5f, 180f))
				{
					DroidBrainMaster.Attack(_player, _team, currentDamage, _isComboAttack);
					_hitSomething = true;
					_player.transform.LookAt(enemyList[i].transform.position);
					Transform obj10 = _player.transform;
					Vector3 eulerAngles6 = new Vector3(0f, _player.transform.eulerAngles.y, 0f);
					obj10.eulerAngles = eulerAngles6;
				}
			}
		}
		else
		{
			float distance2;
			GameObject closestEnemy2 = DroidBrainMaster.GetClosestEnemy(_player, _team, out distance2);
			if (closestEnemy2 != null && distance2 < 3f)
			{
				_player.transform.LookAt(closestEnemy2.transform.position);
				Transform obj11 = _player.transform;
				Vector3 eulerAngles7 = new Vector3(0f, _player.transform.eulerAngles.y, 0f);
				obj11.eulerAngles = eulerAngles7;
			}
		}
	}

	private void LateUpdate()
	{
		lastRayBasePos = rayBasePos;
	}

	public void Enable()
	{
		Enable(hitIsCombo: false);
	}

	public void Enable(bool hitIsCombo)
	{
		_accumTime = 0f;
		_enabled = true;
		_hitSomething = false;
		_isComboAttack = hitIsCombo;
	}
}
