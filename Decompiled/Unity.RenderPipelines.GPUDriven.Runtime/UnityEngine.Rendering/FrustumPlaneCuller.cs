using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace UnityEngine.Rendering;

internal struct FrustumPlaneCuller
{
	internal struct PlanePacket4(NativeArray<Plane> planes, int offset, int limit)
	{
		public float4 nx = default;

		public float4 ny = default;

		public float4 nz = default;

		public float4 d = default;

		public float4 nxAbs = default;

		public float4 nyAbs = default;

		public float4 nzAbs = default;
	}

	internal struct SplitInfo
	{
		public int packetCount;
	}

	public NativeList<PlanePacket4> planePackets;

	public NativeList<SplitInfo> splitInfos;

	internal void Dispose(JobHandle job)
	{
	}

	internal static FrustumPlaneCuller Create(in BatchCullingContext cc, NativeArray<Plane> receiverPlanes, in ReceiverSphereCuller receiverSphereCuller, Allocator allocator)
	{
		return default;
	}

	internal static uint ComputeSplitVisibilityMask(NativeArray<PlanePacket4> planePackets, NativeArray<SplitInfo> splitInfos, in AABB bounds)
	{
		return 0u;
	}
}
