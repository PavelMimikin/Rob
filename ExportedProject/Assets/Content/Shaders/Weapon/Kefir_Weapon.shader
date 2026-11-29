Shader "Kefir/Kefir_Weapon" {
	Properties {
		[Header(Textures)] [NoScaleOffset] _BaseMap ("Base Color Map", 2D) = "white" {}
		[NoScaleOffset] _BumpMap ("Normal Map", 2D) = "bump" {}
		[NoScaleOffset] _MaskMap ("MSA Map", 2D) = "white" {}
		[Header(Skin)] _SkinBlend ("Skin Blend", Range(0, 1)) = 0
		_SkinNormalBlend ("Skin Normal Blend", Range(0, 1)) = 0
		_SkinTint ("Skin Tint", Vector) = (1,1,1,1)
		[NoScaleOffset] _SkinMask ("Skin Mask (UV0)", 2D) = "white" {}
		[NoScaleOffset] _SkinPatternMap ("Skin Pattern Map (UV1)", 2D) = "white" {}
		[NoScaleOffset] _SkinPatternNormalMap ("Skin Pattern Normal Map (UV1)", 2D) = "bump" {}
		[NoScaleOffset] _RampMap ("Ramp Map", 2D) = "white" {}
		_RampValue ("Ramp Value", Range(0, 1)) = 0
		_SkinST ("Skin ST (XY - Scale, ZW - Offset)", Vector) = (1,1,0,0)
		[Header(Dithering)] [ToggleNoKeywords] _IsCharacterDithering ("Is Character Dithering", Float) = 0
		_DitherAlpha ("Dither Alpha", Range(0, 1)) = 1
		[Header(Alpha Clipping)] [Toggle(_ALPHATEST_ON)] _AlphaClipping ("Alpha Clipping", Float) = 0
		_Cutoff ("Alpha Clip Threshold", Range(0, 1)) = 0.5
		[Space()] [Enum(Yes, 8, No, 3)] _StencilOp ("Visible through the scope", Float) = 8
		[HideInInspector] _LightProbesBufferId ("LightProbesBufferId", Float) = 0
		[HideInInspector] _LightProbesBufferUsed ("LightProbesBufferUsed", Float) = 0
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