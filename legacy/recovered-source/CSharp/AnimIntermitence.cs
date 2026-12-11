using System;
using UnityEngine;

public class AnimIntermitence : MonoBehaviour
{
	public bool playOnStart;

	public float playFPS;

	public float fadeDuration = 0.5f;

	public float fadeFPS = 30f;

	private GuiObject obj;

	private bool currentlyVisible;

	private int playIntervalId;

	private int inIntervalId;

	private int outIntervalId;

	private void Start()
	{
		obj = (GuiObject)base.gameObject.GetComponent("GuiObject");
		currentlyVisible = false;
		obj.visible = currentlyVisible;
		if (playOnStart)
		{
			startIntermitence();
		}
	}

	public void startIntermitence()
	{
		if (playFPS != 0f)
		{
			float timeSegs = 1f / playFPS;
			playIntervalId = Interval.SetInterval(timeSegs, changeVisibility, loop: true);
		}
	}

	public void stopIntermitence()
	{
		Interval.ClearInterval(playIntervalId);
	}

	public void skipIntermitenceIn(string id)
	{
		if (id == base.name)
		{
			cancelIntermitenceIn();
		}
	}

	public void intermitenceIn(string id)
	{
		if ((id == base.name || id == "") && fadeFPS != 0f)
		{
			float timeSegs = 1f / fadeFPS;
			inIntervalId = Interval.SetInterval(timeSegs, changeVisibility, loop: true);
			Invoke("cancelIntermitenceIn", fadeDuration);
		}
	}

	private void cancelIntermitenceIn()
	{
		Interval.ClearInterval(inIntervalId);
		obj.visible = true;
		startIntermitence();
	}

	public void intermitenceOut(string id)
	{
		if ((id == base.name || id == "") && fadeFPS != 0f)
		{
			float timeSegs = 1f / fadeFPS;
			Interval.ClearInterval(playIntervalId);
			outIntervalId = Interval.SetInterval(timeSegs, changeVisibility, loop: true);
			Invoke("cancelIntermitenceOut", fadeDuration);
		}
	}

	private void cancelIntermitenceOut()
	{
		Interval.ClearInterval(outIntervalId);
		obj.visible = false;
	}

	private void changeVisibility(object source, EventArgs e)
	{
		obj.visible = currentlyVisible;
		if (!currentlyVisible)
		{
			currentlyVisible = true;
		}
		else
		{
			currentlyVisible = false;
		}
	}

	private void OnDisable()
	{
		Interval.ClearInterval(playIntervalId);
		Interval.ClearInterval(inIntervalId);
		Interval.ClearInterval(outIntervalId);
	}
}
