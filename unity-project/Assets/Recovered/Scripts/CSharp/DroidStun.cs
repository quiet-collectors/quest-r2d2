using UnityEngine;

public class DroidStun : MonoBehaviour, IState
{
	private float _accumTime;

	private float _accumTimeFallback;

	private DroidStateMaster _sm;

	private CharacterController _cc;

	private bool _isStunned;

	public string Name => base.gameObject.name;

	public void EnterState()
	{
		_accumTime = 0f;
		_sm.RemoveAllCaps();
		_sm.AddCap(2);
		_cc = _sm.parentGO.GetComponentInChildren(typeof(CharacterController)) as CharacterController;
		_isStunned = true;
		if (_sm.npcType == DroidStateMaster.NPCType.Droid)
		{
			SoundManager.PlaySound(_sm.parentGO.transform.position, SndId.SND_FALL_DROID);
		}
		else
		{
			SoundManager.PlaySound(_sm.parentGO.transform.position, SndId.SND_FALL_TROOPER);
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
		if (_isStunned)
		{
			if (_accumTime > 1f)
			{
				_sm.RemoveAllCaps();
				_sm.AddCap(1);
				_accumTime = 0f;
				_isStunned = false;
			}
			_accumTimeFallback += Time.deltaTime;
			if (_accumTimeFallback < 0.8f)
			{
				fallback(_accumTimeFallback / 0.8f);
			}
		}
		else if (_accumTime > 1f)
		{
			_sm.RemoveAllCaps();
			if (_sm.debugIA)
			{
				_sm.Notify("STUNNED", "Change to COMBAT. TimeCounter.");
			}
			_sm.ChangeState("Combat");
		}
	}

	private void fallback(float t)
	{
		if (isFloorUnderMyFeet())
		{
			GameObject closestEnemy = _sm.GetClosestEnemy();
			if (!(closestEnemy == null))
			{
				Vector3 vector = _sm.parentGO.transform.position - closestEnemy.transform.position;
				vector = new Vector3(vector.x, 0f, vector.z);
				vector.Normalize();
				_cc.SimpleMove(vector * 3f * (1f - t));
			}
		}
	}

	private bool isFloorUnderMyFeet()
	{
		float distance = 2f;
		RaycastHit hitInfo;
		return Physics.Raycast(direction: new Vector3(0f, -1f, 0f), origin: _sm.parentGO.transform.position, hitInfo: out hitInfo, maxDistance: distance, layerMask: 1048576);
	}
}
