using UnityEngine;

public class Jump : BaseState
{
	private float _jumpForce;

	private float _jumpDir;

	private bool _doOnce;

	private MoveStats _ms;

	private UpgradeStats _upgradeStats;

	private float _jumpMax;

	private float jumpCount;

	private bool _maxReached;

	private float finalY;

	private float currentY;

	private bool _stillInContactWithFloor;

	public override void Awake()
	{
		base.Awake();
	}

	public override void Start()
	{
		_name = 2;
		_gravityDriven = false;
		_ms = player.GetComponent(typeof(MoveStats)) as MoveStats;
		speed = _ms.airSpeed;
		_upgradeStats = player.GetComponent(typeof(UpgradeStats)) as UpgradeStats;
	}

	public override void Wake()
	{
		_maxReached = false;
		_jumpForce = 0f;
		if (_lastState.Name == 2 || _lastState.Name == 7)
		{
			_jumpMax = _ms.secondJumpForce;
			if (PlayerSession.IsLoaded())
			{
				_jumpMax = _upgradeStats.jumpThrust[PlayerSession.characterPrg[PlayerSession.selectedCharacter].jumpUpgrades];
			}
			_actionMatcher.matchCaps.Remove(2L);
			_actionMatcher.matchCaps.Add(26L);
			jumpCount += ((_lastState.Name == 7) ? 1 : 0);
			SoundManager.PlaySound(player.transform.position, SndId.SND_JUMP_DOUBLE);
		}
		else
		{
			SoundManager.PlaySound(player.transform.position, SndId.SND_JUMP);
			_jumpMax = _ms.firstJumpForce;
			_actionMatcher.matchCaps.Add(2L);
		}
		jumpCount += ((!(jumpCount > 2f)) ? 1 : 0);
		_doOnce = false;
		currentY = player.transform.position.y;
		finalY = currentY + _jumpMax;
		BaseState.direction = Vector3.zero;
		_stillInContactWithFloor = true;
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

	public override void Sleep()
	{
		base.Sleep();
		_actionMatcher.matchCaps.Clear();
	}

	public override void DoJump()
	{
		bool flag = CheatMaster.instance.HasCheatEnabled("TRIPLEJUMP");
		bool flag2 = CheatMaster.instance.HasCheatEnabled("WINGS");
		if (jumpCount == 1f || (flag && jumpCount == 2f) || flag2)
		{
			if (PlayerSession.IsLoaded())
			{
				SwapState(2);
			}
			else
			{
				SwapState(2);
			}
		}
	}

	public override void Attack()
	{
		SwapState(8);
	}

	public override void Falling()
	{
	}

	public override void FixedUpdate()
	{
		if (player.transform.position.y >= finalY - _ms.jumpBreak && !_maxReached)
		{
			_jumpForce = 0f;
			_maxReached = true;
		}
		if (!_maxReached)
		{
			_jumpDir = 1f;
		}
		else
		{
			_jumpDir = -1f;
		}
		_jumpForce = (finalY - player.transform.position.y) * _ms.jumpSpeed;
		if (_controller.velocity.x != 0f || _controller.velocity.z != 0f)
		{
			Vector3 velocity = _controller.velocity;
			velocity.y = 0f;
			player.transform.rotation = Quaternion.Lerp(player.transform.rotation, Quaternion.LookRotation(velocity), 0.2f);
		}
		BaseState.direction.y = _jumpForce * _jumpDir;
		if ((_flags & CollisionFlags.Below) != CollisionFlags.None)
		{
			if (!_stillInContactWithFloor)
			{
				SwapState(0);
				jumpCount = 0f;
			}
		}
		else
		{
			_stillInContactWithFloor = false;
		}
		if (!_doOnce && _controller.velocity.y < 0f)
		{
			_actionMatcher.matchCaps.Remove(2L);
			_actionMatcher.matchCaps.Remove(26L);
			_actionMatcher.matchCaps.Add(3L);
			_doOnce = true;
		}
		if ((_flags & CollisionFlags.Above) != CollisionFlags.None)
		{
			SwapState(7);
		}
	}
}
