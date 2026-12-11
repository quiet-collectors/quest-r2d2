using UnityEngine;

public class KeyComboMaster : MonoBehaviour
{
	public const int LEFT_DASH = 0;

	public const int RIGHT_DASH = 1;

	public const int UP_DASH = 2;

	public const int DOWN_DASH = 3;

	private KeyCombo[] combos;

	public static KeyComboMaster instance;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		Component[] components = GetComponents(typeof(KeyCombo));
		int num = components.Length;
		combos = new KeyCombo[num];
		for (int i = 0; i < num; i++)
		{
			combos[i] = components[i] as KeyCombo;
		}
	}

	public bool GetCombo(int id)
	{
		if (combos == null)
		{
			return false;
		}
		for (int i = 0; i < combos.Length; i++)
		{
			if (combos[i].ID == id)
			{
				return combos[i].ComboComplete;
			}
		}
		return false;
	}
}
