using System;
using System.Buffers;
using CommunityToolkit.HighPerformance.Buffers.Internals.Interfaces;

namespace CommunityToolkit.HighPerformance.Buffers.Internals;

internal sealed class StringMemoryManager<TTo> : MemoryManager<TTo>, IMemoryManager where TTo : struct
{
	private readonly string text;

	private readonly int offset;

	private readonly int length;

	public StringMemoryManager(string text, int offset, int length)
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
