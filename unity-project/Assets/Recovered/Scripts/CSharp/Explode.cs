using UnityEngine;

public class Explode : MonoBehaviour
{
	private Material mat;

	private float alpha;

	public Vector3 scaleTo;

	private Vector3 scaleFinal;

	public float totalTime = 1f;

	private float prop;

	private Color to;

	private void Start()
	{
		mat = base.GetComponent<Renderer>().material;
		prop = 0f;
		to = mat.GetColor("_TintColor");
		alpha = to.a;
		scaleFinal = base.transform.localScale;
	}

	private void Update()
	{
		prop += Time.deltaTime;
		scaleFinal = Vector3.Lerp(scaleFinal, scaleTo, prop / totalTime);
		base.transform.localScale = scaleFinal;
		alpha = Mathf.Lerp(alpha, 0f, prop / totalTime);
		to.a = alpha;
		mat.SetColor("_TintColor", to);
	}
}
