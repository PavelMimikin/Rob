using System;
using System.Buffers;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommunityToolkit.HighPerformance.Buffers.Views;

namespace CommunityToolkit.HighPerformance.Buffers;

[DebuggerTypeProxy(typeof(MemoryDebugView<>))]
[DebuggerDisplay("{ToString(),raw}")]
public sealed class MemoryBufferWriter<T> : IBuffer<T>, IBufferWriter<T>
{
	private readonly Memory<T> memory;

	private int index;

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

	public MemoryBufferWriter(Memory<T> memory)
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
	private void ValidateSizeHint(int sizeHint)
	{
	}

	public override string ToString()
	{
		return null;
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

	private static void ThrowArgumentExceptionForCapacityExceeded()
	{
	}
}
