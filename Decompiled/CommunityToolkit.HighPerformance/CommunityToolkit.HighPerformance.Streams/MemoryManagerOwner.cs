using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Streams;

internal readonly struct MemoryManagerOwner(MemoryManager<byte> memoryManager, int offset, int length) : ISpanOwner
{
	private readonly MemoryManager<byte> memoryManager = null;

	private readonly int offset = 0;

	private readonly int length = 0;

	public int Length
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return 0;
		}
	}

	public Span<byte> Span
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return default;
		}
	}

	public Memory<byte> Memory
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return default;
		}
	}
}
