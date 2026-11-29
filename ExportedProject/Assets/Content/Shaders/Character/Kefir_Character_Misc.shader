Shader "Kefir/Kefir_Character_Misc" {
	Properties {
		[Header(Textures)] [NoScaleOffset] _BaseMap ("Base Color Map", 2D) = "white" {}
		[NoScaleOffset] _MaskMap ("MSA Map (RGB), Glitter (A)", 2D) = "white" {}
		[NoScaleOffset] _BumpMap ("Normal Map", 2D) = "bump" {}
		_GlitterIntensity ("Glitter Intensity", Range(0, 10)) = 0
		_GlitterPower ("Glitter Power", Range(0, 1000)) = 0
		_GlitterFreq ("Glitter Freq", Range(0, 1000)) = 0.2
		_GlitterMultCorrection ("Glitter Mult", Range(0, 1000)) = 0.2
		_GlitterAddCorrection ("Glitter Add", Range(0, 1000)) = 0.2
		[Space()] [Header(Dithering)] [ToggleNoKeywords] _IsCharacterDithering ("Is Character Dithering", Float) = 0
		_DitherAlpha ("Dither Alpha", Range(0, 1)) = 1
		[Header(Alpha Clipping)] [Toggle(_ALPHATEST_ON)] _AlphaClipping ("Alpha Clipping", Float) = 0
		_Cutoff ("Alpha Clip Threshold", Range(0, 1)) = 0.5
		[Header(Water)] _WaterDarkening ("Water Darkening", Range(0, 1)) = 0.2
		_WaterAmount ("Water Amount", Range(0, 1)) = 0
		_WaterBaseHeight ("Water Base Heigth", Float) = 1.8
		[NoScaleOffset] _WaterNoiseMap ("Water Noise Map", 2D) = "white" {}
		_WaterNoiseMinLevel ("Water Noise Min Level", Range(0, 1)) = 0
		_WaterNoiseMidPointLevel ("Water Noise Mid Point Level", Range(0, 5)) = 0.5
		_WaterNoiseMaxLevel ("Water Noise Max Level", Range(0, 5)) = 1
		_WaterGradientPower ("Water Gradient Power", Range(0, 5)) = 1
		_WaterGradientMultiplier ("Water Gradient Multiplier", Range(0, 5)) = 1
		[HideInInspector] _LightProbesBufferId ("LightProbesBufferId", Float) = 0
		[HideInInspector] _LightProbesBufferUsed ("LightProbesBufferUsed", Float) = 0
		[HideInInspector] _HeightLimitPositionWS ("Height Limit Position", Vector) = (0,0,0,0)
		[HideInInspector] _HeightLimitNormalWS ("Height Limit Normal", Vector) = (0,0,0,0)
		[HideInInspector] _HeightLimitEvaluate ("Height Limit Evaluate", Float) = 0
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