using UnityEngine;

public class Fall : BaseState
{
	private MoveStats _ms;

	public override void Awake()
	{
		base.Awake();
		_name = 7;
	}

	public override void Start()
	{
		_ms = player.GetComponent(typeof(MoveStats)) as MoveStats;
	}

	public override void Falling()
	{
	}

	public override void Move()
	{
		float y = BaseState.direction.y;
		BaseState.direction.x = Input.GetAxisRaw("Horizontal");
		BaseState.direction.y = 0f;
		BaseState.direction.z = Input.GetAxisRaw("Vertical");
		BaseState.direction.Normalize();
		BaseState.direction *= _ms.airSpeed;
		BaseState.direction.y = y;
	}

	public override void Wake()
	{
		_actionMatcher.matchCaps.Add(3L);
	}

	public override void Sleep()
	{
		base.Sleep();
		_actionMatcher.matchCaps.Remove(3L);
	}

	public override void Attack()
	{
		SwapState(8);
	}

	public override void DoJump()
	{
		SwapState(2);
	}

	public override void OnGround()
	{
		SwapState(0);
	}
}
