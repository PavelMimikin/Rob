Shader "Shader Graphs/Kefir_VFX_FakeVolumetricLight_02" {
	Properties {
		[HDR] _LightColor ("LightColor", Vector) = (4.433468,4.02479,1.986696,1)
		_FresnelPower ("FresnelPower", Float) = 0
		_FresnelVertexMult ("FresnelVertexMult", Float) = 0
		_FresnelByRPower ("FresnelByRPower", Float) = 1
		_Alpha ("Alpha", Float) = 0
		_AlphaVertexPower ("AlphaVertexPower", Float) = 1
		_AdditinalAlphaByAngle ("AdditinalAlphaByAngle", Float) = 0
		_CameraFadeDistance ("CameraFadeDistance", Float) = 1.74
		_DepthFade ("DepthFade", Float) = 3.1
		[Toggle(_DUST)] _DUST ("Dust", Float) = 0
		[NoScaleOffset] _DustNoise ("DustNoise", 2D) = "white" {}
		[HDR] _DustColor ("DustColor", Vector) = (166.9273,126.8972,0,1)
		_DustMinMaxSize ("DustMinMaxSize", Vector) = (0.778,0.9,0,0)
		_DustTiling ("DustTiling", Float) = 0
		_DustSpeed ("DustSpeed", Vector) = (0,0,0,0)
		_DustDistanceSizeMinMax ("DustDistanceSizeMinMax", Vector) = (0,0,0,0)
		_RayMaskFoDustClamp ("RayMaskFoDustClamp", Vector) = (0,1,0,0)
		[Toggle(_NOISE)] _NOISE ("Noise", Float) = 0
		[NoScaleOffset] _Noise3D ("Noise3D", 3D) = "white" {}
		_NoiseSpeed ("NoiseSpeed", Vector) = (0,0,0,0)
		_NoisePower ("NoisePower", Float) = 0
		_NoiseTiling ("NoiseTiling", Vector) = (0,0,0,0)
		_NoiseSmoothstep ("NoiseSmoothstep", Vector) = (0,0,0,0)
		_Rays_Texture ("Rays Texture", 2D) = "white" {}
		_Rays_Texture_Scale ("Rays Texture Scale", Vector) = (1,1,0,0)
		_Rays_Texture_Speed ("Rays Texture Speed", Vector) = (0,0,0,0)
		_RaysPower ("RaysPower", Float) = 0
		_RaysAdd ("RaysAdd", Float) = 0
		[Toggle(_SUNSTAR)] _SUNSTAR ("SunStar", Float) = 0
		_SunsStarStartAngel ("SunsStarStartAngel", Float) = 80
		_SunStarPower ("SunStarPower", Float) = 10
		_DustSunStarPower ("DustSunStarPower", Float) = 200
		_SunStarAlphaVC_G_remap ("SunStarAlphaVC_G_remap", Vector) = (0,1,0,0)
		[HideInInspector] _CastShadows ("_CastShadows", Float) = 0
		[HideInInspector] _Surface ("_Surface", Float) = 1
		[HideInInspector] _Blend ("_Blend", Float) = 2
		[HideInInspector] _AlphaClip ("_AlphaClip", Float) = 0
		[HideInInspector] _SrcBlend ("_SrcBlend", Float) = 1
		[HideInInspector] _DstBlend ("_DstBlend", Float) = 0
		[HideInInspector] _SrcBlendAlpha ("_SrcBlendAlpha", Float) = 1
		[HideInInspector] _DstBlendAlpha ("_DstBlendAlpha", Float) = 0
		[ToggleUI] [HideInInspector] _ZWrite ("_ZWrite", Float) = 0
		[HideInInspector] _ZWriteControl ("_ZWriteControl", Float) = 0
		[HideInInspector] _ZTest ("_ZTest", Float) = 4
		[HideInInspector] _Cull ("_Cull", Float) = 0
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