Shader "Shader Graphs/Kefir_Decor_ArenaZone" {
	Properties {
		_Base_Alpha ("Base Alpha", Float) = 0.5
		_Base_Color ("Base Color", Vector) = (0,0.5188679,0.07498088,0)
		_Intersection_Offset ("Intersection Offset", Float) = 0.8
		_Intersection_Alpha ("Intersection Alpha", Float) = 0.15
		[NoScaleOffset] _Main_Pattern ("Main Pattern", 2D) = "white" {}
		_Main_Pattern_Tiling ("Main Pattern Tiling", Vector) = (1,1,0,0)
		_Main_Patten_Alpha ("Main Patten Alpha", Float) = 0.3
		[NoScaleOffset] _Intersection_Noise ("Intersection Noise", 2D) = "white" {}
		_Intersection_Noise_Tiling ("Intersection Noise Tiling", Vector) = (0,0,0,0)
		_Intersection_Noise_Alpha ("Intersection Noise Alpha", Float) = 0.075
		_Intersection_Noise_Offset ("Intersection Noise Offset", Vector) = (0,0,0,0)
		_Fade_Height ("Fade Height", Float) = 0.5
		_Fade_Sharpness ("Fade Sharpness", Float) = 10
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