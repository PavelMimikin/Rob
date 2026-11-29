Shader "Kefir/Kefir_Customize_Ground" {
	Properties {
		[Header(Base)] [NoScaleOffset] _BaseMap ("Base Color Map", 2D) = "white" {}
		[NoScaleOffset] _BackgroundMap ("Background Map", 2D) = "black" {}
		[NoScaleOffset] _AmbientOcclusionMap ("Ambient Occlusion Map", 2D) = "white" {}
		[NoScaleOffset] _BumpMap ("Normal Map", 2D) = "bump" {}
		[NoScaleOffset] _RoughnessMap ("Roughness Map", 2D) = "white" {}
		_UVScaleOffset ("UV Scale Offset", Vector) = (1,1,0,0)
		_Metallic ("Metallic", Range(0, 1)) = 0
		_SpecularPower ("Specular Power", Float) = 20
		_Specularity ("Specularity", Float) = 1
		[Space()] [Header(Transparency)] _TransparencyHorizonLevel ("Trasparency Horizon Level", Range(0, 1)) = 0.5
		_TransparencyPower ("Transparency Power", Float) = 1
		[Space()] [Header(Reflection)] [NoScaleOffset] _ReflectTex ("Reflection Texture", 2D) = "black" {}
		_ReflectionHorizonLevel ("Reflection Horizon Level", Range(0, 1)) = 0.5
		_HorizonShift ("Reflection Horizon Shift", Range(-1, 1)) = 0
		_ReflectBrightness ("Reflect Brightness", Range(0, 5)) = 1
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