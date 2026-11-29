Shader "Kefir/Kefir_City_Road" {
	Properties {
		[NoScaleOffset] _BaseMap ("Base Map", 2D) = "white" {}
		[NoScaleOffset] _BumpMap ("Normal", 2D) = "white" {}
		[NoScaleOffset] _LayersMask ("Layers Mask", 2D) = "white" {}
		[NoScaleOffset] _Layer1BaseMap ("Layer 1 Base Map", 2D) = "white" {}
		[NoScaleOffset] _Layer1BumpMap ("Layer 1 Normal", 2D) = "white" {}
		_Layer1MaskTiling ("Layer 1 Mask Tiling", Vector) = (0.02,0.02,0,0)
		_Layer1MaskAlpha ("Layer 1 Mask Alpha", Float) = 1
		[NoScaleOffset] _Layer2BaseMap ("Layer 2 Base Map", 2D) = "white" {}
		[NoScaleOffset] _Layer2BumpMap ("Layer 2 Normal", 2D) = "white" {}
		_Layer2MaskTiling ("Layer 2 Mask Tiling", Vector) = (0.02,0.02,0,0)
		_Layer2MaskAlpha ("Layer 2 Mask Alpha", Float) = 1
		_SpecularMultiplier ("Specular Multiplier", Range(0, 1)) = 1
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