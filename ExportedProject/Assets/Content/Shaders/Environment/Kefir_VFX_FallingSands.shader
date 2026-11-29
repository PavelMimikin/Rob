Shader "Shader Graphs/Kefir_VFX_FallingSands" {
	Properties {
		[NoScaleOffset] _Mask ("Mask", 2D) = "white" {}
		[NoScaleOffset] _Noise_A ("Noise A", 2D) = "white" {}
		[NoScaleOffset] _Noise_B ("Noise B", 2D) = "white" {}
		[NoScaleOffset] _Gradient ("Gradient", 2D) = "white" {}
		_Tiling_A ("Tiling A", Vector) = (1,1,0,0)
		_Tiling_B ("Tiling B", Vector) = (0.5,0.5,0,0)
		_Tiling_Gradient ("Tiling Gradient", Vector) = (1,1,0,0)
		_Alpha ("Alpha", Float) = 3
		_Scale ("Scale", Float) = 1
		_Direction ("Direction", Vector) = (0.5,0,0,0)
		_Color ("Color", Vector) = (1,1,1,1)
		_Rotation ("Rotation", Float) = 0
		[Toggle(_HASDISSOLVE)] _HASDISSOLVE ("HasDissolve", Float) = 0
		[Toggle(_ISUSINGBAKEDGL)] _ISUSINGBAKEDGL ("IsUsingBakedGL", Float) = 1
		[NoScaleOffset] _Dissolve_Mask ("Dissolve Mask", 2D) = "white" {}
		_Dissolve_Tiling ("Dissolve Tiling", Vector) = (1,1,0,0)
		_Dissolve_Direction ("Dissolve Direction", Vector) = (1,0,0,0)
		_Dissolve_Rotation ("Dissolve Rotation", Float) = 0
		[HideInInspector] _CastShadows ("_CastShadows", Float) = 0
		[HideInInspector] _Surface ("_Surface", Float) = 1
		[HideInInspector] _Blend ("_Blend", Float) = 0
		[HideInInspector] _AlphaClip ("_AlphaClip", Float) = 0
		[HideInInspector] _SrcBlend ("_SrcBlend", Float) = 1
		[HideInInspector] _DstBlend ("_DstBlend", Float) = 0
		[HideInInspector] _SrcBlendAlpha ("_SrcBlendAlpha", Float) = 1
		[HideInInspector] _DstBlendAlpha ("_DstBlendAlpha", Float) = 0
		[ToggleUI] [HideInInspector] _ZWrite ("_ZWrite", Float) = 0
		[HideInInspector] _ZWriteControl ("_ZWriteControl", Float) = 0
		[HideInInspector] _ZTest ("_ZTest", Float) = 4
		[HideInInspector] _Cull ("_Cull", Float) = 2
		[HideInInspector] _AlphaToMask ("_AlphaToMask", Float) = 0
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