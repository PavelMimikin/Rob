Shader "Kefir/Kefir_Character_BSSDF" {
	Properties {
		[Header(MatCap)] [NoScaleOffset] _MatCapMap ("MatCap Map(RGB)", 2D) = "black" {}
		_MatCapMapStrength ("MatCap Strength", Range(0.5, 5)) = 4
		_MatCapMapPower ("MatCap Power", Float) = 2
		_MatCapMapSkinSmoothnessMultiplier ("MatCap Skin Smoothness Multiplier", Float) = 1
		_MatCapMapClothSmoothnessMultiplier ("MatCap Cloth Smoothness Multiplier", Float) = 1
		[Header(Colors)] _SkinColor ("Skin Color", Vector) = (1,1,1,1)
		_MakeupColor0 ("Makeup Color 0 (R)", Vector) = (1,1,1,1)
		_MakeupColor1 ("Makeup Color 1 (G)", Vector) = (1,1,1,1)
		_MakeupColor2 ("Makeup Color 2 (B)", Vector) = (1,1,1,1)
		[Header(Eye Glint)] [ToggleNoKeywords] _EyeGlintEnabled ("Eye Glint Enable", Float) = 0
		_EyeGlintColor ("Eye Glint Color", Vector) = (0,0,0,0)
		_EyeGlintSize ("Eye Glint Size", Range(0.98, 0.999)) = 0.99595
		_EyeGlintHardness ("Eye Glint Hardness", Range(0, 1)) = 0.9
		_EyeGlintHeightOffset ("Eye Glint Height Offset", Range(-1, 1)) = 0
		[Header(Textures)] [NoScaleOffset] _BaseMap ("Base Map", 2D) = "white" {}
		[NoScaleOffset] _MaskMap ("Mask Map (M, S, AO, Skin)", 2D) = "white" {}
		[NoScaleOffset] _BumpMap ("Normal Map", 2D) = "bump" {}
		[NoScaleOffset] _MakeupMap ("Makeup Map", 2D) = "black" {}
		[NoScaleOffset] _DetailMap ("Detail Map", 2D) = "black" {}
		[NoScaleOffset] _DetailNormalMap ("Detail Normal Map", 2D) = "bump" {}
		[Header(Tatoo)] [NoScaleOffset] _TattooBaseMap ("Tatoo Base Map", 2D) = "black" {}
		_TattooCurrentSegment ("Tatoo Current Segment", Float) = 0
		_TattooBaseMapMipMapsBiasOffset ("Tattoo BaseMap MipMaps Bias Offset", Range(-2, 0)) = -1
		[Header(Blood)] [NoScaleOffset] _BloodMap ("Blood Map", 2D) = "black" {}
		_BloodAmount ("Blood Amount", Range(0, 1)) = 0
		_BloodColorOnSkin ("Blood Color On Skin", Vector) = (0.31,0,0,1)
		_BloodColorOnCloth ("Blood Color On Cloth", Vector) = (0.47,0,0,1)
		_BloodSmoothnessOnSkin ("Blood Smoothness On Skin", Float) = 0.8
		_BloodSmoothnessClothMultiply ("Blood Smoothness Cloth Multiply", Float) = 2
		_SmoothAbsorptionThreshold ("Smooth Absorption Threshold", Float) = 0.35
		[Header(SSS)] [NoScaleOffset] _SSSMap ("SSS Map (need to be sRGB on)", 2D) = "black" {}
		_LightWrap ("Light Wrap", Range(0, 1)) = 0.13
		_SSSColor ("SSS Color", Vector) = (0.88,0.77,0.72,1)
		_SSSColorIntensity ("SSS Color Intensity", Float) = 3.2
		_BackLitPower ("Backlit power", Float) = 1
		[Header(Dirt)] _DirtBaseColor ("Dirt Base Color", Vector) = (1,1,1,1)
		_DirtAmount ("Dirt Amount", Range(0, 1)) = 0
		_DirtBaseHeight ("Dirt Base Heigth", Float) = 1.8
		[NoScaleOffset] _DirtBaseMap ("Dirt Base Map", 2D) = "white" {}
		[Header(Water)] _WaterDarkening ("Water Darkening", Range(0, 1)) = 0.2
		_WaterAmount ("Water Amount", Range(0, 1)) = 0
		_WaterBaseHeight ("Water Base Heigth", Float) = 1.8
		[NoScaleOffset] _WaterNoiseMap ("Water Noise Map", 2D) = "white" {}
		_WaterNoiseMinLevel ("Water Noise Min Level", Range(0, 1)) = 0
		_WaterNoiseMidPointLevel ("Water Noise Mid Point Level", Range(0, 5)) = 0.5
		_WaterNoiseMaxLevel ("Water Noise Max Level", Range(0, 5)) = 1
		_WaterGradientPower ("Water Gradient Power", Range(0, 5)) = 1
		_WaterGradientMultiplier ("Water Gradient Multiplier", Range(0, 5)) = 1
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