Shader "Kefir/Kefir_FountainWater" {
	Properties {
		[Header(Base Settings)] [NoScaleOffset] _BaseMap ("Displacement (R), Waves (G), Second Color (B)", 2D) = "white" {}
		_Height ("Height", Float) = 0
		[NoScaleOffset] _BumpMap ("Normal Map", 2D) = "white" {}
		_NormalStrength ("Normal Strength", Float) = 1
		[NoScaleOffset] _FoamNoises ("Foam Noise1 (R), Foam Noise2 (G)", 2D) = "black" {}
		_NoisesSettings ("Noise1 Scale (X), Noise1 Speed (Y), Noise2 Scale (Z), Noise2 Speed (W)", Vector) = (1,1,1,1)
		_BaseColor ("Base Color", Vector) = (1,1,1,1)
		_SecondColor ("Second Color", Vector) = (1,1,1,1)
		_Smoothness ("Smoothness", Range(0, 1)) = 1
		_Metallic ("Metallic", Range(0, 1)) = 1
		[Header(Flipbook)] [RangeInt] _FlipbookRowsCount ("Flipbook Rows Count", Float) = 8
		_FlipbookSpeed ("Flipbook Speed", Float) = 1
		[Header(AO)] _AOIntensity ("AO Intensity", Range(0, 3)) = 1
		_AOMax ("AO Max", Float) = 5
		[Header(Scene Color)] _DistortionIntensity ("Distortion Intensity", Float) = 1
		_SceneColorIntensity ("Scene Color Intensity", Range(0, 1)) = 1
		[Header(Caustics)] [NoScaleOffset] _CausticsTexture ("Caustics Texture", 2D) = "white" {}
		_CausticsIntensity ("Caustics Intencity", Range(0, 1)) = 1
		_CausticsSize ("Caustics Size", Range(0, 1)) = 0.15
		_CausticsBlendDistanceY ("Caustics Blend Distance Y", Range(0, 10)) = 5
		[Header(Foams)] _FoamsColor ("Foams Color", Vector) = (1,1,1,1)
		_MainFoamsDistortion ("Main Foams Distortion", Float) = 1
		_MainFoamsIntensity ("Main Foams Intensity", Float) = 1
		_AdditionalFoamsDistortion ("Additional Foams Distortion", Float) = 1
		_AdditionalFoamsIntensity ("Additional Foams Intensity", Float) = 1
		_WavesFoamsDistortion ("Waves Foams Distortion", Float) = 1
		_WavesFoamsIntensity ("Waves Foams Intensity", Float) = 1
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