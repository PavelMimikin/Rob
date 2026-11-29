using System;
using System.Buffers;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommunityToolkit.HighPerformance.Buffers.Views;

namespace CommunityToolkit.HighPerformance.Buffers;

[DebuggerTypeProxy(typeof(MemoryDebugView<>))]
[DebuggerDisplay("{ToString(),raw}")]
public sealed class ArrayPoolBufferWriter<T> : IBuffer<T>, IBufferWriter<T>, IMemoryOwner<T>, IDisposable where T : notnull
{
	private const int DefaultInitialBufferSize = 256;

	private readonly ArrayPool<T> pool;

	private T[]? array;

	private int index;

	Memory<T> IMemoryOwner<T>.Memory => default;

	public ReadOnlyMemory<T> WrittenMemory
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return default;
		}
	}

	public ReadOnlySpan<T> WrittenSpan
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return default;
		}
	}

	public int WrittenCount
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return 0;
		}
	}

	public int Capacity
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return 0;
		}
	}

	public int FreeCapacity
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return 0;
		}
	}

	public ArrayPoolBufferWriter()
	{
	}

	public ArrayPoolBufferWriter(ArrayPool<T> pool)
	{
	}

	public ArrayPoolBufferWriter(int initialCapacity)
	{
	}

	public ArrayPoolBufferWriter(ArrayPool<T> pool, int initialCapacity)
	{
	}

	public void Clear()
	{
	}

	public void Advance(int count)
	{
	}

	public Memory<T> GetMemory(int sizeHint = 0)
	{
		return default;
	}

	public Span<T> GetSpan(int sizeHint = 0)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ArraySegment<T> DangerousGetArray()
	{
		return default;
	}

	public void Dispose()
	{
	}

	public override string ToString()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void CheckBufferAndEnsureCapacity(int sizeHint)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ResizeBuffer(int sizeHint)
	{
	}

	private static void ThrowArgumentOutOfRangeExceptionForNegativeCount()
	{
	}

	private static void ThrowArgumentOutOfRangeExceptionForNegativeSizeHint()
	{
	}

	private static void ThrowArgumentExceptionForAdvancedTooFar()
	{
	}

	private static void ThrowObjectDisposedException()
	{
	}
}
