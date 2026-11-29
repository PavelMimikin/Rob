Shader "Kefir/Kefir_Solid" {
	Properties {
		[Header(Alpha Clipping)] _AlphaClip ("Alpha Clip", Float) = 0
		_Cutoff ("Alpha Clip Threshold", Range(0, 1)) = 0.5
		[NoScaleOffset] _BaseMap ("Base Map", 2D) = "white" {}
		_MaskMap ("MSA Map", 2D) = "white" {}
		_Metallic ("Metallic", Range(0, 1)) = 1
		_Smoothness ("Smoothness", Range(0, 1)) = 1
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_BaseTints ("Base Tints Mode", Float) = 0
		_BaseColor ("Base Color", Vector) = (1,1,1,1)
		_BaseColorSecondary ("Base BaseColor Secondary", Vector) = (1,1,1,1)
		_Mode ("Mode", Float) = 0
		_Layer1BaseMap ("Layer1 Base Map", 2D) = "white" {}
		_Layer1MaskMap ("Layer1 MSA Map", 2D) = "white" {}
		_Layer1BumpMap ("Layer1 Normal Map", 2D) = "bump" {}
		_BlendNoise ("BlendNoise", 2D) = "white" {}
		_BlendNoiseScale ("BlendNoiseScale", Range(0, 5)) = 1
		_BlendNoiseSmoothEdge1 ("BlendNoiseSmoothEdge1", Range(0, 1)) = 0
		_BlendNoiseSmoothEdge2 ("BlendNoiseSmoothEdge2", Range(0, 1)) = 1
		_BlendPower ("BlendPower", Range(0, 1)) = 0
		_Layer1Tints ("Layer1 Tints Mode", Float) = 0
		_Layer1BaseColor ("Layer1 Base Color", Vector) = (1,1,1,1)
		_Layer1BaseColorSecondary ("Layer1 Base BaseColor Secondary", Vector) = (1,1,1,1)
		_SupportVertexAColoring ("Support VertexA Coloring", Float) = 0
		[HDR] _VertexAColor ("VertexA Color", Vector) = (0,0,0,0)
		_VertexAMetallic ("VertexA Metallic", Range(0, 1)) = 0
		_VertexASmoothness ("VertexA Smoothness", Range(0, 1)) = 0
		_VertexAAO ("VertexA AO", Range(0, 1)) = 0
		_Layer1Metallic ("Layer1Metallic", Range(0, 1)) = 1
		_Layer1Smoothness ("Layer1Smoothness", Range(0, 1)) = 1
		_Layer1Normal ("Layer1Normal", Range(0, 1)) = 1
		_AllowTints ("Allow Tints", Float) = 0
		_VertexPaintBlendMode ("VertexPaint BlendMode", Float) = 0
		[HDR] _VertexPaintTintColor ("Vertex Paint Tint Color", Vector) = (1,1,1,1)
		_SupportGrunge ("Support Grunge", Float) = 0
		_GrungeMap ("Grunge Map", 2D) = "white" {}
		_GrungeColor ("Grunge Color", Vector) = (1,1,1,1)
		_GrungeSmoothness ("Grunge Smoothness", Range(0, 1)) = 0.5
		_SupportEmission ("Support Emission", Float) = 0
		_EmissionMap ("EmissionMap", 2D) = "white" {}
		[HDR] _EmissionColor ("EmissionColor", Vector) = (0,0,0,0)
		_ReflectionProbeBakingEmissionMultiplier ("ReflectionProbeBakingEmissionMultiplier", Float) = 1
		[HideInInspector] _StencilEnable ("Stencil Enable", Float) = 0
		[Header(Override Reflection Probes)] [HideInInspector] _OverrideReflectionProbeEnabled ("Override Reflection Probe Enabled", Float) = 0
		[HideInInspector] [NoScaleOffset] _OverrideReflectionProbe ("Override Reflection Probe", Cube) = "" {}
		[HideInInspector] _OverrideReflectionProbePositionWS ("Override Reflection Probe PositionWS, w - is this probe using box projection?", Vector) = (0,0,0,0)
		[HideInInspector] _OverrideReflectionProbeRotation ("Override Reflection Probe Rotation", Vector) = (0,0,0,1)
		[HideInInspector] _OverrideReflectionProbeBoxMin ("Override Reflection Probe Box Min, w - intensity", Vector) = (0,0,0,0)
		[HideInInspector] _OverrideReflectionProbeBoxMax ("Override Reflection Probe Box Max, w - blendDistance", Vector) = (0,0,0,0)
		[HideInInspector] _WorldAOTwoSidesBlendEnabled ("WorldAO TwoSides Blend Enabled", Float) = 0
		[HideInInspector] _WorldAOTwoSidesPlaneNormal ("WorldAO TwoSides PlaneNormal", Vector) = (0,0,0,0)
		[HideInInspector] _WorldAOTwoSidesPlanePosition ("WorldAO TwoSides PlanePosition", Vector) = (0,0,0,0)
		[HideInInspector] _WorldAOTwoSidesIntensity ("WorldAO TwoSides Intensity", Float) = 1
		[HideInInspector] _LightProbesBufferId ("LightProbesBufferId", Float) = 0
		[HideInInspector] _LightProbesBufferUsed ("LightProbesBufferUsed", Float) = 0
		[HideInInspector] _LightProbesTwoSidedEnabled ("LightProbesTwoSidedEnabled", Float) = 0
		[HideInInspector] _LightProbesTwoSidedParams0 ("LightProbesTwoSidedParams0", Vector) = (0,0,0,0)
		[HideInInspector] _LightProbesTwoSidedParams1 ("LightProbesTwoSidedParams1", Vector) = (0,0,0,0)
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
	//CustomEditor "Utils.ShaderHelpingTools.ShadersGUI.KefirSolid.KefirSolidGUI"
}