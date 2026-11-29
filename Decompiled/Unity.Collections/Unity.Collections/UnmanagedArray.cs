using System;
using System.Runtime.CompilerServices;

namespace Unity.Collections;

internal struct UnmanagedArray<T> : IDisposable where T : unmanaged
{
	private IntPtr m_pointer = (IntPtr)0;

	private int m_length = 0;

	private AllocatorManager.AllocatorHandle m_allocator = default;

	public int Length => 0;

	public ref T this[int index]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			throw null;
		}
	}

	public UnmanagedArray(int length, AllocatorManager.AllocatorHandle allocator)
	{
	}

	public void Dispose()
	{
	}

	public unsafe T* GetUnsafePointer()
	{
		return null;
	}
}
