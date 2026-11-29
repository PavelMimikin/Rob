Shader "Kefir/Kefir_Decor_GlassAnimation" {
	Properties {
		[Header(Base Settings)] _BumpMap ("Normal Map", 2D) = "bump" {}
		_BumpMapStrength ("NormalStr", Range(0, 2)) = 1
		_Color ("Color", Vector) = (1,1,1,1)
		_Metallic ("Metallic", Float) = 1
		_Smoothness ("Smoothness", Float) = 1
		_EdgeMetallic ("Edge Metallic", Float) = 1
		_EdgeSmoothness ("Edge Smoothness", Float) = 1
		_EdgeColor ("Color", Vector) = (1,1,1,1)
		_EdgeAlphaSpeed ("Edge Alpha Speed", Float) = 1
		_FadeHeight ("Fade Height", Float) = 5
		_DebrisPositionScale ("Debris Position Scale", Float) = 12
		[Header(Direction)] _Center ("Center", Vector) = (0,0,0,0)
		_AngleAffectRadius ("Angle Affect Radius", Float) = 1
		_HitDirection ("Hit Direction", Float) = 1
		_HitVector ("Hit Vector", Vector) = (0,0,0,0)
		_FrameBox ("Frame Box", Vector) = (1,1,0,0)
		[ToggleNoKeywords] _UseHitVector ("Use Hit Vector", Float) = 0
		[Header(Push)] _SpreadPower ("Spread Power", Range(0, 20)) = 1
		_SpreadRadius ("Spread Radius", Range(0, 5)) = 1
		_PushPower ("Push Power", Float) = 0.8
		_PushPowerRadius ("Push Power Radius", Range(0.01, 5)) = 0.32
		_AdditionalPushPower ("Additional Power", Range(0, 20)) = 0.59
		_AdditionalPushPowerRadius ("Additional Power Radius", Range(0, 5)) = 0.44
		[Header(Gravity)] _Gravity ("Gravity", Float) = 1
		_GravityLate ("Gravity Late", Float) = 1
		[Header(Rotation)] _VelocityAffectRotation ("Velocty Affect Rotation", Float) = 1
		_MaxVelocityAffectRotation ("Max Velocty Affect Rotation", Float) = 1
		_PassiveNormalRotation ("Passive Normal Rotation", Range(0, 1)) = 0.076
		_LateRotation ("Late Rotation", Range(0, 3)) = 0.199
		_NormalRandomMin ("Normal Random Rotation Min", Float) = -0.4
		_NormalRandomMax ("Normal Random Rotation Max", Float) = 0.4
		[Header(Time)] [Toggle(_USE_DEBUG_TIME)] _UseDebugTime ("Use Debug Time", Float) = 0
		_DebugPseudoTime ("Pseudo Time", Range(0, 5)) = 1
		_TimeSpeed ("Time Speed", Float) = 7
		_StartTime ("Start Time", Float) = 0
		[Header(Frame)] [NoScaleOffset] _FrameMask ("Frame Mask", 2D) = "white" {}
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