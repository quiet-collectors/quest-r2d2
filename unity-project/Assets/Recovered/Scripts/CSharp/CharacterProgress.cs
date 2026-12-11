using System;
using System.Collections;

public class CharacterProgress
{
	private const int MAX_UPGRADE_STEPS = 2;

	private int characterId;

	public int bricksToAssign;

	public LevelProgress[] levelProgress;

	private int _lifeEnergyUpgrades;

	private int _lifeEnergyUpgradesNC;

	private int _jumpUpgrades;

	private int _jumpUpgradesNC;

	private int _damageUpgrades;

	private int _damageUpgradesNC;

	private int _laserRefHitUpgrades;

	private int _laserRefHitUpgradesNC;

	private int _forceDamageUpgrades;

	private int _forceDamageUpgradesNC;

	private int _forceHitRadiusUpgrades;

	private int _forceHitRadiusUpgradesNC;

	private int _forceChargeSpeedUpgrades;

	private int _forceChargeSpeedUpgradesNC;

	public int lifeEnergyUpgrades => _lifeEnergyUpgrades + _lifeEnergyUpgradesNC;

	public int jumpUpgrades => _jumpUpgrades + _jumpUpgradesNC;

	public int damageUpgrades => _damageUpgrades + _damageUpgradesNC;

	public int laserRefHitUpgrades => _laserRefHitUpgrades + _laserRefHitUpgradesNC;

	public int forceDamageUpgrades => _forceDamageUpgrades + _forceDamageUpgradesNC;

	public int forceHitRadiusUpgrades => _forceHitRadiusUpgrades + _forceHitRadiusUpgradesNC;

	public int forceChargeSpeedUpgrades => _forceChargeSpeedUpgrades + _forceChargeSpeedUpgradesNC;

	public float r2d2Progress => (float)GetWonLevelCount() / 15f;

	public CharacterProgress(int charId)
	{
		characterId = charId;
		_lifeEnergyUpgrades = 0;
		_lifeEnergyUpgradesNC = 0;
		_jumpUpgrades = 0;
		_damageUpgrades = 0;
		_laserRefHitUpgrades = 0;
		_forceDamageUpgrades = 0;
		_forceHitRadiusUpgrades = 0;
		_forceChargeSpeedUpgrades = 0;
		Team t = ((characterId != 1 && characterId != 0) ? Team.SEPARATIST : Team.REPUBLIC);
		levelProgress = new LevelProgress[15];
		for (int i = 0; i < levelProgress.Length; i++)
		{
			levelProgress[i] = new LevelProgress(t, i);
		}
	}

	public bool CanLifeEnergyDec()
	{
		return _lifeEnergyUpgradesNC > 0;
	}

	public bool CanLifeEnergyInc()
	{
		return _lifeEnergyUpgrades + _lifeEnergyUpgradesNC < 2 && bricksToAssign > 0;
	}

	public bool LifeEnergyDec()
	{
		if (_lifeEnergyUpgradesNC > 0)
		{
			_lifeEnergyUpgradesNC--;
			bricksToAssign++;
			return true;
		}
		return false;
	}

	public bool LifeEnergyInc()
	{
		if (_lifeEnergyUpgrades + _lifeEnergyUpgradesNC < 2 && bricksToAssign > 0)
		{
			_lifeEnergyUpgradesNC++;
			bricksToAssign--;
			return true;
		}
		return false;
	}

	public bool CanJumpDec()
	{
		return _jumpUpgradesNC > 0;
	}

	public bool CanJumpInc()
	{
		return _jumpUpgrades + _jumpUpgradesNC < 2 && bricksToAssign > 0;
	}

	public bool JumpDec()
	{
		if (_jumpUpgradesNC > 0)
		{
			_jumpUpgradesNC--;
			bricksToAssign++;
			return true;
		}
		return false;
	}

	public bool JumpInc()
	{
		if (_jumpUpgrades + _jumpUpgradesNC < 2 && bricksToAssign > 0)
		{
			_jumpUpgradesNC++;
			bricksToAssign--;
			return true;
		}
		return false;
	}

	public bool CanDamageDec()
	{
		return _damageUpgradesNC > 0;
	}

	public bool CanDamageInc()
	{
		return _damageUpgrades + _damageUpgradesNC < 2 && bricksToAssign > 0;
	}

	public bool DamageDec()
	{
		if (_damageUpgradesNC > 0)
		{
			_damageUpgradesNC--;
			bricksToAssign++;
			return true;
		}
		return false;
	}

	public bool DamageInc()
	{
		if (_damageUpgrades + _damageUpgradesNC < 2 && bricksToAssign > 0)
		{
			_damageUpgradesNC++;
			bricksToAssign--;
			return true;
		}
		return false;
	}

	public bool CanLaserRefHitDec()
	{
		return _laserRefHitUpgradesNC > 0;
	}

	public bool CanLaserRefHitInc()
	{
		return _laserRefHitUpgrades + _laserRefHitUpgradesNC < 2 && bricksToAssign > 0;
	}

	public bool LaserRefHitDec()
	{
		if (_laserRefHitUpgradesNC > 0)
		{
			_laserRefHitUpgradesNC--;
			bricksToAssign++;
			return true;
		}
		return false;
	}

	public bool LaserRefHitInc()
	{
		if (_laserRefHitUpgrades + _laserRefHitUpgradesNC < 2 && bricksToAssign > 0)
		{
			_laserRefHitUpgradesNC++;
			bricksToAssign--;
			return true;
		}
		return false;
	}

	public bool CanForceDamageDec()
	{
		return _forceDamageUpgradesNC > 0;
	}

	public bool CanForceDamageInc()
	{
		return _forceDamageUpgrades + _forceDamageUpgradesNC < 2 && bricksToAssign > 0;
	}

	public bool ForceDamageDec()
	{
		if (_forceDamageUpgradesNC > 0)
		{
			_forceDamageUpgradesNC--;
			bricksToAssign++;
			return true;
		}
		return false;
	}

	public bool ForceDamageInc()
	{
		if (_forceDamageUpgrades + _forceDamageUpgradesNC < 2 && bricksToAssign > 0)
		{
			_forceDamageUpgradesNC++;
			bricksToAssign--;
			return true;
		}
		return false;
	}

	public bool CanForceHitRadiusDec()
	{
		return _forceHitRadiusUpgradesNC > 0;
	}

	public bool CanForceHitRadiusInc()
	{
		return _forceHitRadiusUpgrades + _forceHitRadiusUpgradesNC < 2 && bricksToAssign > 0;
	}

	public bool ForceHitRadiusDec()
	{
		if (_forceHitRadiusUpgradesNC > 0)
		{
			_forceHitRadiusUpgradesNC--;
			bricksToAssign++;
			return true;
		}
		return false;
	}

	public bool ForceHitRadiusInc()
	{
		if (_forceHitRadiusUpgrades + _forceHitRadiusUpgradesNC < 2 && bricksToAssign > 0)
		{
			_forceHitRadiusUpgradesNC++;
			bricksToAssign--;
			return true;
		}
		return false;
	}

	public bool CanForceChargeSpeedDec()
	{
		return _forceChargeSpeedUpgradesNC > 0;
	}

	public bool CanForceChargeSpeedInc()
	{
		return _forceChargeSpeedUpgrades + _forceChargeSpeedUpgradesNC < 2 && bricksToAssign > 0;
	}

	public bool ForceChargeSpeedDec()
	{
		if (_forceChargeSpeedUpgradesNC > 0)
		{
			_forceChargeSpeedUpgradesNC--;
			bricksToAssign++;
			return true;
		}
		return false;
	}

	public bool ForceChargeSpeedInc()
	{
		if (_forceChargeSpeedUpgrades + _forceChargeSpeedUpgradesNC < 2 && bricksToAssign > 0)
		{
			_forceChargeSpeedUpgradesNC++;
			bricksToAssign--;
			return true;
		}
		return false;
	}

	public void ConfirmSkills()
	{
		_lifeEnergyUpgrades += _lifeEnergyUpgradesNC;
		_jumpUpgrades += _jumpUpgradesNC;
		_damageUpgrades += _damageUpgradesNC;
		_laserRefHitUpgrades += _laserRefHitUpgradesNC;
		_forceDamageUpgrades += _forceDamageUpgradesNC;
		_forceHitRadiusUpgrades += _forceHitRadiusUpgradesNC;
		_forceChargeSpeedUpgrades += _forceChargeSpeedUpgradesNC;
		_lifeEnergyUpgradesNC = 0;
		_jumpUpgradesNC = 0;
		_damageUpgradesNC = 0;
		_laserRefHitUpgradesNC = 0;
		_forceDamageUpgradesNC = 0;
		_forceHitRadiusUpgradesNC = 0;
		_forceChargeSpeedUpgradesNC = 0;
	}

	public void CancelSkills()
	{
		bricksToAssign += _lifeEnergyUpgradesNC + _jumpUpgradesNC + _damageUpgradesNC + _laserRefHitUpgradesNC + _forceDamageUpgradesNC + _forceHitRadiusUpgradesNC + _forceChargeSpeedUpgradesNC;
		_lifeEnergyUpgradesNC = 0;
		_jumpUpgradesNC = 0;
		_damageUpgradesNC = 0;
		_laserRefHitUpgradesNC = 0;
		_forceDamageUpgradesNC = 0;
		_forceHitRadiusUpgradesNC = 0;
		_forceChargeSpeedUpgradesNC = 0;
	}

	public bool AreThereSkillsToConfirm()
	{
		return _lifeEnergyUpgradesNC + _jumpUpgradesNC + _damageUpgradesNC + _laserRefHitUpgradesNC + _forceDamageUpgradesNC + _forceHitRadiusUpgradesNC + _forceChargeSpeedUpgradesNC > 0;
	}

	public void SetDefaultSkills(int le, int jump, int dmg, int lrh)
	{
		_lifeEnergyUpgrades = le;
		_jumpUpgrades = jump;
		_damageUpgrades = dmg;
		_laserRefHitUpgrades = lrh;
	}

	public Team GetTeam()
	{
		return (characterId != 1 && characterId != 0) ? Team.SEPARATIST : Team.REPUBLIC;
	}

	public bool WonLevel(int levelNum)
	{
		int num = levelNum - 1;
		return levelProgress[num].won;
	}

	public int GetWonLevelCount()
	{
		int num = 0;
		for (int i = 0; i < 15; i++)
		{
			if (levelProgress[i].won)
			{
				num++;
			}
		}
		return num;
	}

	public bool WonLevels(int minLevel, int maxLevel)
	{
		for (int i = minLevel; i <= maxLevel; i++)
		{
			if (!levelProgress[i - 1].won)
			{
				return false;
			}
		}
		return true;
	}

	public void SetLevelWon(int levelNum)
	{
		int num = levelNum - 1;
		levelProgress[num].won = true;
	}

	public bool WonCurrentRelease()
	{
		return levelProgress[14].WonForFirstTime();
	}

	public bool JustWonAllTheGame()
	{
		return levelProgress[14].WonForFirstTime();
	}

	public string GetRankName()
	{
		if (WonLevel(13))
		{
			return Strings.Get(StringConsts.MASTER);
		}
		if (WonLevel(9))
		{
			return Strings.Get(StringConsts.CHAMPION);
		}
		if (WonLevel(7))
		{
			return Strings.Get(StringConsts.KNIGHT);
		}
		if (WonLevel(5))
		{
			return Strings.Get(StringConsts.SENTINEL);
		}
		if (WonLevel(3))
		{
			return Strings.Get(StringConsts.GUARDIAN);
		}
		if (WonLevel(5))
		{
			return Strings.Get(StringConsts.WARRIOR);
		}
		return Strings.Get(StringConsts.INITIATE);
	}

	public string GetRankPrefix()
	{
		int num = 0;
		for (int i = 0; i < 15; i++)
		{
			if (levelProgress[i].GetAchievementType() == AchievementType.GOLD)
			{
				num++;
			}
		}
		if (num >= 13)
		{
			return Strings.Get(StringConsts.GRAND);
		}
		if (num >= 6)
		{
			return Strings.Get(StringConsts.HIGH);
		}
		return Strings.Get(StringConsts.LORD);
	}

	public string GetXMLState()
	{
		string text = $"<charPrg id=\"{characterId}\" br=\"{bricksToAssign}\" lu=\"{lifeEnergyUpgrades}\" ju=\"{jumpUpgrades}\" du=\"{damageUpgrades}\" lrhu=\"{laserRefHitUpgrades}\" fdu=\"{forceDamageUpgrades}\" fhru=\"{forceHitRadiusUpgrades}\" fcsu=\"{forceChargeSpeedUpgrades}\">";
		for (int i = 0; i < levelProgress.Length; i++)
		{
			text += levelProgress[i].GetXMLState();
		}
		return text + "</charPrg>";
	}

	public void SetAtts(Hashtable atts)
	{
		bricksToAssign = Convert.ToInt32(atts["br"]);
		_lifeEnergyUpgrades = Convert.ToInt32(atts["lu"]);
		_jumpUpgrades = Convert.ToInt32(atts["ju"]);
		_damageUpgrades = Convert.ToInt32(atts["du"]);
		_laserRefHitUpgrades = Convert.ToInt32(atts["lrhu"]);
		_forceDamageUpgrades = Convert.ToInt32(atts["fdu"]);
		_forceHitRadiusUpgrades = Convert.ToInt32(atts["fhru"]);
		_forceChargeSpeedUpgrades = Convert.ToInt32(atts["fcsu"]);
	}

	public void SetLevelAtts(Hashtable atts)
	{
		int num = Convert.ToInt32(atts["id"]);
		if (num >= 0 && num < levelProgress.Length)
		{
			levelProgress[num].SetAtts(atts);
		}
	}
}
