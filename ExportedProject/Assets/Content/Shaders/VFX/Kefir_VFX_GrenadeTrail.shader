Shader "Shader Graphs/Kefir_VFX_GrenadeTrail" {
	Properties {
		[NoScaleOffset] _NoiseMovementMap ("NoiseMovementMap", 2D) = "white" {}
		_MovementPower ("MovementPower", Float) = 0.0027
		_MovementSpeed ("MovementSpeed", Float) = 0.1
		[NoScaleOffset] _SmokeTexture ("SmokeTexture", 2D) = "white" {}
		_NoiseTiling ("NoiseTiling", Vector) = (0.12,0.12,0,0)
		_SmokeScrollSpeed ("SmokeScrollSpeed", Float) = 0.2
		_SmokeColor ("SmokeColor", Vector) = (0.7607843,0.7333333,0.7058824,0.4039216)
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