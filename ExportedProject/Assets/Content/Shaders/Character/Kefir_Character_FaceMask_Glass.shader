Shader "Kefir/Kefir_Character_FaceMask_Glass" {
	Properties {
		[ToggleNoKeywords] _IsUnderwater ("Underwater?", Float) = 0
		_Color ("Base Color", Vector) = (1,1,1,1)
		[Header(Textures)] [NoScaleOffset] _BaseMap ("Base Map", 2D) = "white" {}
		[NoScaleOffset] _BumpMap ("Normal Map", 2D) = "bump" {}
		_BumpMapTilingOffset ("Normal Tiling(XY) & Offset(ZW)", Vector) = (1,1,0,0)
		[Header(PBR)] _Metallic ("Metallic", Range(0, 1)) = 0
		_Smothness ("Smotheness", Range(0, 1)) = 0
		_OcclusionMap ("Occlusion", Range(0, 1)) = 0
		_BumpMapStrength ("Normal Strength", Range(0, 1)) = 0
		[Header(Dithering)] [ToggleNoKeywords] _IsCharacterDithering ("Is Character Dithering", Float) = 0
		_DitherAlpha ("Dither Alpha", Range(0, 1)) = 1
		[Header(Alpha Clipping)] [Toggle(_ALPHATEST_ON)] _AlphaClipping ("Alpha Clipping", Float) = 0
		_Cutoff ("Alpha Clip Threshold", Range(0, 1)) = 0.5
		[HideInInspector] _LightProbesBufferId ("LightProbesBufferId", Float) = 0
		[HideInInspector] _LightProbesBufferUsed ("LightProbesBufferUsed", Float) = 0
		[HideInInspector] _HeightLimitPositionWS ("Height Limit Position", Vector) = (0,0,0,0)
		[HideInInspector] _HeightLimitNormalWS ("Height Limit Normal", Vector) = (0,0,0,0)
		[HideInInspector] _HeightLimitEvaluate ("Height Limit Evaluate", Float) = 0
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