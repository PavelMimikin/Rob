Shader "Shader Graphs/Kefir_VFX_Layered" {
	Properties {
		[Toggle(_ISUSINGBAKEDGL)] _ISUSINGBAKEDGL ("IsUsingBakedGL", Float) = 0
		[Toggle(_SOFTPARTICLES)] _SOFTPARTICLES ("SoftParticles", Float) = 0
		_SoftParticlesThreshold ("SoftParticlesThreshold", Float) = 0.5
		[ToggleUI] _UseTime ("UseTime", Float) = 0
		[ToggleUI] _UseRGBtoAlpha ("UseRGBtoAlpha", Float) = 0
		[HDR] _Color ("Color", Vector) = (1,1,1,1)
		_IntensityAlpha ("IntensityAlpha", Float) = 1
		_PolarOffset ("PolarOffset", Vector) = (0.5,0.5,0,0)
		[Toggle(_FRESNEL)] _FRESNEL ("Fresnel", Float) = 0
		_Fresnel_Power ("Fresnel Power", Float) = 1
		[IntRange] _Fresnel_Invert ("Fresnel Invert", Range(0, 1)) = 0
		[Toggle(_USEFLIPBOOK)] _USEFLIPBOOK ("UseFlipbook", Float) = 0
		_FlipbookSize ("FlipbookSize", Vector) = (0,0,0,0)
		_FlipbookSpeed ("FlipbookSpeed", Float) = 0
		_FlipbookTile ("FlipbookTile", Float) = 0
		[ToggleUI] _Use_Polar_for_Main ("Use Polar for Main", Float) = 0
		_BaseMap ("BaseMap", 2D) = "white" {}
		_BaseMap_Color_Offset ("BaseMap Color Offset", Float) = 0
		_BaseMap_Direction ("BaseMap Direction", Vector) = (0,0,0,0)
		[ToggleUI] _Use_Polar_for_Mask ("Use Polar for Mask", Float) = 0
		_MaskMap ("MaskMap", 2D) = "white" {}
		_MaskMap_Color_Offset ("MaskMap Color Offset", Float) = 0
		_MaskMap_Direction ("MaskMap Direction", Vector) = (0,0,0,0)
		[ToggleUI] _UseDissolve ("UseDissolve", Float) = 0
		[ToggleUI] _Use_Polar_for_Disolve ("Use Polar for Disolve", Float) = 0
		[IntRange] _UseMaskForDissolve ("UseMaskForDissolve", Range(0, 1)) = 0
		_MultToSubstract ("MultToSubstract", Range(0, 1)) = 0
		_DissolveMap ("DissolveMap", 2D) = "white" {}
		_DissolveSoftness ("DissolveSoftness", Float) = 0.1
		_DissolveThreshold ("DissolveThreshold", Float) = 0.5
		_DissolveMap_Direction ("DissolveMap Direction", Vector) = (0,0,0,0)
		[Toggle(_USEDISTORTION_1)] _USEDISTORTION_1 ("UseDistortion", Float) = 0
		[ToggleUI] _Use_Polar_for_Distortion ("Use Polar for Distortion", Float) = 0
		_DistortionMap ("DistortionMap", 2D) = "black" {}
		_DistortionMap_Direction ("DistortionMap Direction", Vector) = (0,0,0,0)
		_Distortion_Power_Base_Mask ("Distortion Power Base Mask", Vector) = (0,0,0,0)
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