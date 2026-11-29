Shader "Kefir/Kefir_Settlement_Road" {
	Properties {
		[Header(BaseMap (UV1))] _Base_Color_A ("Base Color (A)", Vector) = (1,1,1,0)
		_BaseColor ("Base Color (B)", Vector) = (1,1,1,1)
		[NoScaleOffset] _BaseMap ("Base Map", 2D) = "white" {}
		[NoScaleOffset] [Normal] _BumpMap ("Normal Map", 2D) = "bump" {}
		[NoScaleOffset] _MaskMap ("Metal(R) Smooth(G) AO(B)", 2D) = "black" {}
		[Header(Layers (UV0))] [KeywordEnum(None, One, Two, Three, Four)] _LAYERS ("Layers", Float) = 0
		[NoScaleOffset] _SplatMap ("SplatMap", 2D) = "white" {}
		[NoScaleOffset] _SplatMapNoiseMap ("NoiseMap", 2D) = "white" {}
		_SplatMapNoisePower ("Noise Power", Vector) = (1,1,1,1)
		_SpaltMapNoiseTiling ("Noise Tiling", Float) = 1
		[Header(LayerR (UV2))] _LayerRScale ("LayerRScale", Float) = 1
		_LayerRColor ("LayerRColor", Vector) = (1,1,1,1)
		[NoScaleOffset] _LayerRBaseMap ("LayerRBaseMap", 2D) = "white" {}
		[NoScaleOffset] [Normal] _LayerRBumpMap ("LayerRBumpMap", 2D) = "bump" {}
		[NoScaleOffset] _LayerRMaskMap ("LayerRMaskMap", 2D) = "black" {}
		[Header(LayerG (UV3))] _LayerGScale ("LayerGScale", Float) = 1
		_LayerGColor ("LayerGColor", Vector) = (1,1,1,1)
		[NoScaleOffset] _LayerGBaseMap ("LayerGBaseMap", 2D) = "white" {}
		[NoScaleOffset] [Normal] _LayerGBumpMap ("LayerGBumpMap", 2D) = "bump" {}
		[NoScaleOffset] _LayerGMaskMap ("LayerGMaskMap", 2D) = "black" {}
		[Header(LayerB (UV4))] _LayerBScale ("LayerBScale", Float) = 1
		_LayerBColor ("LayerBColor", Vector) = (1,1,1,1)
		[NoScaleOffset] _LayerBBaseMap ("LayerBBaseMap", 2D) = "white" {}
		[NoScaleOffset] [Normal] _LayerBBumpMap ("LayerBBumpMap", 2D) = "bump" {}
		[NoScaleOffset] _LayerBMaskMap ("LayerBMaskMap", 2D) = "black" {}
		[Header(LayerA (UV5))] _LayerAScale ("LayerAScale", Float) = 1
		_LayerAColor ("LayerAColor", Vector) = (1,1,1,1)
		[NoScaleOffset] _LayerABaseMap ("LayerABaseMap", 2D) = "white" {}
		[NoScaleOffset] [Normal] _LayerABumpMap ("LayerABumpMap", 2D) = "bump" {}
		[NoScaleOffset] _LayerAMaskMap ("LayerAMaskMap", 2D) = "black" {}
		[Header(Alpha Clipping)] _Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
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