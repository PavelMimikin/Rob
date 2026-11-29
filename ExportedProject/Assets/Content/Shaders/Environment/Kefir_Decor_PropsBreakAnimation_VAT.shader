Shader "Kefir/Kefir_Decor_PropsBreakAnimation_VAT" {
	Properties {
		[Header(Color)] _BaseColor ("Base Color (B)", Vector) = (1,1,1,1)
		_Base_Color_A ("Base Color (A)", Vector) = (1,1,1,1)
		[HDR] _EmissionColor ("Emission Color", Vector) = (1,1,1,1)
		_Emission ("Emission", Range(0, 1)) = 0
		[Header(Textures)] [NoScaleOffset] _BaseMap ("Base Map", 2D) = "white" {}
		[NoScaleOffset] _EmissionMap ("EmissionMap", 2D) = "white" {}
		_Base_Map_Tiling_Offset ("Base Map Tiling Offset", Vector) = (1,1,1,1)
		[NoScaleOffset] _MaskMap ("MSA Map", 2D) = "black" {}
		[NoScaleOffset] _BumpMap ("Normal Map", 2D) = "bump" {}
		[Header(VAT Settings)] [ToggleNoKeywords] _UseHitVector ("Use Hit Vector", Float) = 0
		_HitVector ("Hit Vector", Vector) = (0,0,0,0)
		_HitVectorRandomAngle ("Hit Vector Random Angle", Float) = 20
		_PositionTexture ("Position Texture", 2D) = "black" {}
		_RotationTexture ("Rotation Texture", 2D) = "black" {}
		_TotalFrames ("Total Frames", Float) = 30
		_AnimationFrameCount ("Animation Frame Count", Float) = 10
		_AnimationIndex ("Animation Index", Float) = 0
		_StartTime ("Start Time Animation", Float) = 0
		_ObjectsCount ("Objects Count in Animation", Float) = 0
		_BoundingBoxSize ("Bounding Box Size", Float) = 0
		[Toggle(_USE_DEBUG_TIME)] _UseDebugTime ("Use Debug Time", Float) = 0
		_DebugProgress ("Debug Progress", Range(0, 1)) = 0
		_TimeSpeed ("Time Speed", Float) = 10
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