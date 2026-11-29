using System;
using Unity.Mathematics;

namespace Utils.LightProbesManager;

[Serializable]
public struct LightAndOcclusionProbeData(LightProbeData lightProbeData, float4 occlusionProbe)
{
	public LightProbeData LightProbe = default;

	public float4 OcclusionProbe = default;
}
