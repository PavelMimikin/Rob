Shader "Kefir/Water" {
	Properties {
		_ShallowWaterDistance ("Shallow Water Distance", Range(0, 100)) = 20
		_WaterTransparencyDepth ("Water Transparency Depth", Range(0, 15)) = 0.5
		_RefractionVisibilityDepth ("Refraction Visibility Depth", Range(0, 10)) = 2
		_RefractionVisibilityDepthBlend ("Refraction Visibility Depth Blend", Range(0, 10)) = 2
		_AbsorbationTerranAndActualWaterDeepnessDifference ("Absorbation Terran And Actual Water Deepness Difference", Range(0, 10)) = 1
		_SSSIntensity ("SSS Intensity", Range(0, 1)) = 0.35
		_SpecularIntensity ("Specular Intensity", Range(0, 1)) = 1
		_SpecularPower ("Specular Power", Range(1, 10)) = 1
		_NoiseTimeMultiplier ("Noise Time Multiplier", Range(0, 1)) = 0.5
		[Header(Smoothing Normals By Disance)] [Space] _NormalsSmoothingByDistanceStart ("Normals Smoothing By Distance Start", Range(500, 1500)) = 1000
		_NormalsSmoothingByDistanceEnd ("Normals Smoothing By Distance End", Range(500, 2000)) = 1500
		_NormalsSmoothingByDistanceMaxSmoothness ("Normals Smoothing By Distance Max Smoothness", Range(0, 1)) = 0.7
		[Header(Shadows)] [Space] _ShadowIntensity ("Shadow Intensity", Range(0, 1)) = 0.5
		_ShadowDecreaseNearGeometry ("Shadow Decrease Near Geometry", Range(0, 1)) = 0.5
		[Header(FFT Weights)] [Space] _FFTDisplacementWeight0 ("Displacement Weight 0", Range(0, 2)) = 1
		_FFTDisplacementWeight1 ("Displacement Weight 1", Range(0, 2)) = 1
		_FFTDisplacementWeight2 ("Displacement Weight 2", Range(0, 2)) = 1
		_FFTDisplacementWeight3 ("Displacement Weight 2", Range(0, 2)) = 1
		_FFTNormalWeight0 ("Normal Weight 0", Range(0, 2)) = 1
		_FFTNormalWeight1 ("Normal Weight 1", Range(0, 2)) = 1
		_FFTNormalWeight2 ("Normal Weight 2", Range(0, 2)) = 1
		_FFTNormalWeight3 ("Normal Weight 2", Range(0, 2)) = 1
		[Header(FFT Waves Tweaking)] [Space] _FFTWavesMaxWaterDeepness ("Waves Max Water Deepness", Range(0, 3)) = 0.8
		_FFTWavesMaxWaterDeepnessBlend ("Waves Max Water Deepness Blend", Range(0, 1)) = 1
		_FFTWavesDampingDistanceFromShore ("Waves Damping Distance From Shore", Range(0, 5)) = 3
		_FFTWavesDampingDistanceFromShoreBlend ("Waves Damping Distance From Shore Blend", Range(0, 2)) = 2
		_FFTNearShoreDisplacementHeightMultiplier ("Waves Near Shore Displacement Height Multiplier", Range(0, 1)) = 0.5
		_FFTNearShoreDisplacementWeight0 ("Displacement Weight 0 Near Shore", Range(0, 2)) = 0.5
		_FFTNearShoreDisplacementWeight1 ("Displacement Weight 1 Near Shore", Range(0, 2)) = 0.5
		_FFTNearShoreDisplacementWeight2 ("Displacement Weight 2 Near Shore", Range(0, 2)) = 0.5
		_FFTNearShoreDisplacementWeight3 ("Displacement Weight 2 Near Shore ", Range(0, 2)) = 0.5
		_FFTDeepWaterDisplacementMultiplier ("Waves Deep Water Displacement Multiplier", Range(0, 1)) = 0.1
		[Header(Waves)] [Space] _WavesMaxWaterDeepness ("Waves Max Water Deepness", Range(0, 3)) = 0.8
		_WavesMaxWaterDeepnessBlend ("Waves Max Water Deepness Blend", Range(0, 1)) = 1
		_WavesDampingDistanceFromShore ("Waves Damping Distance From Shore", Range(0, 5)) = 0.5
		_WavesDampingDistanceFromShoreBlend ("Waves Damping Distance From Shore Blend", Range(0, 2)) = 1
		_WavesHeightToConsiderHigh ("Waves Height To Consider High", Range(0, 1)) = 0.5
		_WavesTimeMultiplier ("Waves Time Multiplier", Range(0, 4)) = 1
		_WavesNearShoreSteepness ("Waves Near Shore Steepness", Range(0, 0.1)) = 0.025
		_WavesClampDeepWaterWaves ("Clamp Deep Water Waves", Range(0, 0.2)) = 0.05
		_WaterWaveHeightSmoothingAngle ("Water Wave Height Smoothing Angle", Range(0, 1)) = 0.05
		[Header(Detail Normal Maps)] [Space] _DetailTextureTiling0 ("Detail Textures Tilings 0", Range(0, 1)) = 0.1
		_DetailTextureTiling1 ("Detail Textures Tilings 1", Range(0, 1)) = 0.2
		_DetailTextureSpeed0 ("Detail Textures Speed 0", Range(0, 0.2)) = 0.05
		_DetailTextureSpeed1 ("Detail Textures Speed 1", Range(0, 0.2)) = 0.1
		_DetailTextureDirection0 ("Detail Textures Direction 0", Vector) = (1,1,0,0)
		_DetailTextureDirection1 ("Detail Textures Direction 1", Vector) = (-1,-1,0,0)
		_DetailTexturesPower ("Detail Textures Power 0 and 1", Range(0, 1)) = 0.25
		_DetailTimeMultiplier ("Detail Time Multiplier", Range(0, 4)) = 1
		[NoScaleOffset] _DetailsTexture ("Details Texture(XY)", 2D) = "bump" {}
		[Header(Far Normal Maps)] [Space] _NormalMapFarTilings ("Normal Map Far: Tilings", Vector) = (1,1,0.5,0.5)
		_NormalMapFarSpeeds ("Normal Map Far: Speeds", Vector) = (1,1,1,1)
		_NormalMapFarIntensity ("Normal Map Far: Intensity", Range(0, 1)) = 1
		_NormalFarDistance ("Fade Distance", Range(0, 1000)) = 200
		[NoScaleOffset] _NormalMapFar ("Normal Map Far", 2D) = "bump" {}
		[Header(Combined Normal Maps)] [Space] _NormalStraighteningAngle ("Normal Straightening Angle", Range(0, 1)) = 0.05
		[Header(Refraction)] [Space] _DistortionPower ("Distortion Power", Range(0, 0.1)) = 0.1
		[Header(Reflections)] [Space] _FresnelPowerLowHigh ("Fresnel Power Low(X) High(Y)", Vector) = (8,3,0,0)
		_FresnelHeightLowHigh ("Fresnel Height Low(X) High(Y)", Vector) = (10,40,0,0)
		_CubeMapReflectionIntensityCloseFar ("Cubemap Reflection Intensity Close(X) Far(Y)", Vector) = (0.6,0.7,0,0)
		_ReflectionNormalPowerX ("Reflection Normals Power X", Range(0, 1)) = 0.02
		_ReflectionNormalPowerZ ("Reflection Normals Power Z", Range(0, 1)) = 0.15
		_FakeReflectionsSkyboxColorInShadow ("Fake Reflections Skybox Color In Shadow", Vector) = (0,0,0,0)
		_ReflectionIntensity ("Reflection Intensity", Range(0, 1)) = 0.5
		[Header(Foam)] [Space] _FoamUVScale ("Foam UV scale", Range(0, 1)) = 1
		_FoamDeepness ("Foam Deepness", Range(0, 5)) = 0.5
		_FoamDepthIntersection ("Foam Depth Intersection", Range(0, 5)) = 0.5
		_FoamHidingCameraHeightStartEnd ("Foam Hiding Camera Height Start End", Vector) = (5,8,0,0)
		_FakeWavesFoamTimeOffsetNoiseMultiplier ("Fake Waves Foam Time Offset Noise Multiplier", Range(0, 100)) = 5.6
		_FakeWavesFoamStartDistanceFromShoreNoiseMultiplier ("Fake Waves Foam Start Distance From Shore Noise Multiplier", Range(0, 100)) = 20
		[ShowAsVector2] _FakeWavesDeepnessFadeStartEnd ("Fake Waves Foam Deepness Fade Start End", Vector) = (2,3,0,0)
		_FoamWavesUVScale ("Foam Waves UV scale", Range(0, 1)) = 0.125
		_FoamWavesPower ("Foam Waves Power", Range(0, 5)) = 0.7
		_FoamWavesSpeed ("Foam Waves Speed", Range(0, 1)) = 0.2
		_FoamWavesFirstWavesSize ("Foam Waves First Waves Size", Vector) = (0.4,0.5,0.9,0.5)
		_FoamWavesSecondWavesSize ("Foam Waves Second Waves Size", Vector) = (0.4,0.5,0.9,0.5)
		_FoamWavesSecondWavesOffset ("Foam Waves Second Waves Offset", Range(0, 1)) = 0.5
		_FoamWavesGapsInWaves ("Foam Waves Gaps in First(xy) and Second(zw) Waves", Vector) = (0.02,0.15,0.2,0.4)
		[NoScaleOffset] _FoamMap ("Foam Map", 2D) = "white" {}
		[Header(Caustics)] [Space] _CausticsPower ("Caustics Power", Range(0, 2)) = 1
		_CausticsSize ("Caustics Size", Range(0, 1)) = 0.15
		_CausticsBlendDistanceY ("Caustics Blend Distance Y", Range(0, 10)) = 5
		_CausticsVisibilityDepth ("Caustics Visibility Depth", Range(0, 10)) = 2
		_CausticsVisibilityDepthBlend ("Caustics Visibility Depth Blend", Range(0, 10)) = 2
		[NoScaleOffset] _CausticsTexture ("Caustics Texture(ZW)", 2D) = "white" {}
		[Header(Deepwater)] [Space] [NoScaleOffset] _DeepWaterMap ("Deep Water Map", 2D) = "black" {}
		_DeepWaterSize ("Deep Water Size", Float) = 1200
		_DeepWaterOffset ("Deep Water Offset", Vector) = (0,0,0,0)
		[Header(Underwater)] [Space] [NoScaleOffset] _UnderWaterNoise ("Under Water Noise", 2D) = "black" {}
		_UnderWaterNoisePower ("Under Water Noise Power", Range(0, 20)) = 1
		_UnderWaterNoiseScale0 ("Under Water Noise Scale 0", Float) = 1200
		_UnderWaterNoiseScale1 ("Under Water Noise Scale 1", Float) = 1200
		_UnderWaterNoiseMoveSpeed0 ("Under Water Noise Move Speed", Vector) = (1,1,0,0)
		_UnderWaterNoiseVisibleDeepnessStart ("Under Water Noise Visible Deepness Start", Range(0, 5)) = 1.5
		_UnderWaterNoiseVisibleDeepnessBlend ("Under Water Noise Visible Deepness Blend", Range(0, 10)) = 0.5
		_UnderWaterNoiseColorShallow ("Under Water Color Shallow", Vector) = (0,0,0,0)
		_UnderWaterNoiseColorDeep ("Under Water Color Deep", Vector) = (0,0,0,0)
		_UnderWaterNoiseColorBlendDeepnessStart ("Under Water Noise Color Blend Deepness Start", Range(0, 5)) = 0.3
		_UnderWaterNoiseColorBlendDeepnessBlend ("Under Water Noise Color Blend Deepness Blend", Range(0, 10)) = 0.5
		[Space()] [Header(Water Effects)] _WaterEffectsNormalStrengthMultiplier ("Water Effects Normal Strength Multiplier", Float) = 0.25
		_WaterEffectsDisplacementStrength ("Water Effects Displacement Strength", Float) = 0.05
		_WaterEffectsFoamUVScale ("Water Effects Foam UV Scale", Float) = 0.35
		_WaterEffectsFoamIntensity ("Water Effects Foam Intensity", Range(0, 1)) = 0.6
		[Header(LOD)] [Space] [Toggle(_WATER_LOD)] _WaterLOD ("Water LOD", Float) = 0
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
	Fallback "Hidden/InternalErrorShader"
}