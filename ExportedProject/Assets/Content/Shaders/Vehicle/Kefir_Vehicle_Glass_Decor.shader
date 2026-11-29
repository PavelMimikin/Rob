Shader "Kefir/Kefir_Vehicle_Glass_Decor" {
	Properties {
		[NoScaleOffset] _BaseMap ("Dust(R) Cracks(G) Mask", 2D) = "white" {}
		[NoScaleOffset] _NoisesMap ("Dust(R) Scuffs(G) Noise", 2D) = "white" {}
		[Header(Color)] _FrontGlassColor ("Front Glass Color", Vector) = (0,0,0,0)
		_BackGlassColor ("Back Glass Color", Vector) = (0,0,0,0)
		_FrontLightsGlassColor ("Front Lights Glass Color", Vector) = (0,0,0,0)
		_BackLightsGlassColor ("Back Lights Glass Color", Vector) = (0,0,0,0)
		_GlassSmoothness ("GlassSmoothness", Range(0, 1)) = 0
		_GlassMetalic ("GlassMetalic", Range(0, 1)) = 0
		[ToggleNoKeywords] _FramesUsingCustomColor ("Frames Using Custom Color", Float) = 0
		_FramesColor ("Frames Color", Vector) = (0,0,0,0)
		[Header(Dust)] _DustColor ("DustColor", Vector) = (0.6509434,0.45256,0.2118637,0)
		[NoScaleOffset] [Normal] _DustNormal ("DustNormal", 2D) = "bump" {}
		_DustTilingOffset ("Dust Tiling(XY) Offset(ZW)", Vector) = (1,1,0,0)
		_DustMax ("DustMax", Range(0, 1)) = 0.7
		_DustHeight ("DustHeight", Range(0, 1)) = 0
		[Header(Cracks)] _CracksColor ("Cracks Color", Vector) = (1,1,1,1)
		_CracksIntensity ("Cracks Intensity", Float) = 1
		[Header(Scuffs)] _ScuffsIntensity ("Scuffs Intensity", Range(-1, 1)) = 1
		_ScuffsBlend ("Scuffs Blend", Range(0, 1)) = 0
		_ScuffsTilingOffset ("Scuffs Tiling(XY) Offset(ZW)", Vector) = (10,10,0,0)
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