Shader "Kefir/Kefir_VFX_ParticleDecal" {
	Properties {
		[Header(Maps)] [NoScaleOffset] _BumpMap ("Packed Map (RG Normal, B Dissolve, A Alpha)", 2D) = "white" {}
		[Header(Color)] [HDR] _BaseColor ("Base Color", Vector) = (1,1,1,1)
		_ColorIntensity ("Color Intensity", Float) = 1
		_AlphaPower ("Alpha Power", Float) = 1
		[Header(NormalShading)] _NormalLightingInfluence ("Normal Lighting Influence", Float) = 1
		_NormalMapStrength ("Normal Map Strength", Float) = 1
		_ShadingMin ("Shading Min", Float) = 0
		_ShadingMax ("Shading Max", Float) = 1
		[Header(SceneLighting)] _SceneLightingInfluence ("Scene Lighting Influence", Range(0, 1)) = 1
		_MainLightWeight ("Main Light Weight", Range(0, 2)) = 1
		_AmbientWeight ("Ambient Weight", Range(0, 2)) = 1
		_MainLightInShadow ("Main Light In Shadow", Float) = 0.2
		[Header(SceneShadows)] [Toggle(_USINGSCENESHADOWS)] _USINGSCENESHADOWS ("Using Scene Shadows", Float) = 1
		_AlphaPowerInShadows ("Alpha Power In Shadows", Float) = 1
		[Header(SoftParticles)] [Toggle(_USESOFTPARTICLE)] _USESOFTPARTICLE ("Use Soft Particles", Float) = 1
		[Toggle] _InvertSoftParticles ("Invert Soft Particles", Float) = 0
		_SoftParticleFactor ("Soft Particle Factor", Float) = 1
		[Header(Dissolve)] _DissolveSoftness ("Dissolve Softness", Range(0.001, 1)) = 1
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
}