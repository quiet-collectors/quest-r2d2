using System.Collections.Generic;
using UnityEngine;

public class Death : BaseState
{
	private float deathCooldown;

	private bool rollOver;

	private Component[] cs;

	private MoveStats _ms;

	public override void Awake()
	{
		base.Awake();
		_name = 5;
		GetSabers();
		cs = player.GetComponentsInChildren(typeof(Renderer));
		_ms = player.GetComponent(typeof(MoveStats)) as MoveStats;
		lookForward = false;
	}

	public override void Wake()
	{
		if (_lastState.Name != _name)
		{
			PlayerStateMaster.instance.lives--;
		}
		if (!PlayerStateMaster.pitFall)
		{
			_actionMatcher.matchCaps.Add(48L);
			SoundManager.PlaySound(player.transform.position, SndId.SND_CHARACTER_FALL);
		}
		else
		{
			PlayerStateMaster.pitFall = false;
			if (PlayerStateMaster.instance.lives >= 0)
			{
				SwapState(6);
			}
			else
			{
				SoundManager.StopAll();
				GuiMaster.instance.SetActiveTopHud(active: false);
				SceneMasterFG.LoadGameOver();
			}
		}
		if (GuiMaster.instance != null && GuiMaster.instance.TopHud != null && PlayerStateMaster.instance.lives >= 0)
		{
			GuiMaster.instance.TopHud.looseLife(PlayerStateMaster.instance.lives);
		}
		BaseState.direction.x = player.transform.forward.x * -1f;
		BaseState.direction.z = player.transform.forward.z * -1f;
		rollOver = false;
		deathCooldown = _ms.deathCooldown;
	}

	public override void Sleep()
	{
		base.Sleep();
		for (int i = 0; i < cs.Length; i++)
		{
			Renderer renderer = cs[i] as Renderer;
			renderer.enabled = true;
		}
		_actionMatcher.matchCaps.Clear();
		PlayerStateMaster playerStateMaster = player.GetComponent(typeof(PlayerStateMaster)) as PlayerStateMaster;
		if (playerStateMaster != null)
		{
			playerStateMaster.EnableStarsFun(val: false);
		}
	}

	public override void Falling()
	{
	}

	public override void Update()
	{
		float length = _actionMatcher.avatarAnimation["deathFunnyRoll"].length;
		float time = _actionMatcher.avatarAnimation["deathFunnyRoll"].time;
		if (time > length)
		{
			rollOver = true;
			BaseState.direction.x = 0f;
			BaseState.direction.z = 0f;
		}
		if (!rollOver)
		{
			return;
		}
		if (PlayerStateMaster.instance.lives >= 0)
		{
			deathCooldown -= Time.deltaTime;
			_actionMatcher.matchCaps.Remove(48L);
			_actionMatcher.matchCaps.Add(49L);
			PlayerStateMaster playerStateMaster = player.GetComponent(typeof(PlayerStateMaster)) as PlayerStateMaster;
			if (playerStateMaster != null)
			{
				playerStateMaster.EnableStarsFun(val: true);
			}
			if (deathCooldown < _ms.deathCooldown / 2f)
			{
				for (int i = 0; i < cs.Length; i++)
				{
					Renderer renderer = cs[i] as Renderer;
					if (renderer.material.HasProperty("_Color"))
					{
						Color color = renderer.material.color;
						Material material = renderer.material;
						Color color2 = new Color(color.r, color.g, color.b, Mathf.Lerp(0f, 1f, _ms.deathCooldown - deathCooldown));
						material.color = color2;
					}
					renderer.enabled = !renderer.enabled;
				}
				List<Lightsaber>.Enumerator enumerator = _saberFX.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						Lightsaber current = enumerator.Current;
						current.turnSaber = false;
						if (current.saberLight != null)
						{
							current.saberLight.enabled = false;
						}
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			if (deathCooldown < 0f)
			{
				SwapState(6);
			}
		}
		else
		{
			GuiMaster.instance.SetActiveTopHud(active: false);
			SceneMasterFG.LoadGameOver();
			SoundManager.StopAll();
		}
	}
}
