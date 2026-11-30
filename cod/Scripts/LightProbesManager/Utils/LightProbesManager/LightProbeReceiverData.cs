using Unity.Mathematics;
using Utils.Geometry;

namespace Utils.LightProbesManager
{
	public struct LightProbeReceiverData
	{
		public OrientedBoundingBoxData OrientedBoundingBoxData;

		public float3 LastUpdatedPosition;

		public float3 AnchorPositionLocal;

		public float IntersectionFactor;

		public int CurrentTetrahedronIndex;

		public LightProbeReceiverData(LightProbeReceiver lightProbeReceiver)
		{
			OrientedBoundingBoxData = default(OrientedBoundingBoxData);
			LastUpdatedPosition = default(float3);
			AnchorPositionLocal = default(float3);
			IntersectionFactor = 0f;
			CurrentTetrahedronIndex = 0;
		}

		public static float3 CalculateAnchorPositionLocal(LightProbeReceiver lightProbeReceiver, OrientedBoundingBoxData orientedBoundingBoxData)
		{
			return default(float3);
		}

		public void ResetUpdateState()
		{
		}
	}
}
