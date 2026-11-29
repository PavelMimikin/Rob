Shader "Kefir/Kefir_Character_Hair_Fur" {
	Properties {
		[Header(Hair Colors)] _HairColorR ("Hair Base Color 1 (R)", Vector) = (1,1,1,1)
		_HairColorG ("Hair Base Color 2 (G)", Vector) = (1,1,1,1)
		_HairColorB ("Hair Specular Color 1 (R)", Vector) = (1,1,1,1)
		_HairColorA ("Hair Specular Color 2 (G)", Vector) = (1,1,1,1)
		_HairPaintOption ("Hair Paint (0 — Hair Map | 1 — Vertex Color G", Range(0, 1)) = 1
		[Header(Textures)] _SpecularShiftMap ("Specular Shift Map", 2D) = "linearGrey" {}
		_SpecularShiftMapTile ("Specular Shift Map Tiling", Float) = 1
		_SpecularShiftFactor ("Shift Map Factor", Range(0, 1)) = 1
		[NoScaleOffset] _BaseMap ("Base Map", 2D) = "white" {}
		[NoScaleOffset] _MaskMap ("(GB) SA Map (A) Hair Map", 2D) = "white" {}
		[NoScaleOffset] _BumpMap ("Normal Map", 2D) = "bump" {}
		[Space()] [Header(SSS)] _SSSMap ("SSS Map", 2D) = "white" {}
		_SSSFactor ("SSS Factor", Range(0, 1)) = 0
		_SSSPower ("SSS Power", Float) = 1
		_ShadowmapIntensity ("Shadowmap Intencity", Range(0.6, 1)) = 1
		[Header(Anisotropy)] _AnisotropicSmoothnessMultiplier ("Anisotropic Smoothness Multiplier", Range(0, 2)) = 1
		_AnisotropicRotation ("Anisotropic Rotaiton", Range(0, 1)) = 0.25
		_AnisotropicPrimaryShift ("First Highlight Shift", Range(-2, 2)) = 0.5
		_AnisotropicPrimaryBrightnessMultiplier ("First Highlight Brightness Multiplier", Range(0, 5)) = 1
		_AnisotropicPrimarySmoothnessOffset ("First Hightlight Smoothness Offset", Range(0, 1)) = 0
		_AnisotropicSecondaryShift ("Second Highlight Shift", Range(-2, 2)) = -0.5
		_AnisotropicSecondaryBrightnessMultiplier ("Second Highlight Brightness Multiplier", Range(0, 5)) = 1
		_AnisotropicSecondarySmoothnessOffset ("Second Hightlight Smoothness Offset", Range(0, 1)) = 0
		[Header(Reflection Probes)] _ReflectionProbeIntensity ("Reflection Probe Intensity", Range(0, 2)) = 1
		_ReflectionProbeFresnel ("Reflection Probe Fresnel", Range(0, 1)) = 1
		[Header(PBR Constrains)] _HairAlbedoMinBrightness ("Hair Albedo Min Brightness", Range(0, 1)) = 0.01176
		[Header(Alpha Clipping)] [Toggle(_ALPHATEST_ON)] _AlphatestOn ("Alpha Clipping", Float) = 0
		_Cutoff ("Alpha Clip Threshold", Range(0, 1)) = 0.5
		[Header(Dithering)] [ToggleNoKeywords] _IsCharacterDithering ("Is Character Dithering", Float) = 0
		_DitherAlpha ("Dither Alpha", Range(0, 1)) = 1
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