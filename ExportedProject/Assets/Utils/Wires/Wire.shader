Shader "Kefir/Wire/Lit - Simple Wind" {
	Properties {
		_BaseMap ("Albedo", 2D) = "white" {}
		_BaseColor ("Color", Vector) = (1,1,1,1)
		_Smoothness ("Smoothness", Range(0, 1)) = 0.25
		_Metallic ("Metallic", Range(0, 1)) = 0
		_Radius ("Wire Radius", Float) = 0.1
		[Header(Wind Animation Settings)] _WindStrengthMultiplier ("Wind Strength Multiplier", Range(0, 1)) = 1
		_BaseOscillationParallel ("Base Oscillation Parallel", Range(0, 1)) = 0.3
		_BaseOscillationPerpendicular ("Base Oscillation Perpendicular", Range(0, 1)) = 1
		_HarmonicsAmplitudeParallel ("Harmonics Amplitude Parallel", Range(0, 1)) = 0.1
		_HarmonicsAmplitudePerpendicular ("Harmonics Amplitude Perpendicular", Range(0, 1)) = 0.3
		_BaseSwayAmplitudeMultiplier ("Base Sway Amplitude Multiplier", Range(0, 1)) = 1
		_SwayRandomMax ("Sway Random Max", Range(0, 5)) = 1
		_HarmonicsSpeed ("Base sway(x), Big harmonics (y), Middle harmonics (z), Small harmonics (w)", Vector) = (5,12,13,15)
		[HideInInspector] _WindStrengthCurve ("Wind Strength Curve", Float) = 0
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