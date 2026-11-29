Shader "Shader Graphs/Kefir_VFX_Particle_VFX" {
	Properties {
		[NoScaleOffset] Texture2D_F593E37E ("MainTex", 2D) = "white" {}
		_Color ("Color", Vector) = (0,0,0,0)
		[ToggleUI] Boolean_BB495B7B ("Use SoftParticleFactor?", Float) = 1
		[Toggle(_USEFRESNELALPHA)] _USEFRESNELALPHA ("UseFresnelAlpha", Float) = 0
		_FresnelAlphaMin ("FresnelAlphaMin", Float) = 0.25
		_FresnelAlphaMax ("FresnelAlphaMax", Float) = 0.65
		_FresnelAlphaPower ("FresnelAlpha", Float) = 0.75
		_LightColor ("LightColor", Vector) = (0.5882353,0.6352941,0.6588235,0)
		_LightIntensity ("LightIntensity", Float) = 0.07
		_HeightMin ("HeightMin", Float) = 0.16
		_HeightMax ("HeightMax", Float) = 1.35
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType"="Opaque" }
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

			float4 _Color;

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return _Color; // RGBA
			}

			ENDHLSL
		}
	}
	Fallback "Hidden/Shader Graph/FallbackError"
	//CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
}