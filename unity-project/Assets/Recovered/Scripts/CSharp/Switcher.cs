using UnityEngine;

public class Switcher : MonoBehaviour
{
	public Object[] SwitchStages;

	private IStage[] stages;

	public bool loop;

	public uint currentStage;

	private bool isPlaying;

	private void Start()
	{
		stages = new IStage[SwitchStages.Length];
		for (int i = 0; i < SwitchStages.Length; i++)
		{
			stages[i] = (IStage)SwitchStages[i];
		}
	}

	private void Update()
	{
		if (!isPlaying)
		{
			return;
		}
		if (stages[currentStage].isFinished)
		{
			stages[currentStage].end();
			currentStage++;
			if (currentStage == stages.Length)
			{
				if (loop)
				{
					currentStage = 0u;
					stages[currentStage].begin();
				}
				else
				{
					End();
				}
			}
			else
			{
				stages[currentStage].begin();
			}
		}
		else
		{
			stages[currentStage].operate();
		}
	}

	public void Play()
	{
		isPlaying = true;
		stages[currentStage].begin();
	}

	public void Stop()
	{
		isPlaying = false;
	}

	public void End()
	{
		isPlaying = false;
	}
}
