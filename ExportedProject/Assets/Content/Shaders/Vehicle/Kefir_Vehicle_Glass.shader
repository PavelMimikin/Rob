Shader "Kefir/Kefir_Vehicle_Glass" {
	Properties {
		[ToggleNoKeywords] _IsUnderwater ("Underwater?", Float) = 0
		[NoScaleOffset] _BaseMap ("DustMask", 2D) = "white" {}
		[NoScaleOffset] _NoisesMap ("Dust(R) Scuffs(G) Soaking(B) Noise", 2D) = "white" {}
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
		_DustGradientMin ("Dust Gradient Min", Range(0, 1)) = 0
		_DustGradientMax ("Dust Gradient Max", Range(0, 1)) = 1
		_DustHeight ("DustHeight", Range(0, 1)) = 0
		_DustHeightOffset ("DustHeightOffset", Float) = 0
		_DustingSpeed ("Dusting Speed", Float) = 1
		[Header(Scuffs)] _ScuffsIntensity ("Scuffs Intensity", Range(-1, 1)) = 1
		_ScuffsBlend ("Scuffs Blend", Range(0, 1)) = 0
		_ScuffsTilingOffset ("Scuffs Tiling(XY) Offset(ZW)", Vector) = (10,10,0,0)
		[Header(Soaking)] _WaterMapTiling ("WaterMap Tilling", Float) = 1
		_WetSharpness ("WetSharpness", Range(0, 1)) = 0.5
		_NoiseSharpness ("NoiseSharpness", Float) = 1
		_WaterPower ("WaterPower", Range(0, 1)) = 0.6
		[NoScaleOffset] _WetMap ("WetMap", 3D) = "white" {}
		_GroupBoundsCenterOS ("GroupBoundsCenterOS", Vector) = (0,0,0,0)
		_GroupBoundsSize ("GroupBoundsSize", Vector) = (0,0,0,0)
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