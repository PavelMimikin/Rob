Shader "Hidden/Kronnect/SSR_URP" {
	Properties {
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_BumpScale ("Normal Strength", Float) = 1
		_SmoothnessMap ("Smoothness Map", 2D) = "white" {}
		_OcclusionMap ("Occlusion", 2D) = "white" {}
		_OcclusionStrength ("Strength", Range(0, 1)) = 1
		_Color ("", Vector) = (1,1,1,1)
		_NoiseTex ("", any) = "" {}
		_SSRSettings ("", Vector) = (1,1,1,1)
		_SSRSettings2 ("", Vector) = (1,1,1,1)
		_StencilValue ("Stencil Value", Float) = 0
		_StencilCompareFunction ("Stencil Compare Function", Float) = 8
		_SSRMetallicWorkflow ("SSR Metallic WorkFlow", Float) = 0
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
}