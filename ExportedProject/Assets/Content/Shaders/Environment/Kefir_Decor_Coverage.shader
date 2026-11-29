Shader "Shader Graphs/Kefir_Decor_Coverage" {
	Properties {
		_Base_Color_A ("Base Color (A)", Vector) = (1,1,1,0)
		_BaseColor ("Base Color (B)", Vector) = (1,1,1,1)
		[NoScaleOffset] _BaseMap ("Base Map (UV0)", 2D) = "white" {}
		[NoScaleOffset] [Normal] _BumpMap ("Normal Map (UV0)", 2D) = "bump" {}
		[NoScaleOffset] _MaskMap ("Metal(R) Smooth(G) Paint(B,A) (UV0)", 2D) = "black" {}
		[KeywordEnum(None, One, Two, Three, Four)] _COVERAGEBRUSHLAYERS ("CoverageBrushLayers", Float) = 0
		[NoScaleOffset] _CoverageTextureNoiseMap ("CoverageTextureNoiseMap", 2D) = "white" {}
		_CoverageTextureNoisePower ("CoverageTextureNoisePower", Vector) = (1,1,1,1)
		_CoverageTextureNoiseTiling ("CoverageTextureNoiseTiling", Float) = 1
		_LayerRScale ("LayerRScale", Float) = 1
		_LayerRColor ("LayerRColor", Vector) = (1,1,1,1)
		[NoScaleOffset] _LayerRBaseMap ("LayerRBaseMap", 2D) = "white" {}
		[NoScaleOffset] [Normal] _LayerRNormalMap ("LayerRNormalMap", 2D) = "bump" {}
		[NoScaleOffset] _LayerRMetalSmoothnessMap ("LayerRMetalSmoothnessMap", 2D) = "black" {}
		_LayerGScale ("LayerGScale", Float) = 1
		_LayerGColor ("LayerGColor", Vector) = (1,1,1,1)
		[NoScaleOffset] _LayerGBaseMap ("LayerGBaseMap", 2D) = "white" {}
		[NoScaleOffset] [Normal] _LayerGNormalMap ("LayerGNormalMap", 2D) = "bump" {}
		[NoScaleOffset] _LayerGMetalSmoothnessMap ("LayerGMetalSmoothnessMap", 2D) = "black" {}
		_LayerBScale ("LayerBScale", Float) = 1
		_LayerBColor ("LayerBColor", Vector) = (1,1,1,1)
		[NoScaleOffset] _LayerBBaseMap ("LayerBBaseMap", 2D) = "white" {}
		[NoScaleOffset] [Normal] _LayerBNormalMap ("LayerBNormalMap", 2D) = "bump" {}
		[NoScaleOffset] _LayerBMetalSmoothnessMap ("LayerBMetalSmoothnessMap", 2D) = "black" {}
		_LayerAScale ("LayerAScale", Float) = 1
		_LayerAColor ("LayerAColor", Vector) = (1,1,1,1)
		[NoScaleOffset] _LayerABaseMap ("LayerABaseMap", 2D) = "white" {}
		[NoScaleOffset] [Normal] _LayerANormalMap ("LayerANormalMap", 2D) = "bump" {}
		[NoScaleOffset] _LayerAMetalSmoothnessMap ("LayerAMetalSmoothnessMap", 2D) = "black" {}
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] _UseExplicitQueues ("_UseExplicitQueues", Float) = 1
		[HideInInspector] _ExplicitDefaultQueue ("_ExplicitDefaultQueue", Float) = 1970
		[HideInInspector] _ExplicitAlphaTestQueue ("_ExplicitAlphaTestQueue", Float) = 2435
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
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
	Fallback "Hidden/Shader Graph/FallbackError"
	//CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
}