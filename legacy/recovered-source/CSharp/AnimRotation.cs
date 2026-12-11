using UnityEngine;

public class AnimRotation : MonoBehaviour
{
	public float speed = 1f;

	private GuiObject obj;

	private float currentRotation;

	private void Start()
	{
		obj = (GuiObject)base.gameObject.GetComponent(typeof(GuiObject));
		currentRotation = obj.rotation;
	}

	private void Update()
	{
		currentRotation += speed;
		if (currentRotation >= 360f)
		{
			currentRotation = 0f;
		}
		obj.rotation = currentRotation;
	}
}
