using UnityEngine;

public class PickeableItem : MonoBehaviour
{
	public enum ItemType
	{
		ITM_SIMPLE,
		ITM_SUPER,
		ITM_PLATINUM_BRICK
	}

	public ItemType itemType;

	public GameObject shinePSPrefab;

	public GameObject[] objsToDisableOnPick;

	public GameObject[] objToFadeOnPick;

	private bool _exploding;

	private float _accumTime;

	private bool _picked;

	private void Start()
	{
		_picked = false;
	}

	private void Update()
	{
		if (_exploding)
		{
			_accumTime += Time.deltaTime;
			if (_accumTime > 0.6f)
			{
				_exploding = false;
				base.gameObject.transform.parent.gameObject.SetActiveRecursively(state: false);
			}
		}
		if (_picked)
		{
			GameObject[] array = objToFadeOnPick;
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				GameObject gameObject = array[i];
				Color color = gameObject.GetComponent<Renderer>().material.GetColor("_TintColor");
				color[3] -= Time.deltaTime * 0.25f;
				gameObject.GetComponent<Renderer>().material.SetColor("_TintColor", color);
			}
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		if (_picked || !(c.gameObject.tag == "Player"))
		{
			return;
		}
		switch (itemType)
		{
		case ItemType.ITM_SIMPLE:
			SoundManager.PlaySound(base.gameObject.transform.parent.position, SndId.SND_PICK_ITEM);
			ScoreManager.AddSmallCrystal();
			break;
		case ItemType.ITM_SUPER:
			SoundManager.PlaySound(base.transform.localPosition, SndId.SND_PICK_RED_CRYSTAL);
			ScoreManager.AddLargeCrystal();
			break;
		case ItemType.ITM_PLATINUM_BRICK:
			ScoreManager.SetBrickTaken();
			SoundManager.PlaySound(base.transform.localPosition, SndId.SND_BLUE_CRYSTAL_PICK);
			break;
		}
		if (objsToDisableOnPick != null)
		{
			for (int i = 0; i < objsToDisableOnPick.Length; i++)
			{
				objsToDisableOnPick[i].GetComponent<Renderer>().enabled = false;
			}
		}
		if (shinePSPrefab != null)
		{
			GameObject gameObject = Object.Instantiate(shinePSPrefab, base.transform.position, Quaternion.Euler(Vector3.zero)) as GameObject;
			gameObject.transform.parent = base.transform;
		}
		_accumTime = 0f;
		_exploding = true;
		_picked = true;
		if (GuiMaster.instance != null && (bool)GuiMaster.instance.TopHud)
		{
			GuiMaster.instance.TopHud.showItems();
			GuiMaster.instance.TopHud.itemPickUp(ScoreManager.GetTotalItemsHudScore());
		}
	}
}
