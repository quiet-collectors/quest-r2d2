using UnityEngine;

public class BulletManager : MonoBehaviour
{
	private const int bulletPreCreationCount = 10;

	private static Bullet[] repBullet;

	private static Bullet[] sepBullet;

	private static int lastUsedRepBullet;

	private static int lastUsedSepBullet;

	private void Awake()
	{
	}

	private void Start()
	{
		CreateBullets();
	}

	private void Update()
	{
		if (!Options.OnPause)
		{
			for (int i = 0; i < 10; i++)
			{
				repBullet[i].Update();
				sepBullet[i].Update();
			}
		}
	}

	public static void CreateBullets()
	{
		lastUsedRepBullet = 0;
		lastUsedSepBullet = 0;
		repBullet = new Bullet[10];
		sepBullet = new Bullet[10];
		for (int i = 0; i < 10; i++)
		{
			repBullet[i] = new Bullet(WeaponFactory.CreateShoot(Team.REPUBLIC));
			sepBullet[i] = new Bullet(WeaponFactory.CreateShoot(Team.SEPARATIST));
		}
	}

	private static Bullet getBullet(Team t)
	{
		Bullet result = null;
		switch (t)
		{
		case Team.REPUBLIC:
			result = repBullet[lastUsedRepBullet++];
			if (lastUsedRepBullet == 10)
			{
				lastUsedRepBullet = 0;
			}
			break;
		case Team.SEPARATIST:
			result = sepBullet[lastUsedSepBullet++];
			if (lastUsedSepBullet == 10)
			{
				lastUsedSepBullet = 0;
			}
			break;
		}
		return result;
	}

	public static void Shoot(Team t, Transform from, Vector3 to, float dmg, Transform trnsOwner)
	{
		getBullet(t).Shoot(from, to, dmg, trnsOwner);
	}

	public static bool HitBullets(Team t, Vector3 pos, Vector3 faceDir, float angle, float distance, float hitProb, out Transform bulletOwnerT)
	{
		bool result = false;
		bulletOwnerT = null;
		Vector2 v = new Vector2(faceDir.x, faceDir.z);
		Bullet[] array = ((t != Team.REPUBLIC) ? repBullet : sepBullet);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].IsOnAir() && Vector3.Distance(pos, array[i].GetBulletPos()) < distance)
			{
				// The shot travels towards the player. Compare its reverse bearing
				// with the facing direction, allowing roundoff at the edge of the cone.
				Vector2 incoming = -array[i].GetBulletDirXZ();
				Transform owner = array[i].GetOwnerTransform();
				if (owner && v.sqrMagnitude > 0f && incoming.sqrMagnitude > 0f
					&& Vector2.Angle(v, incoming) <= angle + 0.001f)
				{
					bulletOwnerT = owner;
					Vector3 pos2 = bulletOwnerT.position - pos;
					pos2 = Vector3Util.ApplyRandonOnAngleY(pos2, 45, 1f - hitProb);
					pos2.Normalize();
					array[i].ChangeDir(pos2);
					result = true;
				}
			}
		}
		return result;
	}
}
