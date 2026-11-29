Shader "Shader Graphs/Kefir_VFX_SmokeSphere" {
	Properties {
		[NoScaleOffset] _NoiseTexture ("NoiseTexture", 2D) = "white" {}
		_NoiseTiling ("NoiseTiling", Vector) = (1,1,0,0)
		_NoiseSpeed ("NoiseSpeed", Vector) = (0.03,0.02,0,0)
		_NoiseBlend ("NoiseBlend", Float) = 0.5
		_NoiseColor ("NoiseColor", Vector) = (0.9254902,0.972549,1,0)
		_SmokeColor ("SmokeColor", Vector) = (0.7098039,0.7333333,0.7529412,1)
		_FresnelAlphaPower ("FresnelAlpha", Float) = 0.75
		_FresnelAlphaMin ("FresnelAlphaMin", Float) = 0.25
		_FresnelAlphaMax ("FresnelAlphaMax", Float) = 0.65
		_DepthFade ("DepthFade", Float) = 1
		_DissolveTiling ("DissolveTiling", Vector) = (1.3,1.3,0,0)
		[NoScaleOffset] _UVDistortionTexture ("UVDistortionTexture", 2D) = "white" {}
		_UVDistortionTiling ("UVDistortionTiling", Vector) = (4,4,0,0)
		_UVDistortionSpeed ("UVDistortionSpeed", Vector) = (-0.2,0.2,0,0)
		_UVDistortionIntensity ("UVDistortionIntensity", Float) = 0
		_InnerFresnelAlpha ("InnerFresnelAlpha", Float) = 0
		[NoScaleOffset] _WobblingTexture ("WobblingTexture", 2D) = "white" {}
		_WobblingTiling ("WobblingTiling", Vector) = (0.25,0.25,0,0)
		_WobblingIntensity ("WobblingIntensity", Float) = 0.8
		_WobblingSpeed ("WobblingSpeed", Vector) = (0.02,-0.03,0,0)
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