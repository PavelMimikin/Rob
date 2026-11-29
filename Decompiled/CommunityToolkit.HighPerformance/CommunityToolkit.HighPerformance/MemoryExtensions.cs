using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance;

public static class MemoryExtensions
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Memory2D<T?> AsMemory2D<T>(this Memory<T> memory, int height, int width)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Memory2D<T?> AsMemory2D<T>(this Memory<T> memory, int offset, int height, int width, int pitch)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Memory<byte> AsBytes<T>(this Memory<T> memory) where T : struct
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Memory<TTo> Cast<TFrom, TTo>(this Memory<TFrom> memory) where TFrom : struct where TTo : struct
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Stream AsStream(this Memory<byte> memory)
	{
		return null;
	}
}
