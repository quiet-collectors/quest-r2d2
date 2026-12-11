using UnityEngine;

public class WeaponFactory : MonoBehaviour
{
	public GameObject[] weapons;

	public GameObject[] shoots;

	private static WeaponFactory _instance;

	private void Awake()
	{
		_instance = this;
	}

	public static GameObject CreateWeapon(WeaponType wt)
	{
		switch (wt)
		{
		case WeaponType.BLASTER:
			return (GameObject)Object.Instantiate(_instance.weapons[0]);
		case WeaponType.HANDGUN:
			return (GameObject)Object.Instantiate(_instance.weapons[1]);
		default:
			return null;
		}
	}

	public static GameObject CreateShoot(Team t)
	{
		if (t == Team.REPUBLIC)
		{
			return (GameObject)Object.Instantiate(_instance.shoots[1]);
		}
		return (GameObject)Object.Instantiate(_instance.shoots[0]);
	}
}
