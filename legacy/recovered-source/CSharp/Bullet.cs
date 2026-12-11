using UnityEngine;

public class Bullet
{
	private const float BULLET_SPEED = 5f;

	private GameObject _bulletGO;

	private bool _isOnAir;

	private Vector3 _from;

	private float _accumTime;

	private Vector3 _translationDir;

	private float _damage;

	private Transform _ownerTransform;

	public Bullet(GameObject bulletGO)
	{
		_bulletGO = bulletGO;
		_bulletGO.SetActiveRecursively(state: false);
		_isOnAir = false;
	}

	public void Update()
	{
		if (Options.OnPause || !_isOnAir)
		{
			return;
		}
		_accumTime += Time.deltaTime;
		Vector3 vector = _from + _translationDir * _accumTime * 5f;
		float num = Vector3.Distance(vector, _bulletGO.transform.position);
		if (num <= 0f)
		{
			return;
		}
		if (Physics.Raycast(_bulletGO.transform.position, _translationDir, out var hitInfo, num))
		{
			BattleDroid battleDroid = hitInfo.transform.gameObject.GetComponent(typeof(BattleDroid)) as BattleDroid;
			if (battleDroid != null)
			{
				battleDroid.Hit(_bulletGO, _damage * 4f);
			}
			else
			{
				PlayerStateMaster playerStateMaster = hitInfo.transform.gameObject.GetComponent(typeof(PlayerStateMaster)) as PlayerStateMaster;
				if (playerStateMaster != null)
				{
					playerStateMaster.Hit(_bulletGO, _damage);
				}
			}
			try
			{
				if (hitInfo.collider.gameObject.transform.parent.parent.GetComponent(typeof(TurretStateMaster)) != null)
				{
					TurretStateMaster turretStateMaster = hitInfo.collider.gameObject.transform.parent.parent.GetComponent(typeof(TurretStateMaster)) as TurretStateMaster;
					turretStateMaster.Hit(_bulletGO, _damage * 4f);
				}
			}
			catch
			{
			}
			if (hitInfo.transform.gameObject.GetComponent(typeof(PickeableItem)) == null)
			{
				DestroyBullet();
			}
			else
			{
				_bulletGO.transform.position = vector;
			}
		}
		else
		{
			_bulletGO.transform.position = vector;
		}
	}

	public void Shoot(Transform trnsFrom, Vector3 to, float dmg, Transform trnsOwner)
	{
		_from = trnsFrom.position;
		_isOnAir = true;
		_accumTime = 0f;
		_damage = dmg;
		_ownerTransform = trnsOwner;
		_translationDir = to - trnsFrom.position;
		_translationDir.Normalize();
		_bulletGO.transform.position = trnsFrom.position;
		_bulletGO.transform.localRotation = Quaternion.LookRotation(_translationDir);
		_bulletGO.SetActiveRecursively(state: true);
	}

	public void DestroyBullet()
	{
		_isOnAir = false;
		_bulletGO.SetActiveRecursively(state: false);
	}

	public bool IsOnAir()
	{
		return _isOnAir;
	}

	public Vector3 GetBulletPos()
	{
		return _bulletGO.transform.position;
	}

	public Vector3 GetBulletDir()
	{
		return _translationDir;
	}

	public Vector2 GetBulletDirXZ()
	{
		return new Vector2(_translationDir.x, _translationDir.z);
	}

	public void ChangeDir(Vector3 dir)
	{
		_from = _bulletGO.transform.position;
		_translationDir = dir;
		_accumTime = 0f;
		_bulletGO.transform.LookAt(_from + _translationDir);
	}

	public Transform GetOwnerTransform()
	{
		return _ownerTransform;
	}
}
