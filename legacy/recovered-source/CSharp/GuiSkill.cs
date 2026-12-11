using System;
using UnityEngine;

public class GuiSkill : GuiObjectContainer
{
	private const int BRICK1 = 1;

	private const int BRICK2 = 2;

	private const int OFF = 0;

	private const int GLOWING = 1;

	private const int ON = 2;

	private const int LIFE_ENERGY = 1;

	private const int JUMP = 2;

	private const int DAMAGE = 3;

	private const int LASER_REFLECTION = 4;

	private const int FORCE_DAMAGE = 5;

	private const int FORCE_RADIO = 6;

	private const int FORCE_CHARGE_SPEED = 7;

	public GuiLabel TextObject;

	public GuiTexture ButtonMinus;

	public GuiTexture ButtonPlus;

	public GuiTexture Brick1;

	public GuiTexture Brick2;

	public GuiTexture Icon;

	public GuiButton Hotspot;

	public Color republicColor;

	public Color separatistColor;

	[HideInInspector]
	public int id;

	private Color outColor;

	private Color overColor;

	private AnimColorFromTo Brick1Anim;

	private AnimColorFromTo Brick2Anim;

	private bool Brick1Glowing;

	private bool Brick2Glowing;

	public GuiSkill()
	{
		ref Color reference = ref republicColor;
		reference = new Color(0.141f, 0.718f, 0.933f, 1f);
		republicColor = republicColor;
		ref Color reference2 = ref separatistColor;
		reference2 = new Color(1f, 0.146f, 0.146f, 1f);
		separatistColor = separatistColor;
		ref Color reference3 = ref overColor;
		reference3 = new Color(1f, 1f, 1f, 1f);
		overColor = overColor;
		base._002Ector();
	}

	private void Awake()
	{
		id = Convert.ToInt32(base.name.Substring(5));
	}

	protected override void Start()
	{
		base.Start();
		ButtonMinus.MouseEvent += ButtonMinusHandle;
		ButtonPlus.MouseEvent += ButtonPlusHandle;
		Hotspot.MouseEvent += HotspotHandle;
		Brick1Anim = (AnimColorFromTo)Brick1.gameObject.GetComponent(typeof(AnimColorFromTo));
		Brick2Anim = (AnimColorFromTo)Brick2.gameObject.GetComponent(typeof(AnimColorFromTo));
	}

	private void ButtonMinusHandle(object sender, MouseEventArgs args)
	{
		if (GuiCharProfile.instance.hotspotEnabled)
		{
			switch (args.Type)
			{
			case MouseInteraction.MouseOver:
			case MouseInteraction.DragOver:
				SoundManager.PlaySound(Camera.main.transform.position, SndId.SND_GUI_MOUSE_OVER);
				ButtonMinus.color = overColor;
				break;
			case MouseInteraction.MouseOut:
			case MouseInteraction.DragOut:
				ButtonMinus.color = outColor;
				break;
			case MouseInteraction.MouseUp:
				decreaseSkill();
				break;
			}
		}
	}

	private void ButtonPlusHandle(object sender, MouseEventArgs args)
	{
		if (GuiCharProfile.instance.hotspotEnabled)
		{
			switch (args.Type)
			{
			case MouseInteraction.MouseOver:
			case MouseInteraction.DragOver:
				SoundManager.PlaySound(Camera.main.transform.position, SndId.SND_GUI_MOUSE_OVER);
				ButtonPlus.color = overColor;
				break;
			case MouseInteraction.MouseOut:
			case MouseInteraction.DragOut:
				ButtonPlus.color = outColor;
				break;
			case MouseInteraction.MouseUp:
				increaseSkill();
				break;
			}
		}
	}

	private void HotspotHandle(object sender, MouseEventArgs args)
	{
		if (!GuiCharProfile.instance.hotspotEnabled)
		{
			return;
		}
		switch (args.Type)
		{
		case MouseInteraction.MouseOver:
		case MouseInteraction.DragOver:
		{
			string text = "";
			switch (id)
			{
			case 1:
				text = Strings.Get(StringConsts.SKILL_HEALTH_DESC);
				break;
			case 2:
				text = Strings.Get(StringConsts.SKILL_JUMP_DESC);
				break;
			case 3:
				text = Strings.Get(StringConsts.SKILL_DAMAGE_DESC);
				break;
			case 4:
				text = Strings.Get(StringConsts.SKILL_LASER_REFLECTION_DESC);
				break;
			case 5:
				text = Strings.Get(StringConsts.SKILL_FORCE_DAMAGE_DESC);
				break;
			case 6:
				text = Strings.Get(StringConsts.SKILL_FORCE_HIT_DISTANCE_DESC);
				break;
			case 7:
				text = Strings.Get(StringConsts.SKILL_FORCE_CHARGE_SPEED_DESC);
				break;
			}
			GuiTooltip.instance.showTooltip(text);
			break;
		}
		case MouseInteraction.MouseOut:
		case MouseInteraction.DragOut:
			GuiTooltip.instance.hideTooltip();
			break;
		case MouseInteraction.MouseUp:
			break;
		}
	}

	public void colorizeSkill()
	{
		if (PlayerSession.GetCharacterTeam(PlayerSession.selectedCharacter) == Team.SEPARATIST)
		{
			outColor = separatistColor;
			TextObject.color = separatistColor;
			Icon.color = separatistColor;
			ButtonMinus.color = separatistColor;
			ButtonPlus.color = separatistColor;
		}
		else
		{
			outColor = republicColor;
			TextObject.color = republicColor;
			Icon.color = republicColor;
			ButtonMinus.color = republicColor;
			ButtonPlus.color = republicColor;
		}
	}

	public void setBrickState(int brickNum, int brickState)
	{
		AnimColorFromTo animColorFromTo;
		switch (brickNum)
		{
		default:
			return;
		case 1:
			animColorFromTo = Brick1Anim;
			if (brickState == 1)
			{
				Brick1Glowing = true;
			}
			else
			{
				Brick1Glowing = false;
			}
			break;
		case 2:
			animColorFromTo = Brick2Anim;
			if (brickState == 1)
			{
				Brick2Glowing = true;
			}
			else
			{
				Brick2Glowing = false;
			}
			break;
		}
		switch (brickState)
		{
		case 0:
			animColorFromTo.yoyoLoop = false;
			animColorFromTo.setColorFrom(animColorFromTo.name);
			break;
		case 1:
			animColorFromTo.yoyoLoop = true;
			animColorFromTo.goToColor(animColorFromTo.name);
			break;
		case 2:
			animColorFromTo.yoyoLoop = false;
			animColorFromTo.setColorTo(animColorFromTo.name);
			break;
		}
	}

	public void syncBrickGlowing()
	{
		if (Brick1Glowing)
		{
			setBrickState(1, 1);
		}
		if (Brick2Glowing)
		{
			setBrickState(2, 1);
		}
	}

	public void reset()
	{
		setBrickState(1, 0);
		setBrickState(2, 0);
		switch (id)
		{
		case 1:
			TextObject.text = Strings.Get(StringConsts.SKILL_HEALTH);
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].lifeEnergyUpgrades >= 1)
			{
				setBrickState(1, 2);
			}
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].lifeEnergyUpgrades == 2)
			{
				setBrickState(2, 2);
			}
			break;
		case 2:
			TextObject.text = Strings.Get(StringConsts.SKILL_JUMP);
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].jumpUpgrades >= 1)
			{
				setBrickState(1, 2);
			}
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].jumpUpgrades == 2)
			{
				setBrickState(2, 2);
			}
			break;
		case 3:
			TextObject.text = Strings.Get(StringConsts.SKILL_DAMAGE);
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].damageUpgrades >= 1)
			{
				setBrickState(1, 2);
			}
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].damageUpgrades == 2)
			{
				setBrickState(2, 2);
			}
			break;
		case 4:
			TextObject.text = Strings.Get(StringConsts.SKILL_LASER_REFLECTION);
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].laserRefHitUpgrades >= 1)
			{
				setBrickState(1, 2);
			}
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].laserRefHitUpgrades == 2)
			{
				setBrickState(2, 2);
			}
			break;
		case 5:
			TextObject.text = Strings.Get(StringConsts.SKILL_FORCE_DAMAGE);
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].forceDamageUpgrades >= 1)
			{
				setBrickState(1, 2);
			}
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].forceDamageUpgrades == 2)
			{
				setBrickState(2, 2);
			}
			break;
		case 6:
			TextObject.text = Strings.Get(StringConsts.SKILL_HIT_DISTANCE);
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].forceHitRadiusUpgrades >= 1)
			{
				setBrickState(1, 2);
			}
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].forceHitRadiusUpgrades == 2)
			{
				setBrickState(2, 2);
			}
			break;
		case 7:
			TextObject.text = Strings.Get(StringConsts.SKILL_CHARGE_SPEED);
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].forceChargeSpeedUpgrades >= 1)
			{
				setBrickState(1, 2);
			}
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].forceChargeSpeedUpgrades == 2)
			{
				setBrickState(2, 2);
			}
			break;
		}
	}

	private void decreaseSkill()
	{
		int num = -1;
		bool flag = false;
		switch (id)
		{
		case 1:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].CanLifeEnergyDec())
			{
				PlayerSession.characterPrg[PlayerSession.selectedCharacter].LifeEnergyDec();
				num = PlayerSession.characterPrg[PlayerSession.selectedCharacter].lifeEnergyUpgrades;
				flag = true;
			}
			break;
		case 2:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].CanJumpDec())
			{
				PlayerSession.characterPrg[PlayerSession.selectedCharacter].JumpDec();
				num = PlayerSession.characterPrg[PlayerSession.selectedCharacter].jumpUpgrades;
				flag = true;
			}
			break;
		case 3:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].CanDamageDec())
			{
				PlayerSession.characterPrg[PlayerSession.selectedCharacter].DamageDec();
				num = PlayerSession.characterPrg[PlayerSession.selectedCharacter].damageUpgrades;
				flag = true;
			}
			break;
		case 4:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].CanLaserRefHitDec())
			{
				PlayerSession.characterPrg[PlayerSession.selectedCharacter].LaserRefHitDec();
				num = PlayerSession.characterPrg[PlayerSession.selectedCharacter].laserRefHitUpgrades;
				flag = true;
			}
			break;
		case 5:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].CanForceDamageDec())
			{
				PlayerSession.characterPrg[PlayerSession.selectedCharacter].ForceDamageDec();
				num = PlayerSession.characterPrg[PlayerSession.selectedCharacter].forceDamageUpgrades;
				flag = true;
			}
			break;
		case 6:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].CanForceHitRadiusDec())
			{
				PlayerSession.characterPrg[PlayerSession.selectedCharacter].ForceHitRadiusDec();
				num = PlayerSession.characterPrg[PlayerSession.selectedCharacter].forceHitRadiusUpgrades;
				flag = true;
			}
			break;
		case 7:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].CanForceChargeSpeedDec())
			{
				PlayerSession.characterPrg[PlayerSession.selectedCharacter].ForceChargeSpeedDec();
				num = PlayerSession.characterPrg[PlayerSession.selectedCharacter].forceChargeSpeedUpgrades;
				flag = true;
			}
			break;
		}
		if (flag)
		{
			if (num == 0)
			{
				setBrickState(1, 0);
			}
			if (num == 1)
			{
				setBrickState(2, 0);
			}
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].AreThereSkillsToConfirm())
			{
				GuiCharProfile.confirmEnabled(enabled: true);
			}
			else
			{
				GuiCharProfile.confirmEnabled(enabled: false);
			}
			GuiCharProfile.updateBrickCounter();
		}
	}

	private void increaseSkill()
	{
		int num = -1;
		bool flag = false;
		switch (id)
		{
		case 1:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].CanLifeEnergyInc())
			{
				PlayerSession.characterPrg[PlayerSession.selectedCharacter].LifeEnergyInc();
				num = PlayerSession.characterPrg[PlayerSession.selectedCharacter].lifeEnergyUpgrades;
				flag = true;
			}
			break;
		case 2:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].CanJumpInc())
			{
				PlayerSession.characterPrg[PlayerSession.selectedCharacter].JumpInc();
				num = PlayerSession.characterPrg[PlayerSession.selectedCharacter].jumpUpgrades;
				flag = true;
			}
			break;
		case 3:
			Debug.Log("pressing button!");
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].CanDamageInc())
			{
				Debug.Log("should increase!");
				PlayerSession.characterPrg[PlayerSession.selectedCharacter].DamageInc();
				num = PlayerSession.characterPrg[PlayerSession.selectedCharacter].damageUpgrades;
				flag = true;
			}
			break;
		case 4:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].CanLaserRefHitInc())
			{
				PlayerSession.characterPrg[PlayerSession.selectedCharacter].LaserRefHitInc();
				num = PlayerSession.characterPrg[PlayerSession.selectedCharacter].laserRefHitUpgrades;
				flag = true;
			}
			break;
		case 5:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].CanForceDamageInc())
			{
				PlayerSession.characterPrg[PlayerSession.selectedCharacter].ForceDamageInc();
				num = PlayerSession.characterPrg[PlayerSession.selectedCharacter].forceDamageUpgrades;
				flag = true;
			}
			break;
		case 6:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].CanForceHitRadiusInc())
			{
				PlayerSession.characterPrg[PlayerSession.selectedCharacter].ForceHitRadiusInc();
				num = PlayerSession.characterPrg[PlayerSession.selectedCharacter].forceHitRadiusUpgrades;
				flag = true;
			}
			break;
		case 7:
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].CanForceChargeSpeedInc())
			{
				PlayerSession.characterPrg[PlayerSession.selectedCharacter].ForceChargeSpeedInc();
				num = PlayerSession.characterPrg[PlayerSession.selectedCharacter].forceChargeSpeedUpgrades;
				flag = true;
			}
			break;
		}
		if (flag)
		{
			if (num == 1)
			{
				setBrickState(1, 1);
			}
			if (num == 2)
			{
				setBrickState(2, 1);
			}
			if (PlayerSession.characterPrg[PlayerSession.selectedCharacter].AreThereSkillsToConfirm())
			{
				GuiCharProfile.confirmEnabled(enabled: true);
			}
			else
			{
				GuiCharProfile.confirmEnabled(enabled: false);
			}
			GuiCharProfile.updateBrickCounter();
			GuiCharProfile.syncBrickGlowings();
		}
	}
}
