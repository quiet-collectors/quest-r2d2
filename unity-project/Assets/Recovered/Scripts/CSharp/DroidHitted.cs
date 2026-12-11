using UnityEngine;

public class DroidHitted : MonoBehaviour, IState
{
	private float _accumTime;

	private float _accumTimeFallback;

	private DroidStateMaster _sm;

	private Quaternion _rotFrom;

	private Quaternion _rotTo;

	private CharacterController _cc;

	private BattleDroid _bd;

	private GameObject _enemy;

	private bool _dashHit;

	public string Name => base.gameObject.name;

	public void EnterState()
	{
		_accumTime = 0f;
		_accumTimeFallback = 0f;
		_sm.RewindCurrentAction();
		_sm.AddCap(0);
		_rotFrom = _sm.parentGO.transform.rotation;
		_enemy = _sm.GetClosestEnemy();
		if (_enemy != null)
		{
			_sm.parentGO.transform.LookAt(_enemy.transform.position);
			Transform obj = _sm.parentGO.transform;
			Vector3 eulerAngles = new Vector3(0f, _sm.parentGO.transform.eulerAngles.y, 0f);
			obj.eulerAngles = eulerAngles;
			_rotTo = _sm.parentGO.transform.rotation;
			_sm.parentGO.transform.rotation = _rotFrom;
		}
		else
		{
			_rotTo = _rotFrom;
		}
		if (_cc == null)
		{
			_cc = _sm.parentGO.GetComponent(typeof(CharacterController)) as CharacterController;
		}
		if (_bd == null)
		{
			_bd = _sm.parentGO.GetComponent(typeof(BattleDroid)) as BattleDroid;
		}
		ParticleManager.EmitSparks(_sm.parentGO.transform.position, _sm.parentGO.transform, _sm.hitSparksLifeTime);
		if (_sm.npcType == DroidStateMaster.NPCType.Droid)
		{
			int energy = _bd.GetEnergy();
			if (energy < 40)
			{
				ParticleManager.EmitSmoke(_bd.GetHitPoint1().position, _bd.GetHitPoint1(), 3f);
			}
			else if (energy < 60)
			{
				ParticleManager.EmitSmoke(_bd.GetHitPoint2().position, _bd.GetHitPoint2(), 3f);
			}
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
		if (Options.OnPause)
		{
			return;
		}
		_accumTime += Time.deltaTime;
		if (_accumTime > _sm.hittedTime)
		{
			_sm.RemoveAllCaps();
			if (_sm.debugIA)
			{
				_sm.Notify("HITTED", "Change to COMBAT. TimeCounter.");
			}
			_sm.ChangeState("Combat");
		}
		else
		{
			GameObject gameObject = base.gameObject.transform.parent.parent.gameObject;
			gameObject.transform.rotation = Quaternion.Slerp(_rotFrom, _rotTo, _accumTime / _sm.hittedTime);
		}
		_accumTimeFallback += Time.deltaTime;
		if (_accumTimeFallback < _sm.fallBackTimeAtHit)
		{
			fallback(_accumTimeFallback / _sm.fallBackTimeAtHit);
		}
	}

	private void fallback(float t)
	{
		if (isFloorUnderMyFeet())
		{
			if (_enemy == null)
			{
				Debug.Log("Enemy is null");
				return;
			}
			Vector3 vector = _sm.parentGO.transform.position - _enemy.transform.position;
			vector = new Vector3(vector.x, 0f, vector.z);
			vector.Normalize();
			_cc.SimpleMove(vector * 3f * (1f - t));
		}
	}

	private bool isFloorUnderMyFeet()
	{
		float distance = 2f;
		RaycastHit hitInfo;
		return Physics.Raycast(direction: new Vector3(0f, -1f, 0f), origin: _sm.parentGO.transform.position, hitInfo: out hitInfo, maxDistance: distance, layerMask: 1048576);
	}
}
