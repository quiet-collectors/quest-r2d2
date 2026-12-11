using UnityEngine;

public class EnergyCharger : MonoBehaviour
{
	public float eneryCharge = 100f;

	public GameObject chargerOn;

	public GameObject chargerOff;

	public GameObject marker;

	public float totalChargeInSecs = 3f;

	public EnergyChargerProgress energyChargerProg;

	private bool _insideCharger;

	private float _eneryLeft;

	private PlayerStateMaster _psm;

	private float _initialEnergyLeft;

	private float _initialLifeEnergy;

	private GuiHudManager _hudManager;

	private int _soundChannelIdx = -1;

	private void Start()
	{
		_insideCharger = false;
		_eneryLeft = eneryCharge;
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		if (gameObject != null)
		{
			_psm = gameObject.GetComponent(typeof(PlayerStateMaster)) as PlayerStateMaster;
		}
		if (marker != null)
		{
			marker.SetActiveRecursively(state: true);
		}
		if (chargerOn != null)
		{
			chargerOn.SetActiveRecursively(state: false);
		}
		if (chargerOff != null)
		{
			chargerOff.SetActiveRecursively(state: true);
		}
		energyChargerProg.SetChargerLevel(_eneryLeft, eneryCharge);
		_soundChannelIdx = -1;
	}

	private void Update()
	{
		if (!_insideCharger)
		{
			return;
		}
		if (_psm == null)
		{
			GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
			if (gameObject != null)
			{
				_psm = gameObject.GetComponent(typeof(PlayerStateMaster)) as PlayerStateMaster;
			}
		}
		if (_psm == null)
		{
			return;
		}
		float num = Time.deltaTime * 100f / totalChargeInSecs;
		_eneryLeft -= num;
		energyChargerProg.SetChargerLevel(_eneryLeft, eneryCharge);
		_psm.lifeEnergy = (int)Mathf.Floor(_initialLifeEnergy + (_initialEnergyLeft - _eneryLeft));
		_psm.lifeEnergy = (int)Mathf.Clamp(_psm.lifeEnergy, 0f, _psm.GetMaxEnergy());
		energyTo(_psm.lifeEnergy);
		if ((float)_psm.lifeEnergy == _psm.GetMaxEnergy())
		{
			_insideCharger = false;
			chargerOn.SetActiveRecursively(state: false);
			if (_eneryLeft <= 0f)
			{
				marker.SetActiveRecursively(state: false);
			}
			stopEnergyGain();
			SoundManager.StopSound(_soundChannelIdx);
		}
		else if (_eneryLeft <= 0f)
		{
			_eneryLeft = 0f;
			energyChargerProg.SetChargerLevel(_eneryLeft, eneryCharge);
			_insideCharger = false;
			chargerOn.SetActiveRecursively(state: false);
			chargerOff.SetActiveRecursively(state: false);
			marker.SetActiveRecursively(state: false);
			SoundManager.StopSound(_soundChannelIdx);
			stopEnergyGain();
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		if (c.gameObject.tag != "Player" || !(_eneryLeft > 0f))
		{
			return;
		}
		if (_psm == null)
		{
			GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
			if (gameObject != null)
			{
				_psm = gameObject.GetComponent(typeof(PlayerStateMaster)) as PlayerStateMaster;
			}
		}
		if (_psm != null && (float)_psm.lifeEnergy < _psm.GetMaxEnergy())
		{
			chargerOff.SetActiveRecursively(state: false);
			chargerOn.SetActiveRecursively(state: true);
			_insideCharger = true;
			_initialEnergyLeft = _eneryLeft;
			_initialLifeEnergy = _psm.lifeEnergy;
			_soundChannelIdx = SoundManager.PlaySound(_psm.gameObject.transform.position, SndId.SND_ENERGY_CHARGER_LOOP);
			startEnergyGain();
		}
	}

	private void OnTriggerExit(Collider c)
	{
		_insideCharger = false;
		chargerOn.SetActiveRecursively(state: false);
		if (_eneryLeft > 0f)
		{
			chargerOff.SetActiveRecursively(state: true);
		}
		stopEnergyGain();
		SoundManager.StopSound(_soundChannelIdx);
	}

	private GuiHudManager getGuiHudManager()
	{
		if (_hudManager == null)
		{
			GameObject gameObject = GameObject.Find("MainGUI");
			if (gameObject != null)
			{
				_hudManager = gameObject.GetComponentInChildren(typeof(GuiHudManager)) as GuiHudManager;
			}
		}
		return _hudManager;
	}

	private void startEnergyGain()
	{
		_hudManager = getGuiHudManager();
		if (_hudManager != null)
		{
			_hudManager.startEnergyGain();
		}
	}

	private void stopEnergyGain()
	{
		_hudManager = getGuiHudManager();
		if (_hudManager != null)
		{
			_hudManager.stopEnergyGain();
		}
	}

	private void energyTo(int val)
	{
		_hudManager = getGuiHudManager();
		if (_hudManager != null)
		{
			_hudManager.energyTo(val);
		}
	}
}
