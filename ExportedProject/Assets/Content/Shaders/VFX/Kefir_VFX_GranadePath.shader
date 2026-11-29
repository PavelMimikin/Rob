Shader "Shader Graphs/Kefir_VFX_GranadePath" {
	Properties {
		[HDR] _PathColor ("PathColor", Vector) = (1,0.03529412,0,0.07058824)
		_StartAlpha ("StartAlpha", Vector) = (-0.05,0.67,0,0)
		[HDR] _CornerColor ("CornerColor", Vector) = (2.937294,0.3027988,0,0.1333333)
		_CornerThinness ("CornerThinness", Float) = 0.38
		_CornerBlur ("CornerBlur", Float) = 0.45
		_WaveSpeed ("WaveSpeed", Float) = 5
		_WaveIntencity ("WaveIntencity", Float) = 0.5
		_LinesSpeed ("LinesSpeed", Float) = 9
		_WaveFreq ("WaveFreq", Float) = 0.25
		_LinesIntencity ("LinesIntencity", Float) = 0.15
		_LinesFreq ("LinesFreq", Float) = 25
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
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
	Fallback "Hidden/Shader Graph/FallbackError"
	//CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
}