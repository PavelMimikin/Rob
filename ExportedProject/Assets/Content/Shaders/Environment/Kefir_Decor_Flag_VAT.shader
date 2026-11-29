Shader "Kefir/Kefir_Decor_Flag_VAT" {
	Properties {
		[NoScaleOffset] _BaseMap ("Base Color Map", 2D) = "white" {}
		[NoScaleOffset] _VATPos ("VAT Position", 2D) = "white" {}
		[NoScaleOffset] _VATNormals ("VAT Normals", 2D) = "white" {}
		_TextureWidth ("Texture Width", Float) = 0
		_AnimationSpeed ("Animation Speed", Float) = 1
		_Metallic ("Metallic", Range(0, 1)) = 0
		_Smoothness ("Smoothness", Range(0, 1)) = 0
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