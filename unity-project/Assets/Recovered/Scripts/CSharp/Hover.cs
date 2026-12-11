using UnityEngine;

public class Hover : BaseState
{
	private enum SubState
	{
		SEARCH_MID,
		GO_DOWN,
		GO_UP
	}

	public Collider currentCollider;

	private MoveStats _ms;

	private SubState state;

	private float _velocity;

	private int _soundId;

	private CharacterController _cc;

	private Transform _playerTransform;

	public override void Awake()
	{
		base.Awake();
		_name = 12;
		_gravityDriven = false;
		_ms = player.GetComponent(typeof(MoveStats)) as MoveStats;
		_cc = player.GetComponent(typeof(CharacterController)) as CharacterController;
	}

	public override void Wake()
	{
		_actionMatcher.matchCaps.Add(3L);
		state = SubState.SEARCH_MID;
		_soundId = SoundManager.PlaySound(currentCollider.transform.position, SndId.SND_PLASMA_ELEVATOR_LOOP);
		_playerTransform = player.transform;
	}

	public override void Sleep()
	{
		base.Sleep();
		BaseState.direction = Vector3.zero;
		_actionMatcher.matchCaps.Clear();
		SoundManager.StopSound(_soundId);
	}

	public override void Hoving()
	{
	}

	public override void Falling()
	{
	}

	public override void Update()
	{
		BaseState.direction.x = Input.GetAxisRaw("Horizontal");
		BaseState.direction.y = 0f;
		BaseState.direction.z = Input.GetAxisRaw("Vertical");
		BaseState.direction.Normalize();
		BaseState.direction *= _ms.airSpeed;
		Vector3 zero = Vector3.zero;
		zero.y = player.transform.position.y;
		Vector3 zero2 = Vector3.zero;
		zero2.y = currentCollider.bounds.max.y - 1f;
		switch (state)
		{
		case SubState.SEARCH_MID:
		{
			BaseState.direction.y = Mathf.SmoothDamp(player.transform.position.y, zero2.y, ref _velocity, 0.5f);
			float num = ((zero2.y - player.transform.position.y > 0f) ? 1 : (-1));
			BaseState.direction.y = Mathf.Clamp(Mathf.Abs(BaseState.direction.y), 0f, _ms.hoverMaxSpeed);
			BaseState.direction.y *= num;
			if (Vector3.Distance(zero, zero2) < 0.1f)
			{
				state = ((!(BaseState.direction.y > 0f)) ? SubState.GO_DOWN : SubState.GO_UP);
			}
			break;
		}
		case SubState.GO_DOWN:
			zero2.y -= _ms.hoverRange;
			BaseState.direction.y = Mathf.SmoothDamp(player.transform.position.y, zero2.y, ref _velocity, 1f);
			BaseState.direction.y = Mathf.Clamp(Mathf.Abs(BaseState.direction.y), 0f, _ms.hoverMaxSpeed);
			BaseState.direction.y *= -1f;
			if (zero.y < zero2.y)
			{
				state = SubState.GO_UP;
			}
			break;
		case SubState.GO_UP:
			zero2.y += _ms.hoverRange;
			BaseState.direction.y = Mathf.SmoothDamp(player.transform.position.y, zero2.y, ref _velocity, 1f);
			BaseState.direction.y = Mathf.Clamp(Mathf.Abs(BaseState.direction.y), 0f, _ms.hoverMaxSpeed);
			if (zero.y > zero2.y)
			{
				state = SubState.GO_DOWN;
			}
			break;
		}
	}

	public void TriggerExit()
	{
		SwapState(7);
	}
}
