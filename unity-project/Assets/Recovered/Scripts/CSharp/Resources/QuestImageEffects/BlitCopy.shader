Shader "Hidden/QuestR2D2/BlitCopy" {
	SubShader { Pass {
 		ZTest Always Cull Off ZWrite Off Fog { Mode Off }
		SetTexture [__RenderTex] { combine texture}	}}
Fallback Off }
