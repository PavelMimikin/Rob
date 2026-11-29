using System;

namespace Unity.Collections;

[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(AllocatorManager.AllocatorHandle) })]
public struct AllocatorHelper<T> : IDisposable where T : struct, AllocatorManager.IAllocator
{
	private unsafe readonly T* m_allocator = null;

	private AllocatorManager.AllocatorHandle m_backingAllocator = default;

	public ref T Allocator
	{
		get
		{
			throw null;
		}
	}

	[ExcludeFromBurstCompatTesting("CreateAllocator is unburstable")]
	public unsafe AllocatorHelper(AllocatorManager.AllocatorHandle backingAllocator, bool isGlobal = false, int globalIndex = 0)
	{
	}

	[ExcludeFromBurstCompatTesting("DestroyAllocator is unburstable")]
	public void Dispose()
	{
	}
}
