Shader "Kefir/Kefir_Vehicle_BlobShadow" {
	Properties {
		[Toggle(_DECOR)] _DecorToggle ("Decor?", Float) = 0
		[NoScaleOffset] _BaseMap ("Shadow Tex", 2D) = "black" {}
		_Color ("Color", Vector) = (0,0,0,1)
		_Width ("Width", Float) = 1
		_Height ("Height", Float) = 1
		_UpperLimit ("Upper Limit", Range(0, 1)) = 0.2
		[Header(Cutout)] _IntensityY ("Intensity Y", Float) = 2
		_SideCut ("Side Cut", Range(-1, 0)) = -0.3
		_BlobCenterOffsetY ("Blob Center Offset Y", Range(0, 1)) = 0.5
		[HideInInspector] _BlobIntensity ("Blob Intensity", Float) = 1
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