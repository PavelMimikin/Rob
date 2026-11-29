Shader "Kefir/Kefir_Character_NPCVat" {
	Properties {
		_BaseMap ("Texture", 2D) = "white" {}
		[NoScaleOffset] _BumpMap ("Normal Map", 2D) = "bump" {}
		[NoScaleOffset] _MaskMap ("MSA Map", 2D) = "black" {}
		_PositionTexture ("Position Texture", 2D) = "black" {}
		_RotationTexture ("Rotation Texture", 2D) = "black" {}
		_TotalFrames ("Total Frames", Float) = 30
		_A_AnimationFrameCount ("Animation A Frame Count", Float) = 10
		_A_AnimationOffset ("Animation A Offset", Float) = 0
		_A_StartTime ("Start Time Animation A", Float) = 0
		[Toggle(_BLEND_MODE)] _BlendMode ("Blend Mode", Float) = 0
		_BlendSpeed ("Blend Speed", Float) = 0
		_B_AnimationFrameCount ("Animation B Frame Count", Float) = 10
		_B_AnimationOffset ("Animation B Offset", Float) = 0
		_B_StartTime ("Start Time Animation B", Float) = 0
		_BoneCount ("Bone Count", Float) = 0
		[Toggle(_USE_DEBUG_TIME)] _UseDebugTime ("Use Debug Time", Float) = 0
		_DebugProgress ("Debug Progress", Range(0, 47)) = 0
		_TimeSpeed ("Time Speed", Float) = 7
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