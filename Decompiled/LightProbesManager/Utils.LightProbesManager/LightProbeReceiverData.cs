using Unity.Mathematics;
using Utils.Geometry;

namespace Utils.LightProbesManager;

public struct LightProbeReceiverData(LightProbeReceiver lightProbeReceiver)
{
	public OrientedBoundingBoxData OrientedBoundingBoxData = default;

	public float3 LastUpdatedPosition = default;

	public float3 AnchorPositionLocal = default;

	public float IntersectionFactor = 0f;

	public int CurrentTetrahedronIndex = 0;

	public static float3 CalculateAnchorPositionLocal(LightProbeReceiver lightProbeReceiver, OrientedBoundingBoxData orientedBoundingBoxData)
	{
		return default;
	}

	public void ResetUpdateState()
	{
	}
}
