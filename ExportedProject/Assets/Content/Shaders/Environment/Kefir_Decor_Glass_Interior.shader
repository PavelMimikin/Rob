Shader "Kefir/Kefir_Decor_Glass_Interior" {
	Properties {
		[NoScaleOffset] _GlassBaseMap ("Glass Base Map (UV0)", 2D) = "black" {}
		[NoScaleOffset] _GlassSmoothMap ("Glass Smooth Map (UV0)", 2D) = "white" {}
		[NoScaleOffset] [Normal] _Glass_Normal_Map ("Glass Normal Map", 2D) = "bump" {}
		_Glass_Normal_Offset ("Glass Normal Offset", Vector) = (0,0,0,0)
		_Glass_Normal_Tiling ("Glass Normal Tiling", Vector) = (1,1,0,0)
		_Glass_Normal_Strength ("Glass Normal Strength", Float) = 0.05
		[NoScaleOffset] _CurtainsBaseMap ("Curtains Base Map (UV1)", 2D) = "black" {}
		[NoScaleOffset] _CurtainsMaskMap ("Curtains Mask Map (UV1)", 2D) = "black" {}
		_CurtainsBlur ("Curtains Blur", Range(0, 1)) = 1
		_CurtainsLight ("Curtains Light", Range(0, 1)) = 0.65
		[NoScaleOffset] _RoomAtlasMap ("Room Atlas Map (UV2&3)", 2D) = "black" {}
		_RoomAtlasTiling ("Room Atlas Tiling (XY)", Vector) = (1,1,0,0)
		_RoomReflection ("Room Reflection", Range(0, 1)) = 0.15
		[HDR] _RoomGlowColor ("Room Glow Color", Vector) = (0,0,0,0)
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] _OverrideReflectionProbeEnabled ("_OverrideReflectionProbeEnabled", Float) = 0
		[HideInInspector] [NoScaleOffset] _OverrideReflectionProbe ("_OverrideReflectionProbe", Cube) = "" {}
		[HideInInspector] _OverrideReflectionProbe_HDR ("_OverrideReflectionProbe_HDR", Vector) = (0,0,0,0)
		[HideInInspector] _OverrideReflectionProbePositionWS ("_OverrideReflectionProbePositionWS", Vector) = (0,0,0,0)
		[HideInInspector] _OverrideReflectionProbeRotation ("_OverrideReflectionProbeRotation", Vector) = (0,0,0,1)
		[HideInInspector] _OverrideReflectionProbeBoxMin ("_OverrideReflectionProbeBoxMin", Vector) = (0,0,0,0)
		[HideInInspector] _OverrideReflectionProbeBoxMax ("_OverrideReflectionProbeBoxMax", Vector) = (0,0,0,0)
		[HideInInspector] _UseExplicitQueues ("_UseExplicitQueues", Float) = 1
		[HideInInspector] _ExplicitDefaultQueue ("_ExplicitDefaultQueue", Float) = 1920
		[HideInInspector] _ExplicitAlphaTestQueue ("_ExplicitAlphaTestQueue", Float) = 2420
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