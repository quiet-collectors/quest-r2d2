using UnityEngine;

public class DroidIdle : MonoBehaviour, IState
{
	private const float TIME_IDLE_1 = 2f;

	private const float TIME_IDLE_2 = 2f;

	private const float TIME_IDLE_3 = 3.8f;

	private DroidStateMaster _sm;

	private float accumTime;

	private LegoCharacterProps _lcp;

	private Transform _weaponFirePoint;

	private Transform _weaponHandPoint;

	private float _timeOfAnim;

	private float _shootAtTime;

	private bool _shouldShoot;

	public string Name => base.gameObject.name;

	public void EnterState()
	{
		accumTime = 0f;
		_sm.RemoveAllCaps();
		int nextInt = PseudoRandom.GetNextInt(3);
		_shouldShoot = false;
		switch (nextInt)
		{
		case 0:
			_sm.AddCap(4);
			break;
		case 1:
			_sm.AddCap(5);
			break;
		case 2:
			_sm.AddCap(6);
			_shootAtTime = 3.3f;
			_shouldShoot = true;
			break;
		}
		_lcp = _sm.parentGO.GetComponent(typeof(LegoCharacterProps)) as LegoCharacterProps;
		if (_weaponFirePoint == null)
		{
			BattleDroid battleDroid = _sm.parentGO.GetComponent(typeof(BattleDroid)) as BattleDroid;
			_weaponFirePoint = battleDroid.GetWeaponFirePoint();
			_weaponHandPoint = battleDroid.GetWeaponHandPoint();
		}
	}

	public void LeaveState()
	{
	}

	public void SetActive(bool active)
	{
		base.gameObject.active = active;
	}

	public void SetStateManager(StateMaster sm)
	{
		_sm = sm as DroidStateMaster;
	}

	public void HeavyUpdate()
	{
	}

	private void Update()
	{
		if (Options.OnPause || !_sm.ShouldThink())
		{
			return;
		}
		accumTime += Time.deltaTime;
		if (_shootAtTime > 0f && accumTime > _shootAtTime)
		{
			if (_shouldShoot && _sm.droidType == DroidStateMaster.DroidType.Simple)
			{
				BulletManager.Shoot(_lcp.team, _weaponFirePoint, _weaponFirePoint.position + (_weaponFirePoint.position - _weaponHandPoint.position), 0f, _sm.parentGO.transform);
			}
			_shootAtTime = 0f;
		}
		else if (accumTime > _sm.ActionMatcher.avatarAnimation[_sm.ActionMatcher.currentAnimName].length)
		{
			_sm.RemoveAllCaps();
			if (_sm.debugIA)
			{
				_sm.Notify("IDLE", "Change to PATROL. Idle anims has finished.");
			}
			_sm.ChangeState("Patrol");
		}
	}
}
