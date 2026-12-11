using UnityEngine;

public class DiamondExplode : MonoBehaviour
{
	private Vector3 initPos;

	private Vector3 finalPos;

	private float maxDistance = 0.5f;

	private float time;

	private bool _exploding;

	private float _accumTime;

	public GameObject shinePSPrefab;

	public GameObject[] objsToDisableOnPick;

	private void Start()
	{
		initPos = base.transform.position;
		finalPos = base.transform.position;
		finalPos.y += maxDistance;
	}

	private void Update()
	{
		time += Time.deltaTime * 2f;
		base.transform.position = Vector3.Lerp(initPos, finalPos, time);
		if (!_exploding)
		{
			if (!((double)Vector3.Distance(base.transform.position, finalPos) < 0.01))
			{
				return;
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
			if (GuiMaster.instance != null && (bool)GuiMaster.instance.TopHud)
			{
				SoundManager.PlaySound(base.gameObject.transform.parent.position, SndId.SND_BLUE_CRYSTAL);
				ScoreManager.AddLargeCrystal();
				GuiMaster.instance.TopHud.showItems();
				GuiMaster.instance.TopHud.itemPickUp(ScoreManager.GetTotalItemsHudScore());
			}
		}
		else
		{
			_accumTime += Time.deltaTime;
			if (_accumTime > 0.6f)
			{
				base.gameObject.transform.parent.gameObject.SetActiveRecursively(state: false);
			}
		}
	}
}
