using UnityEngine;

public class FPSWalker : MonoBehaviour
{
	private float speed;

	private float gravity = 20f;

	public float maxSpeed = 4f;

	private Vector3 moveDirection = Vector3.zero;

	private bool grounded;

	private float rotAvatar;

	public void Start()
	{
	}

	private void OnGUI()
	{
		MonoBehaviour.print(Screen.width + " - " + Screen.height);
	}

	private void FixedUpdate()
	{
		if (grounded)
		{
			ref Vector3 reference = ref moveDirection;
			reference = new Vector3(0f, 0f, 0f);
			if (Input.GetAxisRaw("Horizontal") < 0f)
			{
				if (Input.GetAxisRaw("Vertical") > 0f)
				{
					rotAvatar = -45f;
				}
				else if (Input.GetAxisRaw("Vertical") < 0f)
				{
					rotAvatar = -135f;
				}
				else
				{
					rotAvatar = -90f;
				}
				speed -= Input.GetAxisRaw("Horizontal");
			}
			else if (Input.GetAxisRaw("Horizontal") > 0f)
			{
				if (Input.GetAxis("Vertical") > 0f)
				{
					rotAvatar = 45f;
				}
				else if (Input.GetAxisRaw("Vertical") < 0f)
				{
					rotAvatar = 135f;
				}
				else
				{
					rotAvatar = 90f;
				}
				speed += Input.GetAxisRaw("Horizontal");
			}
			else if (Input.GetAxisRaw("Vertical") > 0f)
			{
				if (Input.GetAxis("Horizontal") > 0f)
				{
					rotAvatar = 45f;
				}
				else if (Input.GetAxisRaw("Horizontal") < 0f)
				{
					rotAvatar = -45f;
				}
				else
				{
					rotAvatar = 0f;
				}
				speed += Input.GetAxisRaw("Vertical");
			}
			else if (Input.GetAxisRaw("Vertical") < 0f)
			{
				if (Input.GetAxisRaw("Horizontal") > 0f)
				{
					rotAvatar = 135f;
				}
				else if (Input.GetAxisRaw("Horizontal") < 0f)
				{
					rotAvatar = -135f;
				}
				else
				{
					rotAvatar = 180f;
				}
				speed -= Input.GetAxisRaw("Vertical");
			}
			if (Input.GetAxisRaw("Horizontal") == 0f && Input.GetAxisRaw("Vertical") == 0f)
			{
				moveDirection.x = 0f;
				moveDirection.z = 0f;
			}
			speed *= 0.75f;
			moveDirection.z = speed;
			moveDirection = base.transform.TransformDirection(moveDirection);
		}
		base.transform.rotation = Quaternion.Euler(0f, rotAvatar, 0f);
		moveDirection.y -= gravity * Time.deltaTime;
		CharacterController characterController = (CharacterController)GetComponent(typeof(CharacterController));
		Debug.Log(characterController.velocity.magnitude);
		CollisionFlags collisionFlags = characterController.Move(moveDirection * Time.deltaTime);
		grounded = (collisionFlags & CollisionFlags.Below) != 0;
	}
}
