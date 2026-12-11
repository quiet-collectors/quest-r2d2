using UnityEngine;

public class CharactersRefs : MonoBehaviour
{
	public GameObject[] characters;

	public GameObject GetCharacter(int charNum)
	{
		return characters[charNum];
	}
}
