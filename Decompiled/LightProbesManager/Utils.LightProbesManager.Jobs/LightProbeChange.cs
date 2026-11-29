using Unity.Mathematics;

namespace Utils.LightProbesManager.Jobs;

public struct LightProbeChange(int arrayId, float3 position, LightAndOcclusionProbeData lightAndOcclusionProbeData, float intersectionFactor, int tetrahedronIndex)
{
	public readonly int ArrayId = 0;

	public readonly float3 Position = default;

	public readonly LightAndOcclusionProbeData LightAndOcclusionProbeData = default;

	public readonly float IntersectionFactor = 0f;

	public readonly int TetrahedronIndex = 0;
}
