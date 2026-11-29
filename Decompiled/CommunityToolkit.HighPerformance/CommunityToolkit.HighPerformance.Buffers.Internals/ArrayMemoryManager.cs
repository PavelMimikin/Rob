using System;
using System.Buffers;
using CommunityToolkit.HighPerformance.Buffers.Internals.Interfaces;

namespace CommunityToolkit.HighPerformance.Buffers.Internals;

internal sealed class ArrayMemoryManager<TFrom, TTo> : MemoryManager<TTo>, IMemoryManager where TFrom : struct where TTo : struct
{
	private readonly TFrom[] array;

	private readonly int offset;

	private readonly int length;

	public ArrayMemoryManager(TFrom[] array, int offset, int length)
	{
	}

	public override Span<TTo> GetSpan()
	{
		return default;
	}

	public override MemoryHandle Pin(int elementIndex = 0)
	{
		return default;
	}

	public override void Unpin()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public Memory<T> GetMemory<T>(int offset, int length) where T : struct
	{
		return default;
	}

	private static void ThrowArgumentOutOfRangeExceptionForInvalidIndex()
	{
	}
}
