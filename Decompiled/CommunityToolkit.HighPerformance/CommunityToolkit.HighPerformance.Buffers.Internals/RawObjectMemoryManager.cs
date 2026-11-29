using System;
using System.Buffers;

namespace CommunityToolkit.HighPerformance.Buffers.Internals;

internal sealed class RawObjectMemoryManager<T> : MemoryManager<T> where T : notnull
{
	private readonly object instance;

	private readonly IntPtr offset;

	private readonly int length;

	public RawObjectMemoryManager(object instance, IntPtr offset, int length)
	{
	}

	public override Span<T> GetSpan()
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

	private static void ThrowArgumentOutOfRangeExceptionForInvalidElementIndex()
	{
	}
}
