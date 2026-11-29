Shader "Kefir/Kefir_Character_BSSDF_TattooAnimation" {
	Properties {
		[Header(MatCap)] [NoScaleOffset] _MatCapMap ("MatCap Map(RGB)", 2D) = "black" {}
		_MatCapMapStrength ("MatCap Strength", Range(0.5, 5)) = 4
		_MatCapMapPower ("MatCap Power", Float) = 2
		_MatCapMapSkinSmoothnessMultiplier ("MatCap Skin Smoothness Multiplier", Float) = 1
		_MatCapMapClothSmoothnessMultiplier ("MatCap Cloth Smoothness Multiplier", Float) = 1
		[Header(Colors)] _SkinColor ("Skin Color", Vector) = (1,1,1,1)
		_MakeupColor0 ("Makeup Color 0 (R)", Vector) = (1,1,1,1)
		_MakeupColor1 ("Makeup Color 1 (G)", Vector) = (1,1,1,1)
		_MakeupColor2 ("Makeup Color 2 (B)", Vector) = (1,1,1,1)
		[Header(Textures)] [NoScaleOffset] _BaseMap ("Base Map", 2D) = "white" {}
		[NoScaleOffset] _MaskMap ("Mask Map (M, S, AO, Skin)", 2D) = "white" {}
		[NoScaleOffset] _BumpMap ("Normal Map", 2D) = "bump" {}
		[NoScaleOffset] _MakeupMap ("Makeup Map", 2D) = "black" {}
		[NoScaleOffset] _DetailMap ("Detail Map", 2D) = "black" {}
		[NoScaleOffset] _DetailNormalMap ("Detail Normal Map", 2D) = "bump" {}
		[Header(Tatoo)] [NoScaleOffset] _TattooBaseMap ("Tatoo Base Map", 2D) = "black" {}
		_TattooCurrentSegment ("Tatoo Current Segment", Float) = 0
		[Space()] [Header(Tattoo Animation)] _TattooAnimation ("Tattoo Animation", Range(0, 1)) = 0
		_TattooEdgeWidth ("Tattoo Egde Width", Range(0, 1)) = 0.1
		_TattooBaseMapMipMapsBiasOffset ("Tattoo BaseMap MipMaps Bias Offset", Range(-2, 0)) = -1
		[Header(Tattoo Subsegments)] [NoScaleOffset] _TattooSubsegmentMask ("Subsegment Mask (R:Gradient G:Order B:Sketch)", 2D) = "black" {}
		[IntRange] _SegmentCount ("Tattoo Subsegment Count", Range(1, 16)) = 8
		_TattooMarkColor ("Tattoo Sketch Color", Vector) = (0.3,0.1,0.5,1)
		[NoScaleOffset] _TattooTransitionMap ("Tattoo Transition Noise", 2D) = "gray" {}
		_DissolveScale ("Dissolve Scale", Float) = 1
		[NoScaleOffset] _TattooEdgeMap ("Tattoo Edge Map", 2D) = "white" {}
		_EdgeSmooth ("Edge Smooth (XY: Edge, ZW: Wet Ink)", Vector) = (0,1,0,1)
		_EdgeTile ("Edge Tile", Float) = 1
		_EdgeLineThickness ("Edge Line Thickness", Range(0, 1)) = 0.02
		_EdgeLineColor ("Edge Line Color", Vector) = (0,0,0,1)
		[Header(Wet Ink)] [NoScaleOffset] _WetInkMap ("Wet Ink Map", 2D) = "white" {}
		_WetInkMapTile ("Wet Ink Map Tile", Float) = 1
		_WetInkOffset ("Wet Ink Offset", Range(0, 2)) = 0.05
		_WetInkWidth ("Wet Ink Width", Range(0, 10)) = 0.1
		_WetInkSmoothness ("Wet Ink Smoothness", Range(0, 1)) = 0.95
		[Header(Sweat)] _SweatIntensity ("Sweat Intensity", Range(0, 1)) = 0
		[Header(Static Sweat)] [NoScaleOffset] _SweatStaticMap ("Static Sweat Map (RG:Normal B:Coverage A:Wetness)", 2D) = "black" {}
		_SweatStaticIntensity ("Static Sweat Intensity", Range(0, 1)) = 1
		_SweatStaticWetnessInfluence ("Static Sweat Wetness Influence", Range(0, 1)) = 1
		_SweatStaticSmoothness ("Static Sweat Smoothness", Range(0, 1)) = 0.94
		_SweatStaticDarkening ("Static Sweat Darkening", Range(0, 1)) = 0.06
		_SweatStaticTiling ("Static Sweat Tiling", Range(0.1, 20)) = 4
		_SweatStaticSecondTiling ("Static Sweat Second Tiling", Float) = 8
		_SweatStaticSecondIntensity ("Static Sweat Second Intensity", Range(0, 1)) = 0.3
		_SweatStaticNormalStrength ("Static Sweat Normal Strength", Range(0, 2)) = 0.65
		_SweatStaticSpecularAA ("Static Sweat Specular AA", Range(0, 2)) = 0.5
		[Header(Sweat Film)] _SweatFilmIntensity ("Sweat Film Intensity", Range(0, 1)) = 0.18
		_SweatFilmSmoothness ("Sweat Film Smoothness", Range(0, 1)) = 0.82
		_SweatFilmTiling ("Sweat Film Tiling", Float) = 1
		[Header(Animated Sweat Appearance)] _SweatAnimIntensity ("Animated Sweat Intensity", Range(0, 1)) = 1
		_SweatNormalStrength ("Animated Sweat Normal Strength", Range(0, 2)) = 0.65
		_SweatHeadSmoothness ("Animated Drop Smoothness", Range(0, 1)) = 0.94
		_SweatTailSmoothness ("Tail and Drying Trail Smoothness", Range(0, 1)) = 0.78
		_SweatTailWidth ("Attached Tail Width", Range(0.05, 1)) = 0.2
		_SweatDropHeight ("Animated Drop Height (mm)", Range(0, 1)) = 0.25
		_SweatAnimSpecularAA ("Animated Sweat Specular AA", Range(0, 2)) = 0.5
		[Header(SSS)] [NoScaleOffset] _SSSMap ("SSS Map (need to be sRGB on)", 2D) = "black" {}
		_LightWrap ("Light Wrap", Range(0, 1)) = 0.13
		_SSSColor ("SSS Color", Vector) = (0.88,0.77,0.72,1)
		_SSSColorIntensity ("SSS Color Intensity", Float) = 3.2
		_BackLitPower ("Backlit power", Float) = 1
		[Header(Dirt)] _DirtBaseColor ("Dirt Base Color", Vector) = (1,1,1,1)
		_DirtAmount ("Dirt Amount", Range(0, 1)) = 0
		_DirtBaseHeight ("Dirt Base Heigth", Float) = 1.8
		[NoScaleOffset] _DirtBaseMap ("Dirt Base Map", 2D) = "white" {}
		[Header(Water)] _WaterDarkening ("Water Darkening", Range(0, 1)) = 0.2
		_WaterAmount ("Water Amount", Range(0, 1)) = 0
		_WaterBaseHeight ("Water Base Heigth", Float) = 1.8
		[NoScaleOffset] _WaterNoiseMap ("Water Noise Map", 2D) = "white" {}
		_WaterNoiseMinLevel ("Water Noise Min Level", Range(0, 1)) = 0
		_WaterNoiseMidPointLevel ("Water Noise Mid Point Level", Range(0, 5)) = 0.5
		_WaterNoiseMaxLevel ("Water Noise Max Level", Range(0, 5)) = 1
		_WaterGradientPower ("Water Gradient Power", Range(0, 5)) = 1
		_WaterGradientMultiplier ("Water Gradient Multiplier", Range(0, 5)) = 1
		[Header(Dithering)] [ToggleNoKeywords] _IsCharacterDithering ("Is Character Dithering", Float) = 0
		_DitherAlpha ("Dither Alpha", Range(0, 1)) = 1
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