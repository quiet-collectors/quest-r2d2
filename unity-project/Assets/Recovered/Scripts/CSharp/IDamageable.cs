using UnityEngine;

public interface IDamageable
{
	void Hit(GameObject from, float damage);

	int GetEnergy();
}
