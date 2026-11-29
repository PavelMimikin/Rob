Shader "Kefir/Kefir_Decor_WindAnimated" {
	Properties {
		[Header(Textures)] _BaseColor ("Base Color", Vector) = (1,1,1,1)
		_BaseColorSecondary ("Base Color Secondary", Vector) = (1,1,1,1)
		[NoScaleOffset] _BaseMap ("Base Map", 2D) = "white" {}
		[NoScaleOffset] _BumpMap ("Normal Map", 2D) = "bump" {}
		[NoScaleOffset] _MaskMap ("MS Map | (R) — Metallic, (G) — Smothness, (B) — AO, (A) — Paint", 2D) = "white" {}
		_Metallic ("Metallic", Range(0, 1)) = 1
		_Smoothness ("Smoothneess", Range(0, 1)) = 1
		_AO ("AO", Range(0, 1)) = 1
		[Header(Alpha Clipping)] [ToggleNoKeywords] _StableAlphaClipping ("Stable Alpha Clipping (Bilinear Clamp)", Float) = 0
		[Header(Emission)] [NoScaleOffset] _EmissionMap ("Emission Map", 2D) = "black" {}
		[HDR] _EmissionColor ("Emission Color", Vector) = (0,0,0,1)
		[Header(Bend and Leaf Wind)] _BendingStrength ("Bending Strength", Float) = 0.025
		_LeafBendingLate ("Leaf Bending Late", Float) = -0.2
		_LeafBendDelayWave ("Leaf Bending Delay Wave", Float) = 0.1
		_LeafShakeDelayWave ("Leaf Shake Delay Wave", Float) = 5
		_LeafShakeStrength ("Leaf Shake Strength", Float) = 0.04
		_LeafShakeSpeed ("Lead Shake Speed", Float) = 8
		_Delay ("Delay", Float) = 0
		[Header(Bend Strength by Distance)] _DistanceStrengthStart ("Distance Strength Start", Float) = 1
		_DistanceStrengthEnd ("Distance Strength End", Float) = 5
		_MaxDistanceStrengthFactor ("Max Distance Strength", Float) = 2
		[Header(Recalculate Normals)] [ToggleNoKeywords] _RecalculateNormals ("Recalculate Normals", Range(0, 1)) = 1
		[ToggleNoKeywords] _MirrorBackfacedNormals ("Mirror Backfaced Normals", Range(0, 1)) = 1
		[Header(SSS)] _SSSIntensity ("SSS Intencity", Range(0, 1)) = 1
		[NoScaleOffset] _SSSThickness_Map ("SSS Thickness Map", 2D) = "white" {}
		_SSSDistortion ("SSS Distortion", Range(0, 1)) = 0
		_SSSSaturation ("SSS Saturation", Float) = 1
		_SSSBrightness ("SSS Brightness", Float) = 1
		[HideInInspector] _StencilEnable ("Stencil Enable", Float) = 0
		[Header(Override Reflection Probes)] [HideInInspector] _OverrideReflectionProbeEnabled ("Override Reflection Probe Enabled", Float) = 0
		[HideInInspector] [NoScaleOffset] _OverrideReflectionProbe ("Override Reflection Probe", Cube) = "" {}
		[HideInInspector] _OverrideReflectionProbePositionWS ("Override Reflection Probe PositionWS, w - is this probe using box projection?", Vector) = (0,0,0,0)
		[HideInInspector] _OverrideReflectionProbeRotation ("Override Reflection Probe Rotation", Vector) = (0,0,0,1)
		[HideInInspector] _OverrideReflectionProbeBoxMin ("Override Reflection Probe Box Min, w - intensity", Vector) = (0,0,0,0)
		[HideInInspector] _OverrideReflectionProbeBoxMax ("Override Reflection Probe Box Max, w - blendDistance", Vector) = (0,0,0,0)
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
}