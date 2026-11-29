using System;
using System.Diagnostics;

namespace Unity.Collections;

public struct DoubleRewindableAllocators : IDisposable
{
	private unsafe RewindableAllocator* Pointer = null;

	private AllocatorHelper<RewindableAllocator> UpdateAllocatorHelper0 = default;

	private AllocatorHelper<RewindableAllocator> UpdateAllocatorHelper1 = default;

	public ref RewindableAllocator Allocator
	{
		get
		{
			throw null;
		}
	}

	public bool IsCreated => false;

	internal bool EnableBlockFree
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public void Update()
	{
	}

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private void CheckIsCreated()
	{
	}

	public unsafe DoubleRewindableAllocators(AllocatorManager.AllocatorHandle backingAllocator, int initialSizeInBytes)
	{
	}

	public void Initialize(AllocatorManager.AllocatorHandle backingAllocator, int initialSizeInBytes)
	{
	}

	public void Dispose()
	{
	}
}
