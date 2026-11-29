Shader "Kefir/Kefir_Vehicle_Paint" {
	Properties {
		[Header(Textures)] [NoScaleOffset] _BaseMap ("Base Map", 2D) = "white" {}
		[NoScaleOffset] _BumpMap ("Normal Map", 2D) = "bump" {}
		[NoScaleOffset] _MaskMap ("MAS Map", 2D) = "white" {}
		[NoScaleOffset] _Emission_Map ("Emission Map", 2D) = "white" {}
		[NoScaleOffset] _Interior_Map ("Interior Map", 2D) = "white" {}
		[NoScaleOffset] _NoisesMap ("Dust(R) Scuffs(G) Soaking(B) Map", 2D) = "white" {}
		_InteriorTile ("Interior Tile", Float) = 1
		[NoScaleOffset] _FlakesBumpMap ("Flakes Normal Map", 2D) = "bump" {}
		_FlakesTile ("Flakes Tile", Float) = 100
		_FlakesIntencity ("FlakesIntencity", Range(0, 1)) = 0.015
		_AlphaClipAccuracyError ("Alpha Clip Accuracy Error", Range(0, 0.2)) = 1E-05
		[Header(Print)] [ToggleNoKeywords] _UsingPrint ("Use Print", Float) = 0
		[ToggleNoKeywords] _ApplyPrintWithoutMask ("Apply Print Without Mask", Float) = 0
		[ToggleNoKeywords] _ApplyPrintOnSubcolor ("Dont Paint SubColor Detail", Float) = 0
		[NoScaleOffset] _PrintMap ("Print Map", 2D) = "white" {}
		_PrintOffset ("Print Offset(XY) Tiling(ZW)", Vector) = (0,0,0,0)
		[Header(LightBlock)] _FrontLightColor ("FrontLightColor", Vector) = (0,0,0,0)
		_LampIntencity ("Lamp Intencity", Vector) = (30,0,0,0)
		_PanelLights ("Panel Lights", Float) = 0
		_LightsTint ("Light Tint", Range(0, 2)) = 1
		[Header(Color)] _MainColor ("MainColor", Vector) = (0,0,0,0)
		_SubColor ("SubColor", Vector) = (0,0,0,0)
		[ToggleNoKeywords] _MoldingsFromHull ("Moldings From Hull", Float) = 0
		_HullSmoothness ("Hull Smoothness", Range(0, 1)) = 0.6
		_HullClearCoat ("Hull Clear Coat", Range(0, 1)) = 0
		_HullCoatSmoothness ("Hull Coat Smoothness", Range(0, 1)) = 1
		_HullMetalic ("Hull Metalic", Range(0, 1)) = 0.4
		_DiskColor ("DiskColor", Vector) = (0.7169812,0.7169812,0.7169812,0)
		_DiskSmoothness ("Disk Smoothness", Range(0, 1)) = 0.5
		_DiskMetalic ("Disk Metalic", Range(0, 1)) = 0.5
		[ToggleNoKeywords] _InteriorMode ("Interior from BaseMap", Float) = 0
		_InteriorColor ("Interior Color", Vector) = (1,1,1,0)
		_InteriorMetalic ("Interior Metalic", Range(0, 1)) = 1
		_InteriorSmoothness ("Interior Smoothness", Range(0, 1)) = 1
		[Header(Fresnel)] [ToggleNoKeywords] _UseFresnel ("UseFresnel", Float) = 1
		_FresnelColor ("Fresnel Color", Vector) = (1,1,1,0)
		_FresnelPower ("Fresnel Power", Range(0, 5)) = 1
		[ToggleNoKeywords] _FresnelAdd ("Fresnel Add Operation", Float) = 0
		[ToggleNoKeywords] _FresnelMultiply ("Fresnel Multiply Operation", Float) = 0
		[ToggleNoKeywords] _FresnelReplace ("Fresnel Replace Operation", Float) = 0
		[Header(Dust)] _DustColor ("DustColor", Vector) = (0.6509434,0.45256,0.2118637,0)
		_DustAlpha ("Dust Alpha", Range(0, 1)) = 1
		_DustSmoothnessReduction ("Dust Smoothness Reduction", Range(0, 2)) = 1.65
		_DustPassiveFactor ("Dust Passive Factor", Range(0, 1)) = 0.2
		_DustTilingOffset ("Dust Tiling(XY) Offset(ZW)", Vector) = (1,1,0,0)
		_DustGradientMin ("Dust Gradient Min", Range(0, 1)) = 0
		_DustGradientMax ("Dust Gradient Max", Range(0, 1)) = 1
		_DustStart ("Dust Start", Range(0, 1)) = 0
		_DustHeight ("Dust Height", Range(0, 1)) = 0
		_DustingSpeed ("Dusting Speed", Float) = 1
		[Header(Scuffs)] _ScuffsIntensity ("Scuffs Intensity", Range(-1, 1)) = 1
		_ScuffsBesidesHull ("Scuffs Besides Hull", Range(0, 1)) = 0
		_ScuffsBlend ("Scuffs Blend", Range(0, 1)) = 0
		_ScuffsTilingOffset ("Scuffs Tiling(XY) Offset(ZW)", Vector) = (10,10,0,0)
		_ScuffValueMin ("Scuff Value Min", Range(0, 1)) = 0
		_ScuffValueMax ("Scuff Value Max", Range(0, 1)) = 1
		_ScurffColor ("Scuff Color", Vector) = (0,0,0,0)
		[Header(Antichrome)] _AntichromeColor ("Antichrome Color", Vector) = (1,1,1,1)
		_AntichromeMetalic ("Antichrome Metalic Multiplier", Range(0, 1)) = 1
		_AntichromeSmoothness ("Antichrome Smoothness Multiplier", Range(0, 1)) = 1
		[Header(Soaking)] _WaterMapTiling ("WaterMap Tilling", Float) = 1
		_WetSharpness ("WetSharpness", Range(0, 0.99)) = 0
		_NoiseSharpness ("NoiseSharpness", Float) = 0
		[NoScaleOffset] _WetMap ("WetMap", 3D) = "white" {}
		_GroupBoundsCenterOS ("GroupBoundsCenterOS", Vector) = (0,0,0,0)
		_GroupBoundsSize ("GroupBoundsSize", Vector) = (0,0,0,0)
		_WaterPower ("WaterPower", Float) = 0
		[HideInInspector] _LightProbesBufferId ("LightProbesBufferId", Float) = 0
		[HideInInspector] _LightProbesBufferUsed ("LightProbesBufferUsed", Float) = 0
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