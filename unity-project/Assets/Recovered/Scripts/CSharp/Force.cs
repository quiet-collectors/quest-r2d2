using System.Collections.Generic;
using UnityEngine;

public class Force : BaseState
{
	private enum State
	{
		CHARGE,
		HOLD,
		RELEASE,
		BUILDING
	}

	private ForceStats _forceStats;

	private UpgradeStats _upgradeStats;

	private float _timer;

	private GameObject _chargeFX;

	private Component[] _rendererComponents;

	private float _colorTimer;

	private Collider[] enemiesInRange;

	private List<GameObject> _target;

	private GameObject closestEnemy;

	private GameObject explodeFX;

	private State _state;

	private ObjBuild _buildLevelObjective;

	public override void Awake()
	{
		base.Awake();
		_name = 11;
		_forceStats = player.GetComponent(typeof(ForceStats)) as ForceStats;
		_upgradeStats = player.GetComponent(typeof(UpgradeStats)) as UpgradeStats;
		_target = new List<GameObject>();
	}

	public override void Wake()
	{
		BaseState.direction.x = 0f;
		BaseState.direction.z = 0f;
		_colorTimer = 0f;
		_actionMatcher.matchCaps.Add(32L);
		SoundManager.PlaySound(player.transform.position, SndId.SND_FORCE_START);
		if (PlayerStateMaster.instance.team == Team.REPUBLIC)
		{
			_chargeFX = FXManager.instance.GetFXWithCopy(FXID.FORCE_CHARGE, Vector3.zero, Quaternion.identity);
		}
		else
		{
			_chargeFX = FXManager.instance.GetFXWithCopy(FXID.FORCE_DARK_CHARGE, Vector3.zero, Quaternion.identity);
		}
		Animation animation = player.GetComponentInChildren(typeof(Animation)) as Animation;
		_chargeFX.transform.parent = animation.gameObject.transform;
		_chargeFX.transform.localPosition = Vector3.zero;
		_state = State.CHARGE;
		_rendererComponents = _chargeFX.GetComponentsInChildren(typeof(Renderer));
		collectTargetInfo();
	}

	public override void Sleep()
	{
		base.Sleep();
		_actionMatcher.matchCaps.Clear();
		Object.Destroy(_chargeFX);
		Object.Destroy(explodeFX);
		List<GameObject>.Enumerator enumerator = _target.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				GameObject current = enumerator.Current;
				Object.Destroy(current);
			}
		}
		finally
		{
			enumerator.Dispose();
		}
		if (_buildLevelObjective != null)
		{
			_buildLevelObjective.StopBuilding();
		}
	}

	public override void Move()
	{
	}

	public override void Move(Vector3 move)
	{
	}

	public override void FixedUpdate()
	{
		switch (_state)
		{
		case State.CHARGE:
		{
			_colorTimer += Time.deltaTime;
			Component[] rendererComponents = _rendererComponents;
			int num = rendererComponents.Length;
			for (int i = 0; i < num; i++)
			{
				Component component = rendererComponents[i];
				Renderer renderer = component as Renderer;
				Color color = renderer.material.GetColor("_TintColor");
				Material material = renderer.material;
				Color color2 = new Color(color.r, color.g, color.b, _colorTimer * _forceStats.forceFadeFX);
				material.SetColor("_TintColor", color2);
			}
			if (_actionMatcher.avatarAnimation["forceCharge"].time > _actionMatcher.avatarAnimation["forceCharge"].length)
			{
				SoundManager.PlaySound(player.transform.position, SndId.SND_FORCE_LOOP);
				_actionMatcher.matchCaps.Remove(32L);
				_actionMatcher.matchCaps.Add(33L);
				if (PlayerSession.IsLoaded())
				{
					_timer = _upgradeStats.forceChargeSpeed[PlayerSession.characterPrg[PlayerSession.selectedCharacter].forceChargeSpeedUpgrades];
				}
				else
				{
					_timer = _forceStats.forceChargeTimer;
				}
				_state = State.HOLD;
			}
			break;
		}
		case State.HOLD:
			_timer -= Time.deltaTime;
			if (!(_timer < 0f))
			{
				break;
			}
			SoundManager.PlaySound(player.transform.position, SndId.SND_FORCE_END);
			if (isInsideBuildObjective())
			{
				if (_buildLevelObjective != null)
				{
					_buildLevelObjective.StartBuilding();
					_state = State.BUILDING;
				}
				else
				{
					_state = State.RELEASE;
				}
			}
			else
			{
				_actionMatcher.matchCaps.Remove(33L);
				_actionMatcher.matchCaps.Add(34L);
				Debug.Log(_actionMatcher.avatarAnimation["forceRelease"].speed);
				hitClosestTarget();
				hitTarget();
				_state = State.RELEASE;
			}
			break;
		case State.RELEASE:
			if (_actionMatcher.avatarAnimation["forceRelease"].time > _actionMatcher.avatarAnimation["forceRelease"].length)
			{
				SwapState(0);
			}
			break;
		case State.BUILDING:
			if (_buildLevelObjective.IsBuilt())
			{
				_actionMatcher.matchCaps.Remove(33L);
				_actionMatcher.matchCaps.Add(34L);
				_state = State.RELEASE;
			}
			break;
		}
	}

	private bool isInsideBuildObjective()
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag("Objective");
		if (gameObject != null)
		{
			_buildLevelObjective = gameObject.GetComponent(typeof(ObjBuild)) as ObjBuild;
			if (_buildLevelObjective != null && !_buildLevelObjective.IsBuilt())
			{
				return _buildLevelObjective.IsReadyForBuilding();
			}
		}
		return false;
	}

	private void collectTargetInfo()
	{
		_target.Clear();
		float radius = ((!PlayerSession.IsLoaded()) ? _forceStats.forceFromPlayerRadius : _upgradeStats.forceFromAvatarRadio[PlayerSession.characterPrg[PlayerSession.selectedCharacter].forceHitRadiusUpgrades]);
		enemiesInRange = Physics.OverlapSphere(player.transform.position, radius);
		if (enemiesInRange == null)
		{
			return;
		}
		float num = float.PositiveInfinity;
		closestEnemy = null;
		BattleDroid battleDroid = null;
		Collider[] array = enemiesInRange;
		int num2 = array.Length;
		for (int i = 0; i < num2; i++)
		{
			Collider collider = array[i];
			battleDroid = collider.gameObject.GetComponentInChildren(typeof(BattleDroid)) as BattleDroid;
			if (battleDroid != null && battleDroid.GetStateMaster().GetTeam() != PlayerStateMaster.instance.team)
			{
				float num3 = Vector3.Distance(player.transform.position, collider.transform.position);
				if (num3 < num)
				{
					num = num3;
					closestEnemy = collider.gameObject;
				}
			}
		}
		if (closestEnemy != null)
		{
			enemiesInRange = Physics.OverlapSphere(closestEnemy.transform.position, radius);
			_target.Add(FXManager.instance.GetFXWithCopy(FXID.FORCE_ENEMY, closestEnemy.transform.position, closestEnemy.transform.rotation));
			Transform transform = _target[_target.Count - 1].transform;
			Vector3 position = new Vector3(closestEnemy.transform.position.x, closestEnemy.transform.position.y - closestEnemy.GetComponent<Collider>().bounds.size.y / 2f, closestEnemy.transform.position.z);
			transform.position = position;
			_target[_target.Count - 1].transform.parent = closestEnemy.transform;
		}
		Collider[] array2 = enemiesInRange;
		int num4 = array2.Length;
		for (int j = 0; j < num4; j++)
		{
			Collider collider2 = array2[j];
			if (collider2.gameObject != closestEnemy)
			{
				battleDroid = collider2.gameObject.GetComponentInChildren(typeof(BattleDroid)) as BattleDroid;
				if (battleDroid != null && battleDroid.GetStateMaster().GetTeam() != PlayerStateMaster.instance.team)
				{
					_target.Add(FXManager.instance.GetFXWithCopy(FXID.FORCE_ENEMY, collider2.gameObject.transform.position, collider2.gameObject.transform.rotation));
					Transform transform2 = _target[_target.Count - 1].transform;
					Vector3 position2 = new Vector3(collider2.gameObject.transform.position.x, collider2.gameObject.transform.position.y - collider2.bounds.size.y / 2f, collider2.gameObject.transform.position.z);
					transform2.position = position2;
					_target[_target.Count - 1].transform.parent = collider2.gameObject.transform;
				}
			}
		}
	}

	private void hitTarget()
	{
		if (_target.Count <= 0)
		{
			return;
		}
		if (PlayerStateMaster.instance.team == Team.REPUBLIC)
		{
			explodeFX = FXManager.instance.GetFXWithCopy(FXID.FORCE_EXPLODE, closestEnemy.transform.position, closestEnemy.transform.rotation);
		}
		else
		{
			explodeFX = FXManager.instance.GetFXWithCopy(FXID.FORCE_DARK_EXPLODE, closestEnemy.transform.position, closestEnemy.transform.rotation);
		}
		Collider[] array = enemiesInRange;
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			Collider collider = array[i];
			BattleDroid battleDroid = collider.gameObject.GetComponentInChildren(typeof(BattleDroid)) as BattleDroid;
			if (battleDroid != null && battleDroid.GetStateMaster().GetTeam() != PlayerStateMaster.instance.team)
			{
				SoundManager.PlaySound(collider.gameObject.transform.position, SndId.SND_FORCE_BLOWING_UP);
				battleDroid.Hit(damage: (!PlayerSession.IsLoaded()) ? _forceStats.forceDamage : _upgradeStats.forceDamage[PlayerSession.characterPrg[PlayerSession.selectedCharacter].forceDamageUpgrades], from: player, stun: true);
			}
		}
	}

	private void hitClosestTarget()
	{
		if (!(closestEnemy != null))
		{
			return;
		}
		if (explodeFX != null)
		{
			Vector3 zero = Vector3.zero;
			zero.x = closestEnemy.transform.position.x;
			zero.y = closestEnemy.transform.position.y - closestEnemy.GetComponent<Collider>().bounds.size.y / 2f;
			zero.z = closestEnemy.transform.position.z;
			explodeFX.transform.position = zero;
		}
		List<GameObject>.Enumerator enumerator = _target.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				GameObject current = enumerator.Current;
				Vector3 zero2 = Vector3.zero;
				if (current != null && current.transform.parent != null)
				{
					zero2.x = current.transform.parent.position.x;
					zero2.y = current.transform.parent.position.y - current.transform.parent.GetComponent<Collider>().bounds.size.y / 2f;
					zero2.z = current.transform.parent.position.z;
					current.transform.position = zero2;
				}
			}
		}
		finally
		{
			enumerator.Dispose();
		}
	}
}
