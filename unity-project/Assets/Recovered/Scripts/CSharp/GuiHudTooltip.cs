using UnityEngine;

[ExecuteInEditMode]
public class GuiHudTooltip : GuiObjectContainer
{
	public static GuiHudTooltip instance;

	private GuiLabel TextObject;

	private AnimPositionFromTo anim;

	private float minDuration = 3f;

	private float timePerChar = 0.065f;

	private int minHeight = 44;

	private int minLineHeight = 5;

	private void Awake()
	{
		instance = this;
		visible = false;
		TextObject = (GuiLabel)GetComponentInChildren(typeof(GuiLabel));
		anim = (AnimPositionFromTo)base.gameObject.GetComponent(typeof(AnimPositionFromTo));
	}

	private int getTextHeight()
	{
		GUIStyle gUIStyle = ((!(TextObject.GUISkin == null)) ? TextObject.GUISkin.GetStyle("Label") : TextObject.GUIStyle);
		Vector2 vector = QuestBitmapText.Size(gUIStyle, TextObject.GUISkin, TextObject.text);
		int num = (int)Mathf.Ceil(vector.x / TextObject.finalRect.width);
		return (int)((float)num * (vector.y + (float)minLineHeight)) + minHeight;
	}

	private void setHeight()
	{
		height = getTextHeight();
		ref Vector3 positionTo = ref anim.positionTo;
		positionTo = new Vector3(0f, 0f, 0f);
		ref Vector3 positionFrom = ref anim.positionFrom;
		positionFrom = new Vector3(0f, height, 0f);
	}

	public void showTooltip()
	{
		visible = true;
		anim.goToPosition(base.name);
	}

	public void showTooltip(string text)
	{
		float num = minDuration + (float)text.Length * timePerChar;
		showTooltip(text, num);
		Debug.Log(num);
	}

	public void showTooltip(string text, float duration)
	{
		CancelInvoke();
		setText(text);
		showTooltip();
		if (duration > 0f)
		{
			Invoke("hideTooltip", duration);
		}
	}

	public void hideTooltip()
	{
		CancelInvoke();
		anim.comeFromPosition(base.name);
		Invoke("onHidden", anim.positionFromDuration);
	}

	public void HideToolTipNow()
	{
		CancelInvoke();
		visible = false;
	}

	private void onHidden()
	{
		visible = false;
	}

	public void setText(string text)
	{
		if (TextObject == null)
		{
			TextObject = (GuiLabel)GetComponentInChildren(typeof(GuiLabel));
		}
		TextObject.text = text;
		setHeight();
		y = (int)anim.positionFrom.y;
	}
}
