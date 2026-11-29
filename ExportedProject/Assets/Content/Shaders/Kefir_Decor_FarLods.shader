Shader "Kefir/Kefir_Decor_FarLods" {
	Properties {
		[Header(Textures)] [NoScaleOffset] _BaseMap ("Albedo(RGB) Alpha(A-3bit) AO(A-5bit)", 2D) = "white" {}
		[NoScaleOffset] _MetallicSmoothnessNormal ("Metallic(R) Smoothness(G) Normal(BA)", 2D) = "black" {}
		[Header(Alpha Clipping)] [ToggleNoKeywords] _AlphaClipping ("Alpha Clipping", Float) = 0
		_Cutoff ("Alpha Clip Threshold", Range(0, 1)) = 0.5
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