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

	private Collider _occupant;

	private GuiHudManager _hudManager;

	private int _soundChannelIdx = -1;

	private void Start()
	{
		_insideCharger = false;
		_eneryLeft = eneryCharge;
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
		if (!_occupant || !_psm || _psm.IsDead() || _psm.lifeEnergy >= _psm.GetMaxEnergy())
		{
			StopCharging();
			return;
		}
		if (Options.OnPause || Time.deltaTime <= 0f)
		{
			return;
		}

		// Only transfer whole points crossed this frame. The station keeps
		// fractional progress, and hits and pickups still affect current health.
		int remaining = Mathf.CeilToInt(_eneryLeft);
		int missing = (int)_psm.GetMaxEnergy() - _psm.lifeEnergy;
		float step = totalChargeInSecs > 0f ? Time.deltaTime * 100f / totalChargeInSecs : _eneryLeft;
		int reserve = Mathf.Max(0, remaining - missing);
		_eneryLeft = Mathf.Max(reserve, _eneryLeft - step);
		int gained = remaining - Mathf.CeilToInt(_eneryLeft);
		if (gained > 0)
		{
			_psm.lifeEnergy += gained;
			energyTo(_psm.lifeEnergy);
		}
		energyChargerProg.SetChargerLevel(_eneryLeft, eneryCharge);
		if (_eneryLeft <= 0f || _psm.lifeEnergy >= _psm.GetMaxEnergy())
		{
			StopCharging();
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		if (_insideCharger || _eneryLeft <= 0f || !c.CompareTag("Player")
			|| !c.TryGetComponent(out PlayerStateMaster player) || player.IsDead()
			|| player.lifeEnergy >= player.GetMaxEnergy())
		{
			return;
		}
		_psm = player;
		_occupant = c;
		_insideCharger = true;
		chargerOff.SetActiveRecursively(state: false);
		chargerOn.SetActiveRecursively(state: true);
		_soundChannelIdx = SoundManager.PlaySound(player.transform.position, SndId.SND_ENERGY_CHARGER_LOOP);
		startEnergyGain();
	}

	private void OnTriggerExit(Collider c)
	{
		if (_insideCharger && c == _occupant)
		{
			StopCharging();
		}
	}

	private void StopCharging()
	{
		_insideCharger = false;
		_occupant = null;
		_psm = null;
		chargerOn.SetActiveRecursively(state: false);
		chargerOff.SetActiveRecursively(state: _eneryLeft > 0f);
		if (_eneryLeft <= 0f && marker != null)
		{
			marker.SetActiveRecursively(state: false);
		}
		stopEnergyGain();
		SoundManager.StopSound(_soundChannelIdx);
		_soundChannelIdx = -1;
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
