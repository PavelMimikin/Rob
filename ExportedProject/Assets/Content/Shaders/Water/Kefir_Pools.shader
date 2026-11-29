Shader "Kefir/Kefir_Pools" {
	Properties {
		[Header(Ripples)] [Space()] [Header(Water Settings)] _WaterTintColor ("Water Tint Color", Vector) = (1,1,1,1)
		_WaterBrightness ("Water Brightness", Range(0, 1)) = 0
		[NoScaleOffset] _BumpMap ("Normal Map", 2D) = "bump" {}
		_SampleBumpMapParameters01 ("Sample Normal Parameters 01 (X — Size | Y — Speed | ZW — Direction)", Vector) = (1,1,1,1)
		_SampleBumpMapParameters02 ("Sample Normal Parameters 02 (X — Size | Y — Speed | ZW — Direction)", Vector) = (1,1,1,1)
		_SampleBumpMapParameters03 ("Sample Normal Parameters 03 (X — Size | Y — Speed | ZW — Direction)", Vector) = (1,1,1,1)
		_BumpMapStrength ("Normal Strength", Range(0, 1)) = 1
		_DistortionStrength ("Distortion Strength", Float) = 0.1
		_TransparencyFade ("Transparency Fade", Range(0, 1)) = 1
		_TransparencyFadePower ("Transparency Fade Power", Float) = 1
		[Space()] [Header(Water Effects)] _WaterEffectsNormalStrengthMultiplier ("Water Effects Normal Strength Multiplier", Float) = 0.1
		_WaterEffectsDisplacementStrength ("Water Effects Displacement Strength", Float) = 0.05
		_WaterEffectsCausticsDistortionIntensity ("WaterEffectsCausticsDistortionIntensity", Float) = 0.1
		[Space()] [Header(Caustics and Displacement)] _CausticsTintColor ("Caustics Tint Color", Vector) = (1,1,1,1)
		[NoScaleOffset] _CausticsMap ("Caustics Map", 2D) = "black" {}
		_SampleCausticsParameters ("Sample Caustics Parameters (X — Size | Y — Speed | ZW — Direction)", Vector) = (1,1,1,1)
		[NoScaleOffset] _CausticsDistortionMap ("(RG) Caustics Distortion Map | (B) Vertex Displace", 2D) = "white" {}
		_SampleCausticsDistortionParameters ("Sample Caustics Distortion Parameters (X — Size | Y — Speed | ZW — Direction)", Vector) = (1,1,1,1)
		_CausticsDistortionIntensity ("Caustics Distortion Intensity", Float) = 1
		_SampleDisplacementParameters ("Sample Displacement Parameters (X — Size | Y — Speed | ZW — Direction)", Vector) = (1,1,1,1)
		_DisplacementIntensity ("Displacement Intensity", Float) = 0.01
		[Space()] [Header(Layer 1)] _Layer1TintColor ("Layer 1 Tint Color", Vector) = (1,1,1,1)
		[NoScaleOffset] _Layer1MaskMap ("Layer 1 Mask Map", 2D) = "black" {}
		[NoScaleOffset] _Layer1BaseMap ("Layer 1 Base Map", 2D) = "white" {}
		[NoScaleOffset] _Layer1BumpMap ("Layer 1 Bump Map", 2D) = "bump" {}
		_Layer1ScaleOffset ("Layer 1 Scale Offset", Vector) = (1,1,0,0)
		_Layer1Distortion ("Layer 1 Distortion", Range(0, 1)) = 0.01
		_Layer1Metallic ("Layer 1 Metallic", Range(0, 1)) = 0
		_Layer1Smoothness ("Layer 1 Smoothness", Range(0, 1)) = 0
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