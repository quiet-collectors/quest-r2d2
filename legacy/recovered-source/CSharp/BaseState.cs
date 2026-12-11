using System.Collections.Generic;
using UnityEngine;

public class BaseState
{
	public BaseState _lastState;

	protected ActionMatcher _actionMatcher;

	protected SoundManager _soundManager;

	protected CharacterController _controller;

	public GameObject player;

	public float cooldown;

	public float speed;

	public static Vector3 direction;

	public bool lookForward;

	protected bool _gravityDriven;

	protected bool _mustSwap;

	protected int _swapTo;

	protected int _name;

	protected CollisionFlags _flags;

	protected Vector3 _gravity;

	private List<MeshRenderer> mr;

	protected List<Lightsaber> _saberFX;

	protected FightStats _fs;

	public bool GravityDriven => _gravityDriven;

	public bool MustSwap => _mustSwap;

	public int SwapTo => _swapTo;

	public int Name => _name;

	public BaseState LastState
	{
		set
		{
			_lastState = value;
		}
	}

	public virtual void Wake()
	{
	}

	public virtual void Sleep()
	{
		_mustSwap = false;
		_swapTo = -1;
	}

	public virtual void Move()
	{
	}

	public virtual void Move(Vector3 force)
	{
		_flags = _controller.Move(force * Time.deltaTime);
	}

	public virtual void SwapState(int nextState)
	{
		if (!_mustSwap)
		{
			_mustSwap = true;
			_swapTo = nextState;
		}
	}

	public virtual void ApplyGravity()
	{
		direction.y = _gravity.y;
	}

	public virtual void Taunt()
	{
		SwapState(9);
	}

	public virtual void Stunned()
	{
		SwapState(4);
	}

	public virtual void Hoving()
	{
		SwapState(12);
	}

	public virtual void Idle()
	{
		SwapState(0);
	}

	public virtual void DashAttack()
	{
	}

	public virtual void Attack()
	{
	}

	public virtual void DoJump()
	{
	}

	public virtual void OnGround()
	{
	}

	public virtual void Hitted()
	{
	}

	public virtual void Force()
	{
	}

	public virtual void Falling()
	{
		SwapState(7);
	}

	public virtual void Death()
	{
		SwapState(5);
	}

	public virtual void GetSabers()
	{
		_saberFX = new List<Lightsaber>();
		Component[] componentsInChildren = player.GetComponentsInChildren(typeof(Lightsaber));
		int num = componentsInChildren.Length;
		for (int i = 0; i < num; i++)
		{
			Lightsaber item = (Lightsaber)componentsInChildren[i];
			_saberFX.Add(item);
		}
		_fs = player.GetComponent(typeof(FightStats)) as FightStats;
	}

	public void ActiveTrail(bool active)
	{
		List<Lightsaber>.Enumerator enumerator = _saberFX.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				Lightsaber current = enumerator.Current;
				if (current.enabled)
				{
					current.generateTrail = active;
				}
			}
		}
		finally
		{
			enumerator.Dispose();
		}
	}

	public virtual void Start()
	{
	}

	public virtual void Awake()
	{
		_controller = player.GetComponent(typeof(CharacterController)) as CharacterController;
		_actionMatcher = player.GetComponent(typeof(ActionMatcher)) as ActionMatcher;
		_soundManager = Object.FindObjectOfType(typeof(SoundManager)) as SoundManager;
		direction = Vector3.zero;
		_gravityDriven = true;
		MoveStats moveStats = player.GetComponent(typeof(MoveStats)) as MoveStats;
		_gravity = moveStats.gravity;
		mr = new List<MeshRenderer>();
		Component[] componentsInChildren = player.GetComponentsInChildren(typeof(MeshRenderer));
		int num = componentsInChildren.Length;
		for (int i = 0; i < num; i++)
		{
			MeshRenderer item = (MeshRenderer)componentsInChildren[i];
			mr.Add(item);
		}
		lookForward = true;
	}

	public virtual void FixedUpdate()
	{
	}

	public virtual void Update()
	{
	}

	public virtual void LateUpdate()
	{
	}

	public virtual void OnEnable()
	{
	}
}
