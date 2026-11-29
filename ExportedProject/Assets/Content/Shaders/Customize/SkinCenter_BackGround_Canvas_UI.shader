Shader "Shader Graphs/SkinCenter_BackGround_Canvas_UI" {
	Properties {
		_OverlayOpacity ("OverlayOpacity", Float) = 1
		_OverlaySpeed ("OverlaySpeed", Float) = 0
		[NoScaleOffset] _OverlayTex ("OverlayTex", 2D) = "white" {}
		[NoScaleOffset] _MainTex ("MainTex", 2D) = "white" {}
		_BaseTint ("BaseTint", Vector) = (1,1,1,0)
		_DynTintLeft ("DynTintLeft", Vector) = (1,0.514151,0.514151,0)
		_DynTintRight ("DynTintRight", Vector) = (0.5137255,0.8331212,1,0)
		_DynTintSpeed ("DynTintSpeed", Float) = 1
		[ToggleUI] _DynTint ("DynTint", Float) = 1
		_DynTintMinOpacity ("DynTintMinOpacity", Float) = 0.5
		[HideInInspector] White ("Color", Vector) = (1,1,1,1)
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
			float4 _MainTex_ST;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
				float2 uv : TEXCOORD0;
			};

			struct Vertex_Stage_Output
			{
				float2 uv : TEXCOORD0;
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.uv = (input.uv.xy * _MainTex_ST.xy) + _MainTex_ST.zw;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			struct Fragment_Stage_Input
			{
				float2 uv : TEXCOORD0;
			};

			float4 frag(Fragment_Stage_Input input) : SV_TARGET
			{
				return _MainTex.Sample(sampler_MainTex, input.uv.xy);
			}

			ENDHLSL
		}
	}
	Fallback "Hidden/Shader Graph/FallbackError"
	//CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
}