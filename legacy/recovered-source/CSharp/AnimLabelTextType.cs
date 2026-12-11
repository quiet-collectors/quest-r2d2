using System;
using UnityEngine;

public class AnimLabelTextType : MonoBehaviour
{
	public float playFPS = 30f;

	private GuiLabel obj;

	private string currentText;

	private int currentCharNum;

	private int playIntervalId;

	private void Start()
	{
		obj = base.gameObject.GetComponent(typeof(GuiLabel)) as GuiLabel;
		currentText = obj.text;
		obj.text = "";
	}

	private void startTyping(string id)
	{
		if (id == base.name)
		{
			currentCharNum = 0;
			typeChar(this, null);
			if (currentText.Length > 0)
			{
				float timeSegs = 1f / playFPS;
				playIntervalId = Interval.SetInterval(timeSegs, typeChar, loop: true);
			}
		}
	}

	private void skipTyping(string id)
	{
		if (id == base.name)
		{
			Interval.ClearInterval(playIntervalId);
			obj.text = currentText;
		}
	}

	private void typeChar(object source, EventArgs e)
	{
		if (currentCharNum < currentText.Length)
		{
			obj.text += currentText[currentCharNum];
			currentCharNum++;
		}
		else
		{
			Interval.ClearInterval(playIntervalId);
		}
	}

	private void OnDisable()
	{
		Interval.ClearInterval(playIntervalId);
	}
}
