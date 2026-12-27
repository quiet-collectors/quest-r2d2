using System;
using System.Collections.Generic;
using UnityEngine;

public class BattleDroid : MonoBehaviour, IAvatar, IDamageable
{
	public const int CAP_HIT = 0;

	public const int CAP_GETUP = 1;

	public const int CAP_DEATH = 2;

	public const int CAP_SHOOT = 3;

	public const int CAP_IDLE_1 = 4;

	public const int CAP_IDLE_2 = 5;

	public const int CAP_IDLE_3 = 6;

	public const int CAP_MOVE_BACKWARD = 7;

	public const int CAP_SHOOT_2 = 8;

	public const int ANM_DEATH = 0;

	public const int ANM_GETUP = 1;

	public const int ANM_HIT = 2;

	public const int ANM_IDLE_1 = 3;

	public const int ANM_IDLE_2 = 4;

	public const int ANM_IDLE_3 = 5;

	public const int ANM_RECOIL = 6;

	public const int ANM_RUN = 7;

	public const int ANM_STAND = 8;

	public const int ANM_WALK = 9;

	public const int ANM_RECOIL_2 = 10;

	public string[] animNames = new string[11]
	{
		"death", "getUp", "hit", "idle01", "idle02", "idle03", "recoil", "run", "stand", "walk",
		"recoilCodyLeft"
	};

	public List<Action> actionList;

	public WeaponType weaponType;

	public int initialLifeEnery = 100;

	private GameObject weapon;

	private Transform _weaponFirePoint;

	private Transform _weaponHandPoint;

	private Transform _weaponFirePoint2;

	private Transform _hitPoint1;

	private Transform _hitPoint2;

	private DroidStateMaster _stateMaster;

	private int _lifeEnergy;

	public int GetActionCount()
	{
		return actionList.Count;
	}

	public Action GetAction(int idx)
	{
		return actionList[idx];
	}

	public void Start()
	{
		attachWeapon();
		_stateMaster = base.gameObject.GetComponentInChildren(typeof(DroidStateMaster)) as DroidStateMaster;
		_lifeEnergy = initialLifeEnery;
		actionList = new List<Action>();
		Action action = new Action();
		action.name = animNames[3];
		action.animName = animNames[3];
		action.capsOn.Add(new long[1] { 4L });
		action.capsOff.Add(new long[0]);
		action.wrapMode = WrapMode.Loop;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[4];
		action.animName = animNames[4];
		action.capsOn.Add(new long[1] { 5L });
		action.capsOff.Add(new long[0]);
		action.wrapMode = WrapMode.Loop;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[5];
		action.animName = animNames[5];
		action.capsOn.Add(new long[1] { 6L });
		action.capsOff.Add(new long[0]);
		action.wrapMode = WrapMode.Loop;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[8];
		action.animName = animNames[8];
		action.capsOff.Add(new long[6] { 0L, 1L, 2L, 3L, 8L, 7L });
		action.wrapMode = WrapMode.Loop;
		action.speedMin = 0f;
		action.speedMax = 0.2f;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[9];
		action.animName = animNames[9];
		action.capsOff.Add(new long[4] { 0L, 1L, 2L, 3L });
		action.wrapMode = WrapMode.Loop;
		action.speedMin = 0.2f;
		action.speedMax = 1.2f;
		actionList.Add(action);
		action = new Action();
		action.name = "WALK_BACK";
		action.animName = animNames[9];
		action.capsOn.Add(new long[1] { 7L });
		action.capsOff.Add(new long[4] { 0L, 1L, 2L, 3L });
		action.wrapMode = WrapMode.Loop;
		action.speedMin = 0f;
		action.speedMax = 1.2f;
		action.playInReverse = true;
		action.playSpeed = 1.5f;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[7];
		action.animName = animNames[7];
		action.capsOff.Add(new long[4] { 0L, 1L, 2L, 3L });
		action.wrapMode = WrapMode.Loop;
		action.speedMin = 1.2f;
		action.speedMax = 5f;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[6];
		action.animName = animNames[6];
		action.capsOn.Add(new long[1] { 3L });
		action.capsOff.Add(new long[0]);
		action.wrapMode = WrapMode.Once;
		action.speedMin = 0f;
		action.speedMax = 5f;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[2];
		action.animName = animNames[2];
		action.capsOn.Add(new long[1]);
		action.capsOff.Add(new long[0]);
		action.wrapMode = WrapMode.ClampForever;
		action.speedMin = 0f;
		action.speedMax = 5f;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[1];
		action.animName = animNames[1];
		action.capsOn.Add(new long[1] { 1L });
		action.capsOff.Add(new long[0]);
		action.wrapMode = WrapMode.ClampForever;
		action.speedMin = 0f;
		action.speedMax = 5f;
		actionList.Add(action);
		action = new Action();
		action.name = animNames[0];
		action.animName = animNames[0];
		action.capsOn.Add(new long[1] { 2L });
		action.capsOff.Add(new long[0]);
		action.wrapMode = WrapMode.ClampForever;
		action.speedMin = 0f;
		action.speedMax = 5f;
		actionList.Add(action);
		if (weaponType == WeaponType.HANDGUN)
		{
			action = new Action();
			action.name = animNames[10];
			action.animName = animNames[10];
			action.capsOn.Add(new long[1] { 8L });
			action.capsOff.Add(new long[0]);
			action.wrapMode = WrapMode.Once;
			actionList.Add(action);
		}
	}

	private void attachWeapon()
	{
		GameObject gameObject = null;
		Component[] componentsInChildren = base.gameObject.GetComponentsInChildren(typeof(Animation));
		if (componentsInChildren.Length > 0)
		{
			gameObject = componentsInChildren[0].gameObject;
		}
		if (gameObject == null)
		{
			return;
		}
		weapon = WeaponFactory.CreateWeapon(weaponType);
		GameObject gameObject2 = null;
		Component[] componentsInChildren2 = gameObject.GetComponentsInChildren(typeof(Transform));
		int num = componentsInChildren2.Length;
		for (int i = 0; i < num; i++)
		{
			Transform transform = (Transform)componentsInChildren2[i];
			if (weaponType == WeaponType.HANDGUN && string.Compare(transform.name, "leftHandNull", ignoreCase: true) == 0)
			{
				gameObject2 = UnityEngine.Object.Instantiate(weapon) as GameObject;
				gameObject2.transform.parent = transform.transform;
				gameObject2.transform.localPosition = Vector3.zero;
				gameObject2.transform.localEulerAngles = Vector3.zero;
			}
			if (string.Compare(transform.name, "rightHandNull", ignoreCase: true) == 0)
			{
				if (weapon != null)
				{
					weapon.transform.parent = transform.transform;
					weapon.transform.localPosition = Vector3.zero;
					weapon.transform.localEulerAngles = Vector3.zero;
				}
				if (weaponType == WeaponType.NONE)
				{
					_weaponFirePoint = transform.transform;
					_weaponHandPoint = transform.transform;
				}
			}
			else if (string.Compare(transform.name, "rightClavicle", ignoreCase: true) == 0)
			{
				_hitPoint1 = transform.transform;
			}
			else if (string.Compare(transform.name, "leftHip", ignoreCase: true) == 0)
			{
				_hitPoint2 = transform.transform;
			}
		}
		if (!(weapon != null))
		{
			return;
		}
		Component[] componentsInChildren3 = weapon.GetComponentsInChildren(typeof(Transform));
		int num2 = componentsInChildren3.Length;
		for (int j = 0; j < num2; j++)
		{
			Transform transform2 = (Transform)componentsInChildren3[j];
			if (string.Compare(transform2.name, "hpFireBlaster", ignoreCase: true) == 0)
			{
				_weaponFirePoint = transform2.transform;
			}
			else if (string.Compare(transform2.name, "hpHandBlaster", ignoreCase: true) == 0)
			{
				_weaponHandPoint = transform2.transform;
			}
		}
		if (weaponType != WeaponType.HANDGUN)
		{
			return;
		}
		Component[] componentsInChildren4 = gameObject2.GetComponentsInChildren(typeof(Transform));
		int num3 = componentsInChildren4.Length;
		for (int k = 0; k < num3; k++)
		{
			Transform transform3 = (Transform)componentsInChildren4[k];
			if (string.Compare(transform3.name, "hpFireBlaster", ignoreCase: true) == 0)
			{
				_weaponFirePoint2 = transform3.transform;
			}
		}
	}

	public Transform GetWeaponFirePoint()
	{
		return _weaponFirePoint;
	}

	public Transform GetWeaponFirePoint2()
	{
		return _weaponFirePoint2;
	}

	public Transform GetWeaponHandPoint()
	{
		return _weaponHandPoint;
	}

	public void Hit(GameObject from, float damage)
	{
		Hit(from, damage, stun: false);
	}

	public void Hit(GameObject from, float damage, bool stun)
	{
		SoundManager.PlaySound(_stateMaster.parentGO.transform.position, SndId.SND_LS_HIT_DROID);
		if (_lifeEnergy <= 0)
		{
			return;
		}
		int lifeEnergy = _lifeEnergy;
		_lifeEnergy = Mathf.Clamp(_lifeEnergy - Convert.ToInt32(damage), 0, initialLifeEnery);
		if (_lifeEnergy == 0)
		{
			_stateMaster.Die();
		}
		else if (CheatMaster.instance.HasCheatEnabled("BERSERKER"))
		{
			if (CheatMaster.instance.CanUseBerserkerCheat())
			{
				_stateMaster.Die();
				CheatMaster.instance.UseBerserkerCheat();
			}
			else if (!_stateMaster.Hit(from, damage, stun))
			{
				_lifeEnergy = lifeEnergy;
			}
		}
		else if (!_stateMaster.Hit(from, damage, stun))
		{
			_lifeEnergy = lifeEnergy;
		}
	}

	public int GetEnergy()
	{
		return _lifeEnergy;
	}

	private void OnTriggerEnter(Collider c)
	{
		if (c.gameObject.name == "DashSphere")
		{
			Hit(c.gameObject, 20f, stun: true);
		}
	}

	public Transform GetHitPoint1()
	{
		return _hitPoint1;
	}

	public Transform GetHitPoint2()
	{
		return _hitPoint2;
	}

	internal void MarkDead()
	{
		_lifeEnergy = 0;
	}

	public bool IsDead()
	{
		return (float)_lifeEnergy == 0f;
	}

	public DroidStateMaster GetStateMaster()
	{
		return _stateMaster;
	}
}
