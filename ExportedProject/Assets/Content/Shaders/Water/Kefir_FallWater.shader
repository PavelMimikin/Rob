Shader "Kefir/Kefir_FallWater" {
	Properties {
		[Header(Base Settings)] [NoScaleOffset] _BaseMap ("Splashes Mask Part1 (R), Splashes Mask Part2 (G), Alpha Mask Part1 (B), Alpha Mask Part2 (A))", 2D) = "white" {}
		[NoScaleOffset] _BumpPack ("Normal Map Part1 (RG), Normal Map Part2 (BA)", 2D) = "white" {}
		_NormalStrength ("Normal Strength", Float) = 1
		_BaseColor ("Base Color", Vector) = (1,1,1,1)
		_SecondColor ("Second Color", Vector) = (1,1,1,1)
		_SunIntensity ("Sun Intensity", Float) = 1
		_EmissionMax ("Emission Max", Float) = 5
		_Metallic ("Metallic", Range(0, 1)) = 0.5
		_Smoothness ("Smoothness", Range(0, 1)) = 0.5
		[Header(Flipbook)] [RangeInt] _FlipbookRowsCount ("Flipbook Rows Count", Float) = 4
		_FlipbookSpeed ("Flipbook Speed", Float) = 1
		[ToggleNoKeywords] _UseProgressFromParticleCustom ("UseProgressFromParticleCustom", Float) = 0
		[Header(AO)] _AOIntensity ("AO Intensity", Range(0, 3)) = 1
		_AOMax ("AO Max", Float) = 5
		[Header(Scene Color)] _DistortionIntensity ("Distortion Intensity", Float) = 1
		_SceneColorIntensity ("Scene Color Intensity", Range(0, 1)) = 1
		[Header(Vertex Animation)] [NoScaleOffset] _VertexAnimationNoise ("Vertex Animation Noise", 2D) = "white" {}
		_NoiseScale ("Noise Scale", Float) = 1
		_NoiseIntensity ("Noise Intensity", Float) = 1
		_VertexAnimationSpeed ("Vertex Animation Speed", Float) = 1
		_VertexAnimationIntensity ("Vertex Animation Intensity", Float) = 1
		_VertexAnimationAmplitude ("Vertex Animation Amplitude", Float) = 1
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