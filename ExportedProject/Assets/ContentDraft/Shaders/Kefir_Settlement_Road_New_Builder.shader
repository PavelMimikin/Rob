Shader "Kefir/Kefir_Settlement_Road_New_Builder" {
	Properties {
		[NoScaleOffset] _BlendNoiseMap ("Blend Noise Map", 2D) = "white" {}
		_BlendNoiseScale ("Blend Noise Scale", Float) = 16
		_BlendNoiseContrast ("Blend Noise Contrast", Range(0, 8)) = 0.5
		_BlendNoiseEdge0 ("Blend Noise Edge0", Range(-1, 1)) = 0.5
		_BlendNoiseEdge1 ("Blend Noise Edge1", Range(-1, 1)) = -0.5
		_SplatMapShowMaskChannel ("SplatMap Show Mask Channel", Range(0, 4)) = 0
		[Header(Splat Map (UV2))] [NoScaleOffset] _SplatMap ("SplatMap", 2D) = "white" {}
		[NoScaleOffset] _SplatMapNoiseMap ("NoiseMap", 2D) = "white" {}
		[Header(Layer0 (UV0))] _Layer0Color ("Layer0 Color ", Vector) = (1,1,1,1)
		[NoScaleOffset] _Layer0BaseMap ("Layer0 Base Map", 2D) = "white" {}
		[NoScaleOffset] [Normal] _Layer0BumpMap ("Layer0 Normal Map", 2D) = "bump" {}
		[NoScaleOffset] _Layer0MaskMap ("Layer0 MSA", 2D) = "gray" {}
		[Header(Layer1 (UV0))] _Layer1Color ("Layer1 Color", Vector) = (1,1,1,1)
		[NoScaleOffset] _Layer1BaseMap ("Layer1 BaseMap", 2D) = "white" {}
		[NoScaleOffset] [Normal] _Layer1BumpMap ("Layer1 BumpMap", 2D) = "bump" {}
		[NoScaleOffset] _Layer1MaskMap ("Layer1 MaskMap", 2D) = "gray" {}
		_Layer1SpaltMapNoiseTiling ("Layer 1 Noise scale", Float) = 16
		_Layer1BlendNoiseContrast ("Layer 1 Blend Noise Contrast", Range(0, 8)) = 0.5
		_Layer1SplatSmoothstep0 ("Layer1 Splat Smoothstep0", Range(-1, 1)) = 0
		_Layer1SplatSmoothstep1 ("Layer1 Splat Smoothstep1", Range(-1, 1)) = -0.5
		[Header(Layer2 (UV0))] _Layer2Color ("Layer2Color", Vector) = (1,1,1,1)
		[NoScaleOffset] _Layer2BaseMap ("Layer2 BaseMap", 2D) = "white" {}
		[NoScaleOffset] [Normal] _Layer2BumpMap ("Layer2 BumpMap", 2D) = "bump" {}
		[NoScaleOffset] _Layer2MaskMap ("Layer2 MaskMap", 2D) = "gray" {}
		_Layer2SpaltMapNoiseTiling ("Layer 2 Noise scale", Float) = 16
		_Layer2BlendNoiseContrast ("Layer 2 Blend Noise Contrast", Range(0, 8)) = 0.5
		_Layer2SplatSmoothstep0 ("Layer2 Splat Smoothstep0", Range(-1, 1)) = 0
		_Layer2SplatSmoothstep1 ("Layer2 Splat Smoothstep1", Range(-1, 1)) = -0.5
		[Header(Layer3 (UV0))] _Layer3Color ("Layer3 Color", Vector) = (1,1,1,1)
		[NoScaleOffset] _Layer3BaseMap ("Layer3 BaseMap", 2D) = "white" {}
		[NoScaleOffset] [Normal] _Layer3BumpMap ("Layer3 BumpMap", 2D) = "bump" {}
		[NoScaleOffset] _Layer3MaskMap ("Layer3 MaskMap", 2D) = "gray" {}
		_Layer3SpaltMapNoiseTiling ("Layer 3 Noise scale", Float) = 16
		_Layer3BlendNoiseContrast ("Layer 3 Blend Noise Contrast", Range(0, 8)) = 0.5
		_Layer3SplatSmoothstep0 ("Layer3 Splat Smoothstep0", Range(-1, 1)) = 0
		_Layer3SplatSmoothstep1 ("Layer3 Splat Smoothstep1", Range(-1, 1)) = -0.5
		[Header(Layer4 (UV1))] _Layer4Color ("Layer4 Color", Vector) = (1,1,1,1)
		[NoScaleOffset] _Layer4BaseMap ("Layer4 BaseMap", 2D) = "white" {}
		[NoScaleOffset] [Normal] _Layer4BumpMap ("Layer4 BumpMap", 2D) = "bump" {}
		[NoScaleOffset] _Layer4MaskMap ("Layer4 MaskMap", 2D) = "gray" {}
		_Layer4SpaltMapNoiseTiling ("Layer 4 Noise scale", Float) = 16
		_Layer4BlendNoiseContrast ("Layer 4 Blend Noise Contrast", Range(0, 8)) = 0.5
		_Layer4SplatSmoothstep0 ("Layer4 Splat Smoothstep0", Range(-1, 1)) = 0
		_Layer4SplatSmoothstep1 ("Layer4 Splat Smoothstep1", Range(-1, 1)) = -0.5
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