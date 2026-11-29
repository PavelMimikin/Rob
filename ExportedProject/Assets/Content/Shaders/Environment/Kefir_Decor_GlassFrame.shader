Shader "Kefir/Kefir_Decor_GlassFrame" {
	Properties {
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_Color ("Color", Vector) = (1,1,1,1)
		_Metallic ("Metallic", Float) = 1
		_Smoothness ("Smoothness", Float) = 1
		_BumpMapStrength ("NormalStr", Float) = 1
		_FrameBox ("Frame Box", Vector) = (1,1,0,0)
		_FrameMask ("Frame Mask", 2D) = "white" {}
		_FrameSize ("Frame Size", Float) = 0
		_FrameBorders ("SDF Frame Borders", Float) = 0
		_FrameOffset ("SDF Frame Offset", Float) = 0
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