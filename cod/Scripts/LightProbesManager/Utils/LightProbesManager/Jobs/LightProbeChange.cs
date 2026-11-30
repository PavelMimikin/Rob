using Unity.Mathematics;

namespace Utils.LightProbesManager.Jobs
{
	public struct LightProbeChange
	{
		public readonly int ArrayId;

		public readonly float3 Position;

		public readonly LightAndOcclusionProbeData LightAndOcclusionProbeData;

		public readonly float IntersectionFactor;

		public readonly int TetrahedronIndex;

		public LightProbeChange(int arrayId, float3 position, LightAndOcclusionProbeData lightAndOcclusionProbeData, float intersectionFactor, int tetrahedronIndex)
		{
			ArrayId = 0;
			Position = default(float3);
			LightAndOcclusionProbeData = default(LightAndOcclusionProbeData);
			IntersectionFactor = 0f;
			TetrahedronIndex = 0;
		}
	}
}
