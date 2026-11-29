Shader "Kefir/Kefir_VFX_FlipbookRG" {
	Properties {
		[Header(Base Settings)] [NoScaleOffset] _BaseMap ("Base Map (Part1 (R), Part2 (G))", 2D) = "white" {}
		_BaseColor ("BaseColor", Vector) = (1,1,1,1)
		_InShadowColor ("In Shadow Color", Vector) = (1,1,1,1)
		[Header(Flipbook Settings)] [RangeInt] _FlipbookRowsCount ("Flipbook Rows Count", Float) = 4
		[RangeInt] _FlipbookTilesCount ("Flipbook Tiles Count In One Channel", Float) = 16
		[ToggleNoKeywords] _UseSpeedOrLifetime ("Use Lifetime (Off), Use Speed (On)", Float) = 0
		_Speed ("Speed", Float) = 1
		[Header(Blend Mode)] [Enum(UnityEngine.Rendering.BlendMode)] _SourceBlend ("Source Blend", Float) = 5
		[Enum(UnityEngine.Rendering.BlendMode)] _DestBlend ("Destination Blend", Float) = 10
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