using UnityEngine;

public class TransitionMaster : MonoBehaviour
{
	public GameObject fadeToBlack;

	public static TransitionMaster instance;

	public void Start()
	{
		instance = this;
	}
}
