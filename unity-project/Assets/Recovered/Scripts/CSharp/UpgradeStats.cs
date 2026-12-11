using UnityEngine;

public class UpgradeStats : MonoBehaviour
{
	public int[] lifeEnergy = new int[3] { 100, 115, 130 };

	public float[] firstHitDamage = new float[3] { 50f, 50f, 75f };

	public float[] secondHitDamage = new float[3] { 50f, 50f, 75f };

	public float[] thirdHitDamage = new float[3] { 100f, 100f, 150f };

	public float[] laserHitReflection = new float[3] { 0.7f, 0.8f, 0.99f };

	public float[] jumpThrust = new float[3] { 0f, 1.4f, 2f };

	public float[] forceDamage = new float[3] { 20f, 25f, 35f };

	public float[] forceFromAvatarRadio = new float[3] { 4f, 5f, 6f };

	public float[] forceFromEnemyRadio = new float[3] { 4f, 5f, 6f };

	public float[] forceChargeSpeed = new float[3] { 0.4f, 0.2f, 0f };
}
