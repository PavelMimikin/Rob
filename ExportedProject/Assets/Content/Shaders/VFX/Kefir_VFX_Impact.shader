Shader "Kefir/Kefir_VFX_Impact" {
	Properties {
		[Header(BlendMode)] [Enum(UnityEngine.Rendering.BlendMode)] _SourceBlend ("Source Blend", Float) = 5
		[Enum(UnityEngine.Rendering.BlendMode)] _DestBlend ("Destination Blend", Float) = 10
		[Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 0
		[Enum(Off, 0, On, 1)] _ZWrite ("ZWrite", Float) = 0
		[Header(Texture)] [NoScaleOffset] _MainTex ("Main Texture", 2D) = "white" {}
		[HDR] _Color ("Color", Vector) = (0,0,0,0)
		[Toggle] _MultiplyBaseMap ("Multiply Base Map", Float) = 1
		[Toggle] _AlphaOnlyMode ("Texture 4 Alphas Only Mode", Float) = 0
		_AlphaMult ("Alpha Mult", Float) = 1
		[Header(Dissolve)] _DissolveSoftness ("Dissolve Softness", Float) = 1
		[Header(Fresnel)] [Toggle(_USEFRESNELALPHA)] _USEFRESNELALPHA ("Use Fresnel Alpha", Float) = 0
		_FresnelAlphaMin ("Fresnel Alpha Min", Float) = 0.25
		_FresnelAlphaMax ("Fresnel Alpha Max", Float) = 0.65
		_FresnelAlphaPower ("Fresnel Alpha", Float) = 0.75
		[Header(FakeLight)] _LightColor ("Light Color", Vector) = (1,1,1,0)
		_LightIntensity ("Light Intensity", Float) = 0
		_HeightMin ("Height Min", Float) = 0
		_HeightMax ("Height Max", Float) = 1
		[Header(SceneLighting)] _SceneLightingInfluence ("Scene Lighting Influence", Range(0, 1)) = 1
		_MainLightWeight ("Main Light Weight", Range(0, 2)) = 1
		_AmbientWeight ("Ambient Weight", Range(0, 2)) = 1
		_MainLightInShadow ("Main Light In Shadow", Float) = 0.2
		[Header(SceneShadows)] [Toggle(_USINGSCENESHADOWS)] _USINGSCENESHADOWS ("Using Scene Shadows", Float) = 0
		[Toggle(_SHADOWS_PER_VERTEX)] _SHADOWS_PER_VERTEX ("Scene Shadows Per Vertex", Float) = 0
		_CascadeIndex ("Shadow Cascade Index", Float) = 1
		_AlphaPowerInShadows ("Alpha Power In Shadows", Float) = 1
		[Header(SoftParticles)] [Toggle(_USESOFTPARTICLE)] _USESOFTPARTICLE ("Use Soft Particle Factor?", Float) = 1
		_SoftParticleFactor ("Soft Particle Factor", Float) = 1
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