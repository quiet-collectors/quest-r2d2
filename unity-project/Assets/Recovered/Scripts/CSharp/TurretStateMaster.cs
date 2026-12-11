using UnityEngine;

public class TurretStateMaster : MonoBehaviour
{
	private enum States
	{
		IDLE,
		SHOW,
		HIDE,
		SHOOT,
		DEATH
	}

	public float sightRadius;

	public float rotationSpeed = 2.5f;

	public GameObject turret;

	public float shootInterval = 1.5f;

	public float damage = 15f;

	public float life = 100f;

	public GameObject top;

	private float shootTimer;

	private GameObject currentEnemy;

	private States currentState;

	private Team _team;

	private bool _playAnimation;

	private Transform _shootSpotA;

	private Transform _shootSpotB;

	private GameObject _explotion;

	private bool _doShot;

	public bool DoShot
	{
		get
		{
			return _doShot;
		}
		set
		{
			_doShot = value;
		}
	}

	private void Start()
	{
		LegoCharacterProps legoCharacterProps = base.gameObject.GetComponent(typeof(LegoCharacterProps)) as LegoCharacterProps;
		_team = legoCharacterProps.team;
		shootTimer = shootInterval;
		Component[] componentsInChildren = base.gameObject.GetComponentsInChildren(typeof(Transform));
		int num = componentsInChildren.Length;
		for (int i = 0; i < num; i++)
		{
			Transform transform = (Transform)componentsInChildren[i];
			if (transform.name == "ShootSpotA")
			{
				_shootSpotA = transform;
			}
			else if (transform.name == "ShootSpotB")
			{
				_shootSpotB = transform;
			}
		}
	}

	private void Update()
	{
		switch (currentState)
		{
		case States.IDLE:
		{
			GameObject gameObject = EnemyAtSight();
			if (gameObject != null)
			{
				currentEnemy = gameObject;
				currentState = States.SHOW;
				SoundManager.PlaySound(base.transform.position, SndId.SND_TURRET_UP);
			}
			break;
		}
		case States.SHOW:
			if (!CombatHandler.instance.activeEnemies.Contains(base.gameObject))
			{
				CombatHandler.instance.activeEnemies.Add(base.gameObject);
			}
			if (!_playAnimation)
			{
				_playAnimation = true;
				base.GetComponent<Animation>().Play("appears");
			}
			if (!base.GetComponent<Animation>().isPlaying)
			{
				_playAnimation = false;
				currentState = States.SHOOT;
			}
			break;
		case States.HIDE:
		{
			if (CombatHandler.instance.activeEnemies.Contains(base.gameObject))
			{
				CombatHandler.instance.activeEnemies.Remove(base.gameObject);
			}
			if (!_playAnimation)
			{
				_playAnimation = true;
				base.GetComponent<Animation>().Play("hides");
			}
			float t = Mathf.Min(rotationSpeed * Time.deltaTime, 1f);
			turret.transform.rotation = Quaternion.Lerp(turret.transform.rotation, base.transform.rotation, 5f);
			Transform obj2 = turret.transform;
			Vector3 localEulerAngles2 = new Vector3(0f, 0f, turret.transform.localEulerAngles.z);
			obj2.localEulerAngles = localEulerAngles2;
			if (!base.GetComponent<Animation>().isPlaying)
			{
				Transform obj3 = turret.transform;
				Vector3 localEulerAngles3 = new Vector3(0f, 0f, 0f);
				obj3.localEulerAngles = localEulerAngles3;
				_playAnimation = false;
				currentState = States.IDLE;
			}
			break;
		}
		case States.SHOOT:
		{
			GameObject gameObject = EnemyAtSight();
			if (gameObject == null)
			{
				currentState = States.HIDE;
				SoundManager.PlaySound(base.transform.position, SndId.SND_TURRET_DOWN);
			}
			Quaternion b = Quaternion.LookRotation(currentEnemy.transform.position - base.transform.position);
			float t = Mathf.Min(rotationSpeed * Time.deltaTime, 1f);
			turret.transform.rotation = Quaternion.Lerp(turret.transform.rotation, b, t);
			Transform obj = turret.transform;
			Vector3 localEulerAngles = new Vector3(0f, 0f, turret.transform.localEulerAngles.z);
			obj.localEulerAngles = localEulerAngles;
			shootTimer -= Time.deltaTime;
			if (shootTimer < 0f)
			{
				shootTimer = shootInterval;
				BulletManager.Shoot(_team, _shootSpotA, currentEnemy.transform.position, damage, base.transform);
				BulletManager.Shoot(_team, _shootSpotB, currentEnemy.transform.position, damage, base.transform);
				SoundManager.PlaySound(base.transform.position, SndId.SND_TURRET_FIRE);
			}
			break;
		}
		case States.DEATH:
			turret.SetActiveRecursively(state: false);
			if (!_explotion.GetComponent<Animation>().isPlaying)
			{
				Object.Destroy(_explotion);
				base.enabled = false;
			}
			break;
		}
	}

	public GameObject EnemyAtSight()
	{
		GameObject[] enemyList = CharacterManager.GetEnemyList(_team);
		float num = float.PositiveInfinity;
		int num2 = -1;
		for (int i = 0; i < enemyList.Length; i++)
		{
			Vector3 position = enemyList[i].transform.position;
			position.y -= enemyList[i].GetComponent<Collider>().bounds.size.y / 2f;
			if (Vector3Util.DistanceXZ(top.transform.position, position) < 0.6f)
			{
				return null;
			}
			float num3 = Vector3.Distance(base.transform.position, enemyList[i].transform.position);
			if (num3 < sightRadius && num3 < num)
			{
				num = num3;
				currentEnemy = enemyList[i];
				num2 = i;
			}
		}
		if (num2 != -1)
		{
			return enemyList[num2];
		}
		return null;
	}

	public void Hit(GameObject go, float damage)
	{
		life -= damage;
		if (life < 0f)
		{
			currentState = States.DEATH;
			_explotion = FXManager.instance.GetFXWithCopy(FXID.EXPLOSION_GENERIC, base.transform.position, base.transform.rotation);
			_explotion.GetComponent<Animation>().Play();
			SoundManager.PlaySound(base.transform.position, SndId.SND_EXPLOSION_SMALL);
		}
	}
}
