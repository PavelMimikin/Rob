Shader "Kefir/Kefir_PostEffect_OutZones" {
	Properties {
		[Header(Stripes)] _StripesColorA ("Color A", Vector) = (0.41,0.95,0.35,1)
		_StripesColorB ("Color B", Vector) = (0.24,0.52,0.21,1)
		_StripesScale ("Scale (1/m)", Float) = 0.25
		_StripesFill ("Fill (0..1)", Range(0, 1)) = 0.5
		_StripesAngleDeg ("Angle (deg)", Float) = 45
		_StripesFadeDistance ("Stripes fade distance (m)", Float) = 30
		_StripesAlpha ("Stripes alpha", Range(0, 1)) = 1
		[Header(Depth Intersection)] _DepthIntersectionColor ("Color", Vector) = (0,1,0.95,1)
		_DepthIntersectionDistance ("Distance (m)", Float) = 1
		_DepthIntersectionAlpha ("Alpha", Range(0, 1)) = 1
		[Header(Reveal Mask)] _RevealRadius ("Reveal radius (m)", Float) = 12
		_RevealFeather ("Reveal feather (m)", Float) = 4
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