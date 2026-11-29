using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance;

public static class ReadOnlyMemoryExtensions
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ReadOnlyMemory2D<T?> AsMemory2D<T>(this ReadOnlyMemory<T> memory, int height, int width)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ReadOnlyMemory2D<T?> AsMemory2D<T>(this ReadOnlyMemory<T> memory, int offset, int height, int width, int pitch)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ReadOnlyMemory<byte> AsBytes<T>(this ReadOnlyMemory<T> memory) where T : struct
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ReadOnlyMemory<TTo> Cast<TFrom, TTo>(this ReadOnlyMemory<TFrom> memory) where TFrom : struct where TTo : struct
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Stream AsStream(this ReadOnlyMemory<byte> memory)
	{
		return null;
	}
}
