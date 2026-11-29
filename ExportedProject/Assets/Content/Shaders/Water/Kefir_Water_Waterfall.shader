Shader "Shader Graphs/Kefir_Water_Waterfall" {
	Properties {
		_Distortion_Strength ("Distortion Strength", Float) = 0
		_Water_Tint_Color ("Water Tint Color", Vector) = (0,0,0,0)
		_Flow_Direction ("Flow Direction", Vector) = (0,-1,0,0)
		_Specular_Color ("Specular Color", Vector) = (0.5019608,0.5019608,0.5019608,0)
		_Transparency_Scale ("Transparency Scale", Vector) = (0,0,0,0)
		_Transparency_Speed ("Transparency Speed", Float) = 0
		_Transparency_Flow_Direction ("Transparency Flow Direction", Vector) = (0,0,0,0)
		_Vertex_DIsplace_Strength ("Vertex DIsplace Strength", Range(0, 1)) = 0
		_Vertex_Displace_Scale ("Vertex Displace Scale", Vector) = (0,0,0,0)
		_Vertex_Displace_Speed ("Vertex Displace Speed", Float) = 0
		_Vertex_Displace_Direction ("Vertex Displace Direction", Vector) = (0,0,0,0)
		[NoScaleOffset] [Normal] _Ripples_Normal_Map ("Ripples Normal Map", 2D) = "bump" {}
		_Ripples_Speed ("Ripples Speed", Float) = 0
		_Ripples_Scale ("Ripples Scale", Vector) = (1,1,0,0)
		[NoScaleOffset] _Foam_Map_R_Noise_G_Additional_Foam_B_Transparency ("Foam Map (R - Noise | G - Additional Foam | B - Transparency)", 2D) = "white" {}
		[Toggle(_FOAM_R_TRANSPARENCY)] _FOAM_R_TRANSPARENCY ("Foam R Transparency", Float) = 0
		_Foam_Color ("Foam Color", Vector) = (0,0,0,0)
		_Foam_Speed ("Foam Speed", Float) = 0
		_Foam_Scale ("Foam Scale", Vector) = (1,1,0,0)
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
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