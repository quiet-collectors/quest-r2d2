using UnityEngine;

[AddComponentMenu("Image Effects/Twirl")]
[ExecuteInEditMode]
public class TwirlEffect : ImageEffectBase
{
	public Vector2 radius;

	public float angle;

	public Vector2 center;

	public TwirlEffect()
	{
		ref Vector2 reference = ref radius;
		reference = new Vector2(0.3f, 0.3f);
		radius = radius;
		angle = 50f;
		ref Vector2 reference2 = ref center;
		reference2 = new Vector2(0.5f, 0.5f);
		center = center;
		base._002Ector();
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		ImageEffects.RenderDistortion(base.material, source, destination, angle, center, radius);
	}
}
