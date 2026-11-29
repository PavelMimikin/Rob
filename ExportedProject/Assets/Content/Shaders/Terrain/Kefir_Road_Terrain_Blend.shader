Shader "Kefir/Kefir_Road_Terrain_Blend" {
	Properties {
		[Header(Blend)] [NoScaleOffset] _BlendNoiseMap ("Blend Noise Map", 2D) = "white" {}
		_BlendNoiseScale ("Blend Noise Scale", Range(0, 1)) = 1
		_BlendNoisePower ("Blend Noise Power", Range(0, 1)) = 1
		_BlendNoiseEdge0 ("Blend Noise Edge0", Range(0, 1)) = 1
		_BlendNoiseEdge1 ("Blend Noise Edge1", Range(0, 1)) = 1
		[Header(Splat Map)] [NoScaleOffset] _SplatMap ("Splat Map", 2D) = "red" {}
		_SplatMapWorldSize ("SplatMapWorldSize", Float) = 0
		[Header(Noise)] [NoScaleOffset] _LayersNoiseMap ("Layers Noise Map", 2D) = "black" {}
		_LayersNoiseScale ("Layers Noise Scale", Float) = 16
		[Header(Layer0)] [NoScaleOffset] _Layer0BaseMap ("Layer0 Base Map", 2D) = "white" {}
		[NoScaleOffset] _Layer0SmoothnessAONormalMap ("Layer0 Smoothness(R) AO(G) Normal(BA)", 2D) = "grey" {}
		_Layer0Tiling ("Layer0 Tiling", Float) = 512
		[Header(Layer1)] [NoScaleOffset] _Layer1BaseMap ("Layer1 Base Map", 2D) = "white" {}
		[NoScaleOffset] _Layer1SmoothnessAONormalMap ("Layer1 Smoothness(R) AO(G) Normal(BA)", 2D) = "grey" {}
		_Layer1Tiling ("Layer1 Tiling", Float) = 512
		_Layer1SplatSmoothstep0 ("Layer1 Splat Smoothstep0", Float) = 1
		_Layer1SplatSmoothstep1 ("Layer1 Splat Smoothstep1", Float) = 0
		[Header(Layer2)] [NoScaleOffset] _Layer2BaseMap ("Layer2 Base Map", 2D) = "white" {}
		[NoScaleOffset] _Layer2SmoothnessAONormalMap ("Layer2 Smoothness(R) AO(G) Normal(BA)", 2D) = "grey" {}
		_Layer2Tiling ("Layer2 Tiling", Float) = 512
		_Layer2SplatSmoothstep0 ("Layer2 Splat Smoothstep0", Float) = 1
		_Layer2SplatSmoothstep1 ("Layer2 Splat Smoothstep1", Float) = 0
		[Header(Layer3)] [NoScaleOffset] _Layer3BaseMap ("Layer3 Base Map", 2D) = "white" {}
		[NoScaleOffset] _Layer3SmoothnessAONormalMap ("Layer3 Smoothness(R) AO(G) Normal(BA)", 2D) = "grey" {}
		_Layer3Tiling ("Layer3 Tiling", Float) = 512
		_Layer3SplatSmoothstep0 ("Layer3 Splat Smoothstep0", Float) = 1
		_Layer3SplatSmoothstep1 ("Layer3 Splat Smoothstep1", Float) = 0
		[Header(Layer4)] [NoScaleOffset] _Layer4BaseMap ("Layer4 Base Map", 2D) = "white" {}
		[NoScaleOffset] _Layer4SmoothnessAONormalMap ("Layer4 Smoothness(R) AO(G) Normal(BA)", 2D) = "grey" {}
		_Layer4Tiling ("Layer4 Tiling", Float) = 512
		_Layer4SplatSmoothstep0 ("Layer4 Splat Smoothstep0", Float) = 1
		_Layer4SplatSmoothstep1 ("Layer4 Splat Smoothstep1", Float) = 0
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