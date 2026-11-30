using System;
using Unity.Mathematics;

namespace Utils.LightProbesManager
{
	[Serializable]
	public struct LightAndOcclusionProbeData
	{
		public LightProbeData LightProbe;

		public float4 OcclusionProbe;

		public LightAndOcclusionProbeData(LightProbeData lightProbeData, float4 occlusionProbe)
		{
			LightProbe = default(LightProbeData);
			OcclusionProbe = default(float4);
		}
	}
}
