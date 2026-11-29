Shader "Shader Graphs/Kefir_VFX_SmokeSphereOuter" {
	Properties {
		[NoScaleOffset] _NoiseTexture ("NoiseTexture", 2D) = "white" {}
		_NoiseTiling ("NoiseTiling", Vector) = (1,1,0,0)
		_NoiseColor ("NoiseColor", Vector) = (0.764151,0.764151,0.764151,0)
		_NoiseSpeed ("NoiseSpeed", Vector) = (0.02,0.01,0,0)
		_NoiseIntensity ("NoiseIntensity", Float) = 0.43
		_NoiseCutStepMin ("NoiseCustStepMin", Float) = 0.1
		_NoiseCutStepMax ("NoiseCutStepMax", Float) = 0.35
		_FresnelAlphaPower ("FresnelAlphaPower", Float) = 1
		_FresnelSmoothstep ("FresnelSmoothstep", Float) = 1.02
		_DepthFade ("DepthFade", Float) = 1
		[NoScaleOffset] _WobblingTexture ("WobblingTexture", 2D) = "white" {}
		_WobblingTiling ("WobblingTiling", Vector) = (0.25,0.25,0,0)
		_WobblingSpeed ("WobblingSpeed", Vector) = (0.02,-0.03,0,0)
		_WobblingIntensity ("WobblingIntensity", Float) = 0.8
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