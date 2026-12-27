using UnityEngine;

public class KeyCombo : MonoBehaviour
{
	public int ID;

	public string[] comboKeys;

	private float currentCooldown;

	public float cooldown = 0.5f;

	public int currentKey;

	private float currentResetCooldown;

	public float resetCooldown = 1f;

	private bool comboComplete;

	private float lastSign;

	public bool ComboComplete
	{
		get
		{
			if (comboComplete)
			{
				currentKey = 0;
				comboComplete = false;
				currentResetCooldown = resetCooldown;
				return true;
			}
			return false;
		}
	}

	public void Start()
	{
		currentCooldown = cooldown;
		currentResetCooldown = resetCooldown;
	}

	public void Update()
	{
		if (Options.OnPause)
		{
			// Input still runs while the combo's game-time clock is stopped.
			currentKey = 0;
			comboComplete = false;
			currentCooldown = cooldown;
			currentResetCooldown = resetCooldown;
			return;
		}
		if (!comboComplete && Input.GetKeyDown(comboKeys[currentKey]))
		{
			currentCooldown = cooldown;
			currentKey += ((currentKey < comboKeys.Length) ? 1 : 0);
			if (currentKey == comboKeys.Length)
			{
				comboComplete = true;
				currentKey = 0;
			}
		}
		currentCooldown -= Time.deltaTime;
		if (!(currentCooldown < 0f))
		{
			return;
		}
		currentCooldown = 0f;
		if (!comboComplete)
		{
			currentKey = 0;
			return;
		}
		currentResetCooldown -= Time.deltaTime;
		if (currentResetCooldown < 0f)
		{
			currentKey = 0;
			comboComplete = false;
			currentResetCooldown = resetCooldown;
		}
	}
}
