Shader "Shader Graphs/Kefir_Settlement_Blend" {
	Properties {
		_BaseColor ("BaseColor", Vector) = (1,1,1,1)
		[NoScaleOffset] _BaseMap ("Base Map", 2D) = "white" {}
		[NoScaleOffset] [Normal] _BumpMap ("Normal Map", 2D) = "bump" {}
		[NoScaleOffset] _MaskMap ("MSA", 2D) = "white" {}
		_HeightOffset ("HeightOffset", Range(-1, 1)) = 0
		_Layer1BaseColor ("Layer1BaseColor", Vector) = (1,1,1,1)
		[NoScaleOffset] _Layer1BaseMap ("Layer1BaseMap", 2D) = "white" {}
		[NoScaleOffset] [Normal] _Layer1BumpMap ("Layer1NormalMap", 2D) = "bump" {}
		[NoScaleOffset] _Layer1MaskMap ("Layer1MSA", 2D) = "white" {}
		_Layer1Metallic ("Layer1Metallic", Range(0, 1)) = 1
		_Layer1Smoothness ("Layer1Smoothness", Range(0, 1)) = 1
		_Layer1HeightOffset ("Layer1HeightOffset", Range(-1, 1)) = 0
		[NoScaleOffset] _BlendNoise ("BlendNoise", 2D) = "white" {}
		_BlendNoiseScale ("BlendNoiseScale", Range(0, 5)) = 1
		_BlendNoiseSmoothEdge1 ("BlendNoiseSmoothEdge1", Range(0, 1)) = 0
		_BlendNoiseSmoothEdge2 ("BlendNoiseSmoothEdge2", Range(0, 1)) = 1
		_BlendPower ("BlendPower", Range(0, 1)) = 0
		_BlendType ("BlendType", Range(0, 1)) = 0
		[NoScaleOffset] _AlphaNoise ("AlphaNoise", 2D) = "white" {}
		_AlphaNoiseScale ("AlphaNoiseScale", Range(0, 5)) = 1
		_AlphaNoiseSmoothEdge1 ("AlphaNoiseSmoothEdge1", Range(0, 1)) = 0
		_AlphaNoiseSmoothEdge2 ("AlphaNoiseSmoothEdge2", Range(0, 1)) = 1
		_AlphaPower ("AlphaPower", Range(0, 1)) = 0
		_AlphaBlendType ("AlphaBlendType", Range(0, 1)) = 0
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] _OverrideReflectionProbeEnabled ("_OverrideReflectionProbeEnabled", Float) = 0
		[HideInInspector] [NoScaleOffset] _OverrideReflectionProbe ("_OverrideReflectionProbe", Cube) = "" {}
		[HideInInspector] _OverrideReflectionProbe_HDR ("_OverrideReflectionProbe_HDR", Vector) = (0,0,0,0)
		[HideInInspector] _OverrideReflectionProbePositionWS ("_OverrideReflectionProbePositionWS", Vector) = (0,0,0,0)
		[HideInInspector] _OverrideReflectionProbeRotation ("_OverrideReflectionProbeRotation", Vector) = (0,0,0,1)
		[HideInInspector] _OverrideReflectionProbeBoxMin ("_OverrideReflectionProbeBoxMin", Vector) = (0,0,0,0)
		[HideInInspector] _OverrideReflectionProbeBoxMax ("_OverrideReflectionProbeBoxMax", Vector) = (0,0,0,0)
		[HideInInspector] _UseExplicitQueues ("_UseExplicitQueues", Float) = 0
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