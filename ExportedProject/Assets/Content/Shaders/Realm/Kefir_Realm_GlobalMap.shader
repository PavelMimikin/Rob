Shader "Kefir/Kefir_Realm_GlobalMap" {
	Properties {
		_TintColor ("Tint Color", Vector) = (1,1,1,1)
		[NoScaleOffset] _BaseMap ("Base Color Map", 2D) = "white" {}
		[NoScaleOffset] _BaseMapCity ("Base Color Map City", 2D) = "black" {}
		[NoScaleOffset] _BumpMap ("Normal Map", 2D) = "bump" {}
		_Metallic ("Metallic", Range(0, 1)) = 0
		[Space()] [Header(Water)] _WaterMaskMultiplier ("Water Mask Multiplier", Range(0, 1)) = 1
		[NoScaleOffset] _WaterBumpMap ("Water Normal Map", 2D) = "bump" {}
		_WaterBumpMapStrength ("Water Normal Strength", Range(0, 1)) = 1
		_WaterFarRipplesStrength ("Water Far Ripples Strength", Range(0, 1)) = 0.4
		_WaterRipplesFadeStart ("Water Ripples Fade Start (Pixels)", Float) = 96
		_WaterRipplesFadeEnd ("Water Ripples Fade End (Pixels)", Float) = 32
		_WaterSmoothness ("Water Smoothness", Range(0, 1)) = 0.9
		_WaterFarSmoothness ("Water Far Smoothness", Range(0, 1)) = 0.85
		_WaterSpecularStrength ("Water Specular Strength", Range(0, 1)) = 0.25
		_SampleBumpMapParameters01 ("Sample Normal Parameteres 01 (X — Size | Y — Speed | ZW — Direction)", Vector) = (1,1,1,1)
		_SampleBumpMapParameters02 ("Sample Normal Parameteres 02 (X — Size | Y — Speed | ZW — Direction)", Vector) = (1,1,1,1)
		_SampleBumpMapParameters03 ("Sample Normal Parameteres 03 (X — Size | Y — Speed | ZW — Direction)", Vector) = (1,1,1,1)
		[Space()] [Header(Water Fresnel)] _WaterFresnelPower ("Water Fresnel Power", Float) = 1
		_WaterFresnelColor ("Water Fresnel Color", Vector) = (1,1,1,1)
		_WaterShadowEnlighting ("Water Shadow Enlighting", Range(0, 1)) = 0
		[Space()] [Header(Sky Water Reflection)] [NoScaleOffset] _SkyMap ("Sky Map", Cube) = "black" {}
		_SkyMapIntensity ("Sky Map Intensity", Range(0, 1)) = 0.5
		_SkyMapRotation ("Sky Map Rotation", Range(0, 360)) = 0
		[Space()] [Header(Clouds)] _CloudsShadowIntensity ("Clouds Shadow Intensity", Float) = 1
		_CloudsShadowPower ("Clouds Shadow Power", Float) = 1
		_CloudsShadowColor ("Clouds Shadow Color", Vector) = (0,0,0,0)
		_CloudsMapSize ("Clouds Map Size", Float) = 112
		[Space()] [Header(Fog)] _FogColor ("Fog Color", Vector) = (1,1,1,1)
		[Space()] _FogVerticalIntensity ("Vertical Intencity", Range(0, 1)) = 0.5
		_FogVerticalMaxHeight ("Vertical Max Height", Range(-5, 10)) = 3
		_FogVerticalMinHeight ("Vertical Min Height", Range(-5, 10)) = -1
		_FogVerticalPower ("Vertical Power", Range(0, 10)) = 1
		[Space()] _FogHorizontalIntensity ("Horizontal Intencity", Range(0, 1)) = 0.5
		_FogHorizontalMaxHeight ("Horizontal Max Depth", Range(-5, 10000)) = 3
		_FogHorizontalMinHeight ("Horizontal Min Depth", Range(-5, 10000)) = -1
		_FogHorizontalPower ("Horizontal Power", Range(0, 10)) = 1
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