using System;
using System.Diagnostics;

namespace Unity.Collections.LowLevel.Unsafe;

[GenerateTestsForBurstCompatibility]
public unsafe struct UnsafeScratchAllocator(void* ptr, int capacityInBytes)
{
	private unsafe void* m_Pointer = null;

	private int m_LengthInBytes = 0;

	private readonly int m_CapacityInBytes = 0;

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void CheckAllocationDoesNotExceedCapacity(ulong requestedSize)
	{
	}

	public unsafe void* Allocate(int sizeInBytes, int alignmentInBytes)
	{
		return null;
	}

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
	public unsafe void* Allocate<T>(int count = 1) where T : struct
	{
		return null;
	}
}
