Shader "Kefir/Kefir_Decor_GlassAnimationCubic" {
	Properties {
		_BumpMap ("Normal Map", 2D) = "white" {}
		_Color ("Color", Vector) = (1,1,1,1)
		_Metallic ("Metallic", Float) = 1
		_Smoothness ("Smoothness", Float) = 1
		_BumpMapStrength ("Normal Strength", Float) = 0.27
		_FrameBox ("Frame Box", Vector) = (1,1,0,0)
		_NormalRandomMin ("Normal Random Min", Float) = -0.4
		_NormalRandomMax ("Normal Random Max", Float) = 0.4
		_Center ("Center", Vector) = (0,0,0,0)
		_FadeHeight ("Fade Height", Float) = 5
		_HitDirection ("Hit Direction", Float) = 1
		_CenterRadiusCubic ("Center Radius", Range(0.01, 5)) = 0.888
		_TimeRandomMin ("Time Random Min", Float) = -0.15
		_TimeRandomMax ("Time Random Max", Float) = 0.15
		_GravitySpeed ("Gravity Speed", Float) = 1
		_GravityLate ("Gravity Late", Float) = 1
		[Toggle(_USE_DEBUG_TIME)] _UseDebugTime ("Use Debug Time", Float) = 0
		_DebugPseudoTime ("Pseudo Time", Range(0, 5)) = 1
		_Gravity ("Gravity", Float) = 1
		_GravitySpeedUp ("Gravity Speed Up", Float) = 1
		_PushPowerCubic ("Push Power", Float) = 0.2
		_Rotation ("Rotation", Range(0, 20)) = 1
		_PassiveNormalRotation ("Passive Normal Rotation", Range(0, 1)) = 0.076
		_PowerCoeff ("Power Coeff", Float) = 1
		_StartPushUp ("Start Push Up", Range(0, 3)) = 1
		_Speed ("Speed", Float) = 1
		_StartTime ("StartTime", Float) = 0
		_DebrisPositionScale ("Debris Position Scale", Float) = 12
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