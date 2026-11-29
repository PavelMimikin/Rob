using System;
using System.Buffers;
using System.IO;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance;

public static class IBufferWriterExtensions
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Stream AsStream(this IBufferWriter<byte> writer)
	{
		return null;
	}

	public static void Write<T>(this IBufferWriter<byte> writer, T value) where T : struct
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Write<T>(this IBufferWriter<T> writer, T value) where T : notnull
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Write<T>(this IBufferWriter<byte> writer, ReadOnlySpan<T> span) where T : struct
	{
	}

	private static void ThrowArgumentExceptionForEndOfBuffer()
	{
	}
}
