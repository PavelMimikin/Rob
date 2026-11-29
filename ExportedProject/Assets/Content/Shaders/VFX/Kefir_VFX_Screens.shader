Shader "Kefir/Kefir_VFX_Screens" {
	Properties {
		_FxScreen ("FxScreen", Vector) = (1,1,0,0)
		_ScreenBorder ("Screen Border", Vector) = (1,1,1,1)
		_ScreenBorderColor ("Screen Border Color", Vector) = (0,1,0,1)
		_ScreenInnerBorder ("Screen Inner Border", Vector) = (1,1,1,1)
		_ScreenInnerColor ("Screen Inner Color", Vector) = (0,1,0,1)
		_ButtonMap ("Button Map", 2D) = "black" {}
		_ButtonMap2 ("Button Map Second", 2D) = "black" {}
		_ButtonMap2State ("Button Map Second State", Float) = 0
		_PolarOffset ("Polar Offset", Vector) = (0,0,1,1)
		_BaseMap ("Base Map", 2D) = "white" {}
		_BaseMapScalePos ("BaseMap Scale Pos", Vector) = (1,1,0,0)
		_BaseMapSwitchLock ("BaseMap Switch Lock", Float) = 0
		_BaseMapSwitchUnlock ("BaseMap Switch Unlock", Float) = 0
		_BaseMapGlitchPower ("BaseMap Glitch Power", Float) = 0
		_MapsMult ("Maps Mult", Vector) = (1,1,1,1)
		_ColorBaseMap ("Color Base Map", Vector) = (0,1,0,1)
		_ColorLock ("Color Lock", Vector) = (1,1,1,1)
		_Color2 ("Color 2", Vector) = (0,1,0,1)
		_Color1 ("Color 1", Vector) = (1,0,0,1)
		_ColorsPos ("Colors Position", Vector) = (0,1,1,0)
		_Circle1 ("Circle", Vector) = (0.5,1,10,5)
		_Circle1Offset ("Circle Offset", Vector) = (0,0,0,0)
		_PatterntCircle1 ("PatterntCircle1", Vector) = (10,2,5,2.5)
		_PatterntCircle2 ("PatterntCircle2", Vector) = (10,2,5,2.5)
		_PatterntCircle2detail ("PatterntCircle2 detail", Vector) = (10,2,5,2.5)
		_PatterntBreaced ("PatterntBreaced", Vector) = (10,2,5,2.5)
		_PatterntBreacedOffset ("PatterntBreacedOffset", Vector) = (10,2,5,2.5)
		_LinesPower ("Lines Power", Float) = 0.1
		_LinesScale ("Lines Scale", Float) = 50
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