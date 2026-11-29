Shader "Kefir/Kefir_Decor_Bush" {
	Properties {
		[NoScaleOffset] _BaseMap ("Base Color Map", 2D) = "white" {}
		_BaseColor ("Base Color", Vector) = (1,1,1,1)
		_SecondaryColor ("Secondary Color", Vector) = (1,1,1,1)
		_ThirdColor ("Third Color", Vector) = (1,1,1,1)
		_FourthColor ("Forth Color", Vector) = (1,1,1,1)
		[Space()] [NoScaleOffset] _BumpMap ("Normal Map", 2D) = "bump" {}
		[NoScaleOffset] _MaskMap ("MS Map | (R) — Metallic, (G) — Smothness, (B) — AO", 2D) = "white" {}
		_Metallic ("Metallic", Range(0, 1)) = 1
		_Smoothness ("Smoothneess", Range(0, 1)) = 1
		_AO ("AO", Range(0, 1)) = 1
		[Space()] [Header(Alpha Clipping)] [Toggle(_ALPHATEST_ON)] _AlphaClipping ("Alpha Clipping", Float) = 0
		_Cutoff ("Alpha Clip Threshold", Range(0, 1)) = 0.5
		[ToggleNoKeywords] _StableAlphaClipping ("Stable Alpha Clipping (Bilinear Clamp)", Float) = 0
		[Space()] [Header(Dissolve)] [ToggleNoKeywords] _IsDissolve ("Is Dissolve", Float) = 0
		_MinDissolveDistance ("Min Dissolve Distance", Float) = 2
		_MaxDissolveDistance ("Max Dissolve Distance", Float) = 4
		_MinDissolve ("Min Dissolve", Range(0, 1)) = 0
		_MaxDissolve ("Max Dissolve", Range(0, 1)) = 1
		_ExtraDistanceBehindCamera ("Extra distance behind camera", Range(-1, 0)) = -0.5
		[Space()] [Header(Wind Influence)] _WindBendingResistence ("_Wind Bending Resistence", Float) = 0.1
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