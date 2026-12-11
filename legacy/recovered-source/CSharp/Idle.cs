public class Idle : BaseState
{
	public Idle()
	{
		_name = 0;
	}

	public override void Wake()
	{
		BaseState.direction.x = 0f;
		BaseState.direction.z = 0f;
		lookForward = true;
	}

	public override void Move()
	{
		SwapState(1);
	}

	public override void DoJump()
	{
		SwapState(2);
	}

	public override void Attack()
	{
		SwapState(3);
	}

	public override void Force()
	{
		SwapState(11);
	}
}
