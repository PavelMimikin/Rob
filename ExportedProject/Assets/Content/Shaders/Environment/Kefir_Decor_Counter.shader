Shader "Kefir/Kefir_Decor_Counter" {
	Properties {
		[IntRange] _Number ("Number", Range(0, 9999999)) = 1234567
		_Cutoff ("Alpha Clip Threshold", Range(0, 1)) = 0.5
		[NoScaleOffset] _BaseMap ("Base Map", 2D) = "white" {}
		_Metallic ("Metallic", Range(0, 1)) = 1
		_Smoothness ("Smoothness", Range(0, 1)) = 1
		[NoScaleOffset] _EmissionMap ("Emission Map (UV2)", 2D) = "black" {}
		[HDR] _EmissionColor ("EmissionColor", Vector) = (0,0,0,0)
		_ReflectionProbeBakingEmissionMultiplier ("ReflectionProbeBakingEmissionMultiplier", Float) = 1
		[ToggleNoKeywords] _ActivateCounter ("Activate Counter", Float) = 0
		[IntRange] _CounterMaxNumber ("Counter Max Number", Range(0, 9999999)) = 9999999
		_CounterSpeed ("Counter Speed", Range(0, 1)) = 1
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