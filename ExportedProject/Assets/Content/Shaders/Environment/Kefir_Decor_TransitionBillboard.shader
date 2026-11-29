Shader "Shader Graphs/Kefir_Decor_TransitionBillboard" {
	Properties {
		[NoScaleOffset] _Texture ("Texture", 2D) = "white" {}
		_Texture_Atlas_Columns ("Texture Atlas Columns", Float) = 2
		_Texture_Atlas_Rows ("Texture Atlas Rows", Float) = 2
		_Using_Row ("Using Row", Float) = 0
		_StayTime ("StayTime", Float) = 2
		_TransitionTime ("TransitionTime", Float) = 1
		_Transition_Smooth ("Transition Smooth", Float) = 1
		[NoScaleOffset] _Pattern ("Pattern", 2D) = "white" {}
		_PatterTilling ("PatterTilling", Vector) = (40,40,0,0)
		_PatternAlpha ("PatternAlpha", Float) = 2
		_PatternBlendOpacity ("PatternBlendOpacity", Float) = 0.5
		[HDR] _Emission_Color ("Emission Color", Vector) = (1.148698,1.148698,1.148698,0)
		_Emmision_Power ("Emmision Power", Float) = 1
		[NoScaleOffset] _Transition_Texture ("Transition Texture", 2D) = "white" {}
		_Transtion_Texture_Columns ("Transtion Texture Columns", Float) = 3
		_Transtion_Texture_Rows ("Transtion Texture Rows", Float) = 2
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] _UseExplicitQueues ("_UseExplicitQueues", Float) = 1
		[HideInInspector] _ExplicitDefaultQueue ("_ExplicitDefaultQueue", Float) = 1961
		[HideInInspector] _ExplicitAlphaTestQueue ("_ExplicitAlphaTestQueue", Float) = 2431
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