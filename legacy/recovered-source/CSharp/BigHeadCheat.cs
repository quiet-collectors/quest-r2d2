using UnityEngine;

public class BigHeadCheat : MonoBehaviour
{
	public bool isCheatEnabled;

	public GameObject[] headBone;

	public float headScale = 2f;

	private void Start()
	{
	}

	private void OnEnable()
	{
		isCheatEnabled = CheatMaster.instance.HasCheatEnabled("BIGHEADS");
	}

	private void Update()
	{
	}

	private void LateUpdate()
	{
		if (isCheatEnabled && headBone != null)
		{
			for (int i = 0; i < headBone.Length; i++)
			{
				Transform obj = headBone[i].transform;
				Vector3 localScale = new Vector3(headScale, headScale, headScale);
				obj.localScale = localScale;
			}
		}
	}
}
