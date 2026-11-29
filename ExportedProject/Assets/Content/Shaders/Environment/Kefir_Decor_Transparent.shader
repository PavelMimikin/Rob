Shader "Kefir/Kefir_Decor_Transparent" {
	Properties {
		[Header(Base Settings)] _Metallic ("Base Metallic", Range(0, 1)) = 1
		_Occlusion ("Occlusion", Range(0, 1)) = 1
		_Color ("Base Color (RGB), Alpha Multiplier (A)", Vector) = (1,1,1,1)
		_OpacityColor ("Opacity Color", Vector) = (1,1,1,1)
		_BaseMap ("Base Map (RGB), Opacity Mask (A)", 2D) = "white" {}
		[Header(Fresnel Settings)] _FresnelPower ("Fresnel Power", Range(0.01, 5)) = 2
		_FresnelBrightnessIntensity ("Fresnel Brightness Intensity", Range(1, 5)) = 2
		_FresnelAlphaIntensity ("Fresnel Alpha Intensity", Range(1, 5)) = 2
		_FresnelSmoothnessIntensity ("Fresnel Smoothness Intensity", Range(1, 5)) = 1
		_FresnelDirtMaskReduction ("Fresnel Dirt Mask Reduction", Range(0, 1)) = 0.5
		[Header(Normal Settings)] _BumpMap ("Normal Map", 2D) = "bump" {}
		_NormalStrength ("Normal Strength", Range(0, 3)) = 1
		[Header(Smoothness Settings)] _SmoothnessMap ("Smoothness Map", 2D) = "white" {}
		_SmoothnessMapIntensity ("Smoothness Map Intensity", Range(0, 3)) = 1
		[Header(Dirt Settings)] _DirtTex ("Dirt Texture", 2D) = "black" {}
		_DirtIntensity ("Dirt Mask Intensity", Range(0, 3)) = 1
		_GradientTex ("Gradient Map (uv1)", 2D) = "black" {}
		_GradientIntensity ("Gradient Mask Intensity", Range(0, 3)) = 1
		_DirtColor ("Dirt Color", Vector) = (1,1,1,1)
		_DirtRoughnessIntensity ("Dirt Roughness Intensity", Range(0, 2)) = 1
		_DirtMetallic ("Dirt Metallic", Range(0, 1)) = 0.5
		[Header(Override Reflection Probes)] [HideInInspector] _OverrideReflectionProbeEnabled ("Override Reflection Probe Enabled", Float) = 0
		[HideInInspector] [NoScaleOffset] _OverrideReflectionProbe ("Override Reflection Probe", Cube) = "" {}
		[HideInInspector] _OverrideReflectionProbePositionWS ("Override Reflection Probe PositionWS, w - is this probe using box projection?", Vector) = (0,0,0,0)
		[HideInInspector] _OverrideReflectionProbeRotation ("Override Reflection Probe Rotation", Vector) = (0,0,0,1)
		[HideInInspector] _OverrideReflectionProbeBoxMin ("Override Reflection Probe Box Min, w - intensity", Vector) = (0,0,0,0)
		[HideInInspector] _OverrideReflectionProbeBoxMax ("Override Reflection Probe Box Max, w - blendDistance", Vector) = (0,0,0,0)
		[HideInInspector] _LightProbesBufferId ("LightProbesBufferId", Float) = 0
		[HideInInspector] _LightProbesBufferUsed ("LightProbesBufferUsed", Float) = 0
		[Header(Debug)] [Toggle(_DEBUG_BACK_FACE)] _DebugBackFace ("Debug Back Face", Float) = 0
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