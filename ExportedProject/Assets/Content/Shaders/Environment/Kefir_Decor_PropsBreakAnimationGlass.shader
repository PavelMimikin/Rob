Shader "Kefir/Kefir_Decor_PropsBreakAnimationGlass" {
	Properties {
		_Scale ("Scale", Float) = 1
		_WeightCoeff ("Weight Coefficient", Range(1, 5)) = 1
		[Header(Base Settings)] _BumpMap ("Normal Map", 2D) = "bump" {}
		_BumpMapStrength ("NormalStr", Range(0, 2)) = 1
		_Color ("Color", Vector) = (1,1,1,1)
		_Metallic ("Metallic", Float) = 1
		_Occlusion ("Occlusion", Range(0, 1)) = 1
		_Smoothness ("Smoothness", Float) = 1
		[Header(Direction)] _Center ("Center", Vector) = (0,0,0,0)
		_CenterHeightOffset ("Center Height Offset", Float) = 1
		_HitDirection ("Hit Direction", Float) = 1
		_HitVector ("Hit Vector", Vector) = (0,0,0,0)
		[ToggleNoKeywords] _UseHitVector ("Use Hit Vector", Float) = 0
		[Header(Push)] _SpreadPower ("Spread Power", Range(0, 20)) = 3.47
		_SpreadRadius ("Spread Radius", Range(0, 5)) = 0.46
		_PushPower ("Push Power", Float) = 0.27
		_PushPowerRadius ("Push Power Radius", Range(0.01, 5)) = 1.03
		_AdditionalPushPower ("Additional Power", Range(-20, 20)) = 0.55
		_AdditionalPushPowerRadius ("Additional Power Radius", Range(0, 5)) = 0.21
		_VectorGradientPush ("Vector Gradient Push", Vector) = (0,1,0,0)
		_GradientPush ("Gradient Push", Float) = 0
		_GradientPushRandomMin ("Gradient Push Random Min", Float) = 0
		_GradientPushRandomMax ("Gradient Push Random Max", Float) = 0
		[Header(Gravity)] _Gravity ("Gravity", Float) = 1
		_GravityLate ("Gravity Late Gradient", Float) = 1
		_GravityLateGlobal ("Gravity Late Global", Float) = 0
		_FloorHeight ("Floor Height", Float) = 0
		_FloorScaleReduction ("Floor Scale Reduction", Float) = 80
		[Header(Rotation)] _MinRotation ("Min Rotation", Float) = 0.5
		_MaxRotation ("Max Rotation", Float) = 1
		_GradientPushRotation ("Gradient Push Rotation", Float) = 0
		[Header(Time)] [Toggle(_USE_DEBUG_TIME)] _UseDebugTime ("Use Debug Time", Float) = 0
		_DebugPseudoTime ("Pseudo Time", Range(0, 5)) = 1
		_TimeSpeed ("Time Speed", Float) = 7
		_StartTime ("Start Time", Float) = 0
		_TimeLateByVectorFactor ("Time Late By Vector Factor", Float) = 0
		_TimeLateVector ("Time Late Vector", Vector) = (0,0,0,0)
		[Header(Alpha Clipping)] [Toggle(_ALPHATEST_ON)] _AlphaClip ("Alpha Clipping", Float) = 0
		_AlphaClipThreshold ("Alpha Clip Threshold", Range(0, 1)) = 0.5
		[Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull Mode", Float) = 2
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