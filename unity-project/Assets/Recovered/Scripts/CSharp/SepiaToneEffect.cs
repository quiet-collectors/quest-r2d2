using UnityEngine;

[AddComponentMenu("Image Effects/Sepia Tone")]
[ExecuteInEditMode]
public class SepiaToneEffect : ImageEffectBase
{
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		ImageEffects.BlitWithMaterial(base.material, source, destination);
	}
}
