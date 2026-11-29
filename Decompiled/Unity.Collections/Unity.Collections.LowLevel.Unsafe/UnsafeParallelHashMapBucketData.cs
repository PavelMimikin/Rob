namespace Unity.Collections.LowLevel.Unsafe;

[GenerateTestsForBurstCompatibility]
public struct UnsafeParallelHashMapBucketData
{
	public unsafe readonly byte* values = null;

	public unsafe readonly byte* keys = null;

	public unsafe readonly byte* next = null;

	public unsafe readonly byte* buckets = null;

	public readonly int bucketCapacityMask = 0;

	internal unsafe UnsafeParallelHashMapBucketData(byte* v, byte* k, byte* n, byte* b, int bcm)
	{
	}
}
