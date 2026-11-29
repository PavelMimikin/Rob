Shader "Shader Graphs/Kefir_Realm_GlobalMap_Fog" {
	Properties {
		[NoScaleOffset] _Shape ("Shape", 2D) = "white" {}
		[NoScaleOffset] _Noise_01 ("Noise 01", 2D) = "white" {}
		_Noise_01_Scale ("Noise 01 Scale", Vector) = (1,1,0,0)
		_Noise_01_Offset ("Noise 01 Offset", Vector) = (0,0,0,0)
		_Noise_01_Speed ("Noise 01 Speed", Float) = 0
		[NoScaleOffset] _Noise_02 ("Noise 02", 2D) = "white" {}
		_Noise_02_Scale ("Noise 02 Scale", Vector) = (1,1,0,0)
		_Noise_02_Offset ("Noise 02 Offset", Vector) = (0,0,0,0)
		_Noise_02_Speed ("Noise 02 Speed", Float) = 0
		_Tint_Color ("Tint Color", Vector) = (1,1,1,0)
		_Depth_Fade ("Depth Fade", Range(0, 1)) = 0
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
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