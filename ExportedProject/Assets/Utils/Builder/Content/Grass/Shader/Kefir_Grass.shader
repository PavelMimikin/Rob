Shader "Kefir/Grass" {
	Properties {
		[NoScaleOffset] _BaseMap ("Base Color Map", 2D) = "white" {}
		[NoScaleOffset] _MaskMap ("MSA Map", 2D) = "black" {}
		[NoScaleOffset] _BumpMap ("Normal Map", 2D) = "bump" {}
		[Toggle(_NO_NORMAL_MAP)] _NoNormalMap ("No Normal Map", Float) = 0
		_BaseColor ("Base Color (Alpha lerp color)", Vector) = (1,1,1,0)
		_ShadowNormalBias ("Shadow Normal Bias", Range(-0.2, 0.2)) = 0.03
		_TerrainNormalImportance ("Terrain Normal Importance", Range(0, 1)) = 0.8
		_Cutoff ("Alpha Clip Threshold", Range(0, 1)) = 0.5
		[Header(BlendWithGround)] _BlendWithGroundMaxIntensity ("Blend With Ground Max Intensity", Range(0, 1)) = 0.5
		_BlendWithGroundHeight ("Blend With Ground Height", Range(0, 1)) = 0.1
		_BlendWithGroundHeightSmoothBorder ("Blend With Ground Height Smooth Border", Range(0, 1)) = 0.1
		_BlendWithGroundColorMultiplier ("Blend With Ground Color Multiplier", Range(0, 10)) = 5
		_BlendWithGroundColor ("Blend With Ground Color(Only for not Builder Grass)", Vector) = (0.5,0.5,0.5,1)
		[Header(SmoothAppearing)] _GrassHeight ("Grass Height", Range(0, 1)) = 0.5
		[Header(SimpleLightingOnly)] _AOPower ("AO Power", Range(0, 1)) = 1
		[Header(Wind)] [NoScaleOffset] _WindTexture ("Wind Texture", 2D) = "white" {}
		_WindFrequency ("Wind Frequency", Range(0, 0.25)) = 0
		_WindScale ("Wind Scale", Range(0, 0.5)) = 0.5
		_WindTurbulence ("Wind Turbulence", Range(0, 1)) = 0
		[Header(Emitter Interaction)] _GrassEffectEmitterOscillationStrength ("Emitter Oscillation Strength", Range(0, 0.5)) = 0.15
		_GrassEffectEmitterOscillationFrequency ("Emitter Oscillation Frequency", Range(0, 10)) = 0.5
		[Header(Render State)] [Enum(UnityEngine.Rendering.CompareFunction)] [HideInInspector] _ZTest ("ZTest", Float) = 4
		[Enum(Off, 0, On, 1)] [HideInInspector] _ZWrite ("ZWrite", Float) = 1
		[HideInInspector] _InstancesOffset ("InstancesOffset", Float) = 0
		[HideInInspector] _LodDebugColor ("Lod Debug Color", Vector) = (1,1,1,1)
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType" = "Opaque" }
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

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return float4(1.0, 1.0, 1.0, 1.0); // RGBA
			}

			ENDHLSL
		}
	}
}