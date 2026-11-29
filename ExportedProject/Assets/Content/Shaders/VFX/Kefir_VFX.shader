Shader "Kefir/Kefir_VFX" {
	Properties {
		[NoScaleOffset] _MainTex ("Main Texture", 2D) = "white" {}
		_Color ("Color", Vector) = (0,0,0,0)
		[Toggle(_USESOFTPARTICLE)] _USESOFTPARTICLE ("Use Soft Particle Factor?", Float) = 1
		[Toggle(_USEFRESNELALPHA)] _USEFRESNELALPHA ("Use Fresnel Alpha", Float) = 0
		_FresnelAlphaMin ("Fresnel Alpha Min", Float) = 0.25
		_FresnelAlphaMax ("Fresnel Alpha Max", Float) = 0.65
		_FresnelAlphaPower ("Fresnel Alpha", Float) = 0.75
		[Toggle(_USINGSCENESHADOWS)] _USINGSCENESHADOWS ("Using Scene Shadows", Float) = 0
		[Toggle(_SHADOWS_PER_VERTEX)] _SHADOWS_PER_VERTEX ("Scene Shadows Per Vertex", Float) = 0
		_AlphaPowerInShadows ("Alpha Power In Shadows", Float) = 1
		_LightColor ("Light Color", Vector) = (0.5882353,0.6352941,0.6588235,0)
		_LightIntensity ("Light Intensity", Float) = 0.07
		_HeightMin ("Height Min", Float) = 0.16
		_HeightMax ("Height Max", Float) = 1.35
		[Header(FlowMap Distortion)] [Toggle(_FLOW_DISTORTION)] _FlowDistiortion ("Flow Distortion Enabled", Float) = 0
		[NoScaleOffset] _FlowMap ("FlowMap", 2D) = "white" {}
		_FlowSpeed ("Flow Speed", Float) = 0
		_FlowPower ("Flow Power", Range(0, 0.5)) = 0
		[Header(Blend Mode)] [Enum(UnityEngine.Rendering.BlendMode)] _SourceBlend ("Source Blend", Float) = 5
		[Enum(UnityEngine.Rendering.BlendMode)] _DestBlend ("Destination Blend", Float) = 10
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
			float4 _Color;

			struct Fragment_Stage_Input
			{
				float2 uv : TEXCOORD0;
			};

			float4 frag(Fragment_Stage_Input input) : SV_TARGET
			{
				return _MainTex.Sample(sampler_MainTex, input.uv.xy) * _Color;
			}

			ENDHLSL
		}
	}
}