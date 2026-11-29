Shader "Kefir/Kefir_Decor_Seafront" {
	Properties {
		[NoScaleOffset] _BaseMap ("BaseMap (RGB) Smoothness (A)", 2D) = "white" {}
		[NoScaleOffset] _BumpMap ("Normal", 2D) = "white" {}
		[NoScaleOffset] _BaseMapLayer1 ("Base Map Layer 1", 2D) = "white" {}
		_NoiseAndLeaksMask ("Noise(R) Leaks(G) Mask", 2D) = "white" {}
		_LeaksColor ("Leaks Color", Vector) = (1,1,1,1)
		_LayersBlend ("Layers Blend", Range(0, 1)) = 0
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