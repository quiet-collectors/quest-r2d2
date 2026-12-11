using UnityEngine;

public class DelayHack : MonoBehaviour
{
	public AudioClip[] soundClips;

	private void Start()
	{
		GameObject gameObject = GameObject.Find("Managers");
		gameObject.AddComponent<SoundList>();
		gameObject.AddComponent<SoundManager>();
		SoundList soundList = gameObject.GetComponent(typeof(SoundList)) as SoundList;
		soundList.soundClips = soundClips;
	}
}
