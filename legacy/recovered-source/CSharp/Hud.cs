using UnityEngine;

public class Hud : MonoBehaviour
{
	private GameObject _player;

	private IDamageable _playerDamage;

	private int _playerLifeBarWidth = 100;

	private int _playerLifeBarHeight = 22;

	private void Start()
	{
		_player = GameObject.FindGameObjectWithTag("Player");
		if (_player != null)
		{
			_playerDamage = _player.GetComponent(typeof(IDamageable)) as IDamageable;
		}
	}

	private void OnGUI()
	{
		if (_playerDamage != null)
		{
			int num = _playerDamage.GetEnergy() * _playerLifeBarWidth / 100;
			if (num > 0)
			{
				Rect position = new Rect(10f, Screen.height - _playerLifeBarHeight - 10, num, _playerLifeBarHeight);
				GUI.Box(position, "");
			}
		}
	}

	private void Update()
	{
	}
}
