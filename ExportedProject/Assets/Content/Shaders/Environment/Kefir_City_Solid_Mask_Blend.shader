Shader "Shader Graphs/Kefir_City_Solid_Mask_Blend" {
	Properties {
		_BaseColor ("Base Color (B)", Vector) = (1,1,1,1)
		_Base_Color_A ("Base Color (A)", Vector) = (1,1,1,0)
		[NoScaleOffset] _BaseMap ("Base Map (UV0)", 2D) = "white" {}
		_Base_Map_Tiling_Offset ("Base Map Tiling Offset", Vector) = (1,1,0,0)
		[NoScaleOffset] [Normal] _BumpMap ("Normal Map (UV0)", 2D) = "bump" {}
		[NoScaleOffset] _MaskMap ("Metal(R) Smooth(G) Paint(B,A) (UV0)", 2D) = "black" {}
		[Toggle(_IS_BACKFACE_NORMAL_FLIPPED)] _IS_BACKFACE_NORMAL_FLIPPED ("Is Backface Normal Flipped", Float) = 0
		[NoScaleOffset] _Details_Mask ("Details Mask", 2D) = "white" {}
		_Leaks_Color ("Leaks Color", Vector) = (0,0,0,0)
		_Damage_Color_1 ("Damage Color 1", Vector) = (0,0,0,0)
		_Damage_Color_2 ("Damage Color 2", Vector) = (0,0,0,0)
		_Dirt_Color ("Dirt Color", Vector) = (0,0,0,0)
		_DetailMaskSelectedChannel ("DetailMaskSelectedChannel", Vector) = (1,0,0,0)
		_BlendType ("BlendType (0 — Lerp | 1 — Multiply)", Range(0, 1)) = 0
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] _AlphaClip ("_AlphaClip", Float) = 0
		[HideInInspector] _AlphaToMask ("_AlphaToMask", Float) = 0
		[HideInInspector] _UseExplicitQueues ("_UseExplicitQueues", Float) = 1
		[HideInInspector] _ExplicitDefaultQueue ("_ExplicitDefaultQueue", Float) = 1901
		[HideInInspector] _ExplicitAlphaTestQueue ("_ExplicitAlphaTestQueue", Float) = 2411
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