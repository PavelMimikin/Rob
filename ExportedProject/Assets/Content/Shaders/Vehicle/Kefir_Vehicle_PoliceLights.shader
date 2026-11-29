Shader "Shader Graphs/Kefir_Vehicle_PoliceLights" {
	Properties {
		_Color01 ("Color01", Vector) = (0,0,0,0)
		_Color02 ("Color02", Vector) = (0,0,0,0)
		_Speed_Internal ("Speed Internal", Float) = 1
		_Speed_External ("Speed External", Float) = 1
		_Freq_External ("Freq External", Float) = 1
		_Intencity ("Intencity", Float) = 70
		_EnableLight ("EnableLight", Float) = 0
		_StartFlashLightTime ("StartFlashLightTime", Float) = 0
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] _UseExplicitQueues ("_UseExplicitQueues", Float) = 1
		[HideInInspector] _ExplicitDefaultQueue ("_ExplicitDefaultQueue", Float) = 1942
		[HideInInspector] _ExplicitAlphaTestQueue ("_ExplicitAlphaTestQueue", Float) = 2425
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