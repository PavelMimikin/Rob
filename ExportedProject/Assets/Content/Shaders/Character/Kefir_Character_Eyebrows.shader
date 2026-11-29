Shader "Kefir/Kefir_Character_Eyebrows" {
	Properties {
		[Header(Color)] _HairColorR ("Hair Base Color", Vector) = (1,1,1,1)
		_HairSecondColorR ("Hair Base Second Color", Vector) = (1,1,1,1)
		[ToggleNoKeywords] _DisableBlackClamp ("Disable black clamp", Range(0, 1)) = 1
		[Space()] [ToggleNoKeywords] _BaseMapAsSecondMask ("Basemap as Second Mask", Range(0, 1)) = 0
		_FinalColorMultiplier ("Final Color Multiplier", Range(0, 1)) = 1
		_HairAlpha ("Hair Alpha", Range(0, 1)) = 1
		[Space()] [Header(Textures)] [NoScaleOffset] _BaseMap ("Base Map", 2D) = "white" {}
		[NoScaleOffset] _MaskMap ("MSA Map", 2D) = "white" {}
		[NoScaleOffset] _BumpMap ("Normal Map", 2D) = "bump" {}
		[Header(Alpha Clipping)] _Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.01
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