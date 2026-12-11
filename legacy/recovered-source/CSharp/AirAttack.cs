using UnityEngine;

public class AirAttack : BaseState
{
	private bool _doOnce;

	private bool _grounded;

	private Vector3 _thrustForce;

	private LightSaberRay[] _lightSaberRays;

	private bool _locked;

	private ComboStats _cs;

	public override void Awake()
	{
		base.Awake();
	}

	public override void Start()
	{
		_name = 8;
		_gravityDriven = false;
		GetSabers();
		ActiveTrail(active: false);
		ComboAnimHack comboAnimHack = player.GetComponent(typeof(ComboAnimHack)) as ComboAnimHack;
		_actionMatcher.avatarAnimation["jumpAttackUp"].speed = comboAnimHack.airFallAttackSpeed;
		_actionMatcher.avatarAnimation["jumpAttackDown"].speed = comboAnimHack.airGroundAttackSpeed;
		Component[] componentsInChildren = player.GetComponentsInChildren(typeof(LightSaberRay));
		if (componentsInChildren != null)
		{
			_lightSaberRays = new LightSaberRay[componentsInChildren.Length];
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				_lightSaberRays[i] = componentsInChildren[i] as LightSaberRay;
			}
		}
		_cs = player.GetComponent(typeof(ComboStats)) as ComboStats;
	}

	public override void Falling()
	{
	}

	public override void Move()
	{
	}

	public override void Wake()
	{
		_doOnce = false;
		_actionMatcher.matchCaps.Add(24L);
	}

	public override void Sleep()
	{
		base.Sleep();
		_actionMatcher.matchCaps.Clear();
		ActiveTrail(active: false);
		_doOnce = false;
		_locked = false;
	}

	public override void FixedUpdate()
	{
		_grounded = (_flags & CollisionFlags.Below) != 0;
		if (_grounded)
		{
			if (!_doOnce)
			{
				_doOnce = true;
				_actionMatcher.matchCaps.Remove(24L);
				_actionMatcher.matchCaps.Add(25L);
				ActiveTrail(active: true);
				SoundManager.PlaySound(player.transform.position, SndId.SND_LS_MOTION_2);
				_thrustForce = Vector3.zero;
			}
			for (int i = 0; i < _lightSaberRays.Length; i++)
			{
				_lightSaberRays[i].Enable(hitIsCombo: true);
				_lightSaberRays[i].currentDamage = _cs.airAttackDamage;
			}
		}
		else if (!_doOnce)
		{
			Collider[] array = Physics.OverlapSphere(player.transform.position, _fs.airAttackRadius);
			if (array != null)
			{
				if (!_locked)
				{
					float num = float.PositiveInfinity;
					GameObject gameObject = null;
					Vector3 zero = Vector3.zero;
					Collider[] array2 = array;
					int num2 = array2.Length;
					for (int j = 0; j < num2; j++)
					{
						Collider collider = array2[j];
						DroidStateMaster droidStateMaster = collider.GetComponentInChildren(typeof(DroidStateMaster)) as DroidStateMaster;
						if (!(droidStateMaster != null) || !(collider.bounds.max.y < _controller.bounds.max.y) || !CharacterSight.IsEnemyInsideCone(player, collider.gameObject, _fs.airAttackRadius, _fs.airAttackConeSight))
						{
							continue;
						}
						string state = droidStateMaster.GetState();
						if (state != "Death" && state != "Stunned")
						{
							float num3 = Vector3.Distance(collider.transform.position, player.transform.position);
							if (num > num3)
							{
								num = num3;
								gameObject = collider.gameObject;
								zero.x = collider.transform.position.x - player.transform.position.x;
								zero.y = collider.bounds.max.y - _controller.bounds.max.y;
								zero.z = collider.transform.position.z - player.transform.position.z;
								float num4 = collider.bounds.extents.magnitude + _controller.bounds.extents.magnitude;
								Vector3 normalized = zero.normalized;
								zero.x -= normalized.x * num4;
								zero.z -= normalized.z * num4;
							}
						}
					}
					if (gameObject == null)
					{
						_thrustForce = _fs.airAttackForce;
						_thrustForce = player.transform.TransformDirection(_thrustForce);
					}
					else
					{
						_thrustForce = zero.normalized * _fs.airAttackSpeed;
						_locked = true;
					}
				}
			}
			else
			{
				_thrustForce = _fs.airAttackForce;
				_thrustForce = player.transform.TransformDirection(_thrustForce);
			}
		}
		if (_doOnce)
		{
			float length = _actionMatcher.avatarAnimation["jumpAttackDown"].length;
			float time = _actionMatcher.avatarAnimation["jumpAttackDown"].time;
			if (time > length)
			{
				SwapState(0);
			}
		}
		BaseState.direction = _thrustForce;
	}
}
