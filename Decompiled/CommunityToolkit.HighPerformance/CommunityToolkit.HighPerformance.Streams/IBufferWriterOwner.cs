using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Streams;

internal readonly struct IBufferWriterOwner(IBufferWriter<byte> writer) : IBufferWriter<byte>
{
	private readonly IBufferWriter<byte> writer = null;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Advance(int count)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Memory<byte> GetMemory(int sizeHint = 0)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Span<byte> GetSpan(int sizeHint = 0)
	{
		return default;
	}
}
