using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
internal class ScreenSpaceAmbientOcclusionSettings
{
	internal enum DepthSource
	{
		Depth,
		DepthNormals
	}

	internal enum NormalQuality
	{
		Low,
		Medium,
		High
	}

	internal enum AOSampleOption
	{
		High,
		Medium,
		Low
	}

	internal enum AOMethodOptions
	{
		BlueNoise,
		InterleavedGradient
	}

	internal enum BlurQualityOptions
	{
		High,
		Medium,
		Low
	}

	[SerializeField]
	internal AOMethodOptions AOMethod;

	[SerializeField]
	internal bool Downsample;

	[SerializeField]
	internal bool AfterOpaque;

	[SerializeField]
	internal DepthSource Source;

	[SerializeField]
	internal NormalQuality NormalSamples;

	[SerializeField]
	internal float Intensity;

	[SerializeField]
	internal float DirectLightingStrength;

	[SerializeField]
	internal float Radius;

	[SerializeField]
	internal AOSampleOption Samples;

	[SerializeField]
	internal BlurQualityOptions BlurQuality;

	[SerializeField]
	internal float Falloff;

	[SerializeField]
	internal int SampleCount;
}
