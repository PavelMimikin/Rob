Shader "Kefir/Kefir_VFX_SixWayLighting" {
	Properties {
		_FlipbookRowsCount ("Flipbook Rows Count", Float) = 8
		[NoScaleOffset] _TLRA ("Top, Left, Right, Alpha", 2D) = "white" {}
		[NoScaleOffset] _BBFE ("Bottom, Back, Front, Emission", 2D) = "white" {}
		_Color ("Base Color", Vector) = (1,1,1,1)
		_Brightness ("Brightness", Float) = 1
		_BaseAlphaStrength ("Base Alpha Strength", Float) = 1
		_InShadowColorTint ("In Shadow Color Tint", Vector) = (0.5,0.5,0.5,1)
		_InShadowAlphaStrength ("In Shadow Alpha Strength", Float) = 1
		_MainLightIntensity ("Main Light Intensity", Float) = 1
		_AdditionalLightIntensity ("Additional Light Intensity", Float) = 1
		_SoftParticles ("Soft Particles", Float) = 2
		_EmissionColor ("Emission Color", Vector) = (0,0,0,0)
		_EmissionIntensity ("Emission Intensity", Float) = 0
		[Header(Dissolve)] [NoScaleOffset] _DissolveNoiseMask ("Dissolve Noise Mask", 2D) = "black" {}
		_DissolveMaskScale ("Dissolve Mask Scale", Float) = 1
		_DissolveMaskIntensity ("Dissolve Mask Intensity", Range(0, 3)) = 1
		_DissolveMaskSpeed ("Dissolve Mask Speed", Float) = 1
		[Header(Blend Mode)] [Enum(UnityEngine.Rendering.BlendMode)] _SourceBlend ("Source Blend", Float) = 5
		[Enum(UnityEngine.Rendering.BlendMode)] _DestBlend ("Destination Blend", Float) = 10
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType"="Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
			};

			struct Vertex_Stage_Output
			{
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			float4 _Color;

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return _Color; // RGBA
			}

			ENDHLSL
		}
	}
}