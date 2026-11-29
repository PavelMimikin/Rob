using Unity.Collections;
using Unity.Jobs;

namespace UnityEngine.Rendering;

internal struct ReceiverPlanes
{
	public NativeList<Plane> planes;

	public int lightFacingPlaneCount;

	private static bool IsSignBitSet(float x)
	{
		return false;
	}

	internal NativeArray<Plane> LightFacingFrustumPlaneSubArray()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	internal NativeArray<Plane> SilhouettePlaneSubArray()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	internal static ReceiverPlanes CreateEmptyForTesting(Allocator allocator)
	{
		return default;
	}

	internal void Dispose(JobHandle job)
	{
	}

	internal static ReceiverPlanes Create(in BatchCullingContext cc, Allocator allocator)
	{
		return default;
	}
}
