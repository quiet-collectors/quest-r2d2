using UnityEngine;

public class Run : BaseState
{
	private MoveStats _ms;

	public override void Awake()
	{
		base.Awake();
	}

	public override void Start()
	{
		_name = 1;
		_ms = player.GetComponent(typeof(MoveStats)) as MoveStats;
	}

	public override void DoJump()
	{
		SwapState(2);
	}

	public override void Attack()
	{
		SwapState(3);
	}

	public override void DashAttack()
	{
		SwapState(10);
	}

	public override void Force()
	{
		SwapState(11);
	}

	public override void Move()
	{
		float y = BaseState.direction.y;
		BaseState.direction.x = Input.GetAxisRaw("Horizontal");
		BaseState.direction.y = 0f;
		BaseState.direction.z = Input.GetAxisRaw("Vertical");
		BaseState.direction.Normalize();
		BaseState.direction *= _ms.runSpeed;
		BaseState.direction.y = y;
	}

	public override void FixedUpdate()
	{
		float axisRaw = Input.GetAxisRaw("Horizontal");
		float axisRaw2 = Input.GetAxisRaw("Vertical");
		if (axisRaw == 0f && axisRaw2 == 0f)
		{
			SwapState(0);
		}
	}
}
