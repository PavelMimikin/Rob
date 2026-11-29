Shader "Kefir/Kefir_Character_Hair_Opaque" {
	Properties {
		[Header(Color 1)] _HairColorR ("Hair Base Color (R)", Vector) = (1,1,1,1)
		_HairSecondColorR ("Hair Base Second Color (R)", Vector) = (1,1,1,1)
		_HairColorB ("Hair Specular Color 1 (R)", Vector) = (0.294,0.294,0.294,0.294)
		_HairSecondColorB ("Hair Specular Color 2 (R)", Vector) = (0.294,0.294,0.294,0.294)
		[Header(Color 2)] _HairColorG ("Hair Base Color (G)", Vector) = (1,1,1,1)
		_HairSecondColorG ("Hair Base Second Color (G)", Vector) = (1,1,1,1)
		_HairColorA ("Hair Specular Color 1 (G)", Vector) = (0.294,0.294,0.294,0.294)
		_HairSecondColorA ("Hair Specular Color 2 (G)", Vector) = (0.294,0.294,0.294,0.294)
		[Space()] [ToggleNoKeywords] _BaseMapAsSecondMask ("Basemap as Second Mask", Range(0, 1)) = 0
		[Space()] _FinalColorMultiplier ("Final Color Multiplier", Range(0, 1)) = 1
		_HairAlpha ("Hair Alpha", Range(0, 1)) = 1
		[Space()] _MelaninLoss ("Melanin Loss Intensity", Range(0, 1)) = 0
		_MelaninStep ("Melanin Loss Step", Range(0, 1)) = 0
		[ToggleNoKeywords] _MelaninProgressByStep ("Malanin Progress by Step", Range(0, 1)) = 1
		[ToggleNoKeywords] _MelaninGradientByUV ("Malanin Gradient by UV", Range(0, 1)) = 1
		[ToggleNoKeywords] _HairPaintOption ("Hair Paint mask from Vertex Color", Range(0, 1)) = 1
		[Space()] [Header(Textures)] _SpecularShiftMap ("Specular Shift Map", 2D) = "gray" {}
		_SpecularShiftMapTile ("Specular Shift Map Tiling", Float) = 1
		_SpecularShiftFactor ("Shift Map Factor", Range(0, 1)) = 1
		[NoScaleOffset] _BaseMap ("Base Map", 2D) = "white" {}
		[NoScaleOffset] _MaskMap ("(RGB) Melanin SA Map (A) Hair Map", 2D) = "white" {}
		[NoScaleOffset] _BumpMap ("Normal Map", 2D) = "bump" {}
		[NoScaleOffset] _FlowMap ("Flow Map", 2D) = "black" {}
		[ToggleNoKeywords] _UseZInFlowMap ("Use Z in FlowMap", Range(0, 1)) = 1
		[ToggleNoKeywords] _UseFlowMap ("Use Flow Map", Range(0, 1)) = 0
		[Space()] [Header(SSS)] _ScatterColor ("SSS Color", Vector) = (0.992,0.808,0.518,1)
		_RimLightPower ("RimLight Power", Float) = 11
		_RimLightScale ("RimLight Scale", Float) = 5
		_RimLightIntensity ("RimLigth Intensity", Float) = 1
		_LightWrap ("Light Wrap", Range(0, 1)) = 0.5
		[Header(Anisotropy)] _AdditionalLightSpecularBoost ("AdditionalLight SpecularBoost", Range(0, 10)) = 1
		_AnisotropicBrightness ("Anisotropic Brightness", Range(0, 10)) = 1
		_AnisotropicPrimaryShift ("First Highlight Shift", Range(-2, 2)) = 0.5
		_AnisotropicSecondaryShift ("Second Highlight Shift", Range(-2, 2)) = -0.5
		_AnisotropicPrimarySmoothnessMultiply ("First Hightlight Smoothness Multiply", Range(0, 1)) = 1
		_AnisotropicSecondarySmoothnessMultiply ("Second Hightlight Smoothness Multiply", Range(0, 1)) = 1
		[Header(Edge Fresnel Effect)] [ToggleNoKeywords] _UseEdgeFresnel ("Use Edge Fresnel", Range(0, 1)) = 1
		_EdgeFresnelPower ("Edge Fresnel Power", Range(0.1, 10)) = 2
		_EdgeFresnelIntensity ("Edge Fresnel Intensity", Range(0, 2)) = 0.4
		[Header(Reflection Probes)] _ReflectionProbeIntensity ("Reflection Probe Intensity", Range(0, 2)) = 1
		_ReflectionProbeFresnel ("Reflection Probe Fresnel", Range(0, 1)) = 1
		[Header(PBR Constrains)] [ToggleNoKeywords] _IgnoreVertexColorBSmoothness ("Ignore Vertex Color B for Smoothness", Range(0, 1)) = 0
		[Header(Alpha Clipping)] _Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
		_CutoffShadow ("Alpha Clip Threshold Shadow Pass", Range(0, 1)) = 0.5
		_ShadowPassDither ("ShadowPass Dither", Range(0, 1)) = 1
		_CutoffDepthNormals ("Alpha Clip Threshold DepthNormals Pass", Range(0, 1)) = 0.8
		[Header(Dithering)] [ToggleNoKeywords] _IsCharacterDithering ("Is Character Dithering", Float) = 0
		_DitherAlpha ("Dither Alpha", Range(0, 1)) = 1
		[HideInInspector] _HeightLimitPositionWS ("Height Limit Position", Vector) = (0,0,0,0)
		[HideInInspector] _HeightLimitNormalWS ("Height Limit Normal", Vector) = (0,0,0,0)
		[HideInInspector] _HeightLimitEvaluate ("Height Limit Evaluate", Float) = 0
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