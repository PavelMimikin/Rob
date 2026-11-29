Shader "Kefir/Kefir_Decor_SkyscraperSurface" {
	Properties {
		[Header(General)] _Rows ("Rows", Float) = 2
		_Columns ("Columns", Float) = 2
		_NormalRandomness ("Normal Randomness", Range(0.01, 0.99)) = 0.1
		_RandomSeed ("Random Seed", Float) = 10000
		_FrameThicknessX ("Frame Thickness X", Range(0, 100)) = 7
		_FrameThicknessY ("Frame Thickness Y", Range(0, 100)) = 7
		[Header(Normal Map)] [NoScaleOffset] _BumpMap ("Normal Map", 2D) = "bump" {}
		_BumpMapX ("Normal Scale X", Range(0, 5)) = 1
		_BumpMapY ("Normal Scale Y", Range(0, 5)) = 1
		[Header(Frame)] _FrameBaseColor ("Frame Base Color", Vector) = (0,0,0,1)
		_FrameMetallic ("Frame Metallic", Range(0, 1)) = 0
		_FrameSmoothness ("Frame Smothness", Range(0, 1)) = 0
		[Header(Glass)] _GlassBaseColor ("Glass Base Color", Vector) = (1,1,1,1)
		_GlassMetallic ("Glass Metallic", Range(0, 1)) = 0
		_GlassSmoothness ("Glass Smothness", Range(0, 1)) = 1
		[Header(Override Reflection Probes)] [HideInInspector] _OverrideReflectionProbeEnabled ("Override Reflection Probe Enabled", Float) = 0
		[HideInInspector] [NoScaleOffset] _OverrideReflectionProbe ("Override Reflection Probe", Cube) = "" {}
		[HideInInspector] _OverrideReflectionProbePositionWS ("Override Reflection Probe PositionWS, w - is this probe using box projection?", Vector) = (0,0,0,0)
		[HideInInspector] _OverrideReflectionProbeRotation ("Override Reflection Probe Rotation", Vector) = (0,0,0,1)
		[HideInInspector] _OverrideReflectionProbeBoxMin ("Override Reflection Probe Box Min, w - intensity", Vector) = (0,0,0,0)
		[HideInInspector] _OverrideReflectionProbeBoxMax ("Override Reflection Probe Box Max, w - blendDistance", Vector) = (0,0,0,0)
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