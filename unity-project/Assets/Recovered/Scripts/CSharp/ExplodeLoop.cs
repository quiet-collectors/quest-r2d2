using UnityEngine;

public class ExplodeLoop : MonoBehaviour
{
	private Material mat;

	private float alpha;

	public float multiply;

	public Vector3 scaleTo;

	private Vector3 scaleFinal;

	public float totalTime = 1f;

	private float prop;

	public Animation anim;

	public float alphaStart = 1f;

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
		if (!(anim == null))
		{
			prop += Time.deltaTime;
			if (prop > anim.clip.length)
			{
				prop = 0f;
				return;
			}
			scaleFinal = Vector3.Lerp(scaleFinal, scaleTo, prop * anim.clip.length);
			base.transform.localScale = scaleFinal;
			alpha = Mathf.Lerp(alphaStart, 0f, prop * anim.clip.length * multiply);
			to.a = alpha;
			mat.SetColor("_TintColor", to);
		}
	}
}
