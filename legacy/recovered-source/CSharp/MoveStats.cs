using UnityEngine;

public class MoveStats : MonoBehaviour
{
	public float runSpeed;

	public float airSpeed;

	public float jumpSpeed;

	public float jumpBreak;

	public float firstJumpForce = 8f;

	public float secondJumpForce = 5f;

	public Vector3 gravity;

	public float deathCooldown = 3f;

	public float stunSpeed = 1f;

	public float hoverMaxSpeed = 1.5f;

	public float hoverRange = 0.5f;
}
