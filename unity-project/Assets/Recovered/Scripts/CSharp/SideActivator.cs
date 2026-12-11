using UnityEngine;

public class SideActivator : MonoBehaviour
{
	public GameObject[] republicSides;

	public GameObject[] separatistSides;

	public void EnableRepublicSide(int flavor)
	{
		republicSides[flavor].SetActiveRecursively(state: true);
	}

	public void EnableSeparatistSide(int flavor)
	{
		separatistSides[flavor].SetActiveRecursively(state: true);
	}
}
