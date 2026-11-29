using System;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Streams;

internal readonly struct ArrayOwner(byte[] array, int offset, int length) : ISpanOwner
{
	private readonly byte[] array = null;

	private readonly int offset = 0;

	private readonly int length = 0;

	public static ArrayOwner Empty
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return default;
		}
	}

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
