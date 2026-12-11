using UnityEngine;

public class PlayMusicNow : MonoBehaviour
{
	public AudioClip loseMusic;

	private bool _playingLoseMusic;

	private void Start()
	{
		_playingLoseMusic = false;
	}

	private void Update()
	{
		if (!_playingLoseMusic)
		{
			AudioSource.PlayClipAtPoint(loseMusic, base.gameObject.transform.position);
			_playingLoseMusic = true;
		}
	}
}
