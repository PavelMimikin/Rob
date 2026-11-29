using System;
using System.Runtime.CompilerServices;
using CommunityToolkit.HighPerformance.Enumerables;

namespace CommunityToolkit.HighPerformance;

public static class ReadOnlySpanExtensions
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ref T DangerousGetReference<T>(this ReadOnlySpan<T> span) where T : notnull
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ref T DangerousGetReferenceAt<T>(this ReadOnlySpan<T> span, int i) where T : notnull
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ref T DangerousGetReferenceAt<T>(this ReadOnlySpan<T> span, nint i) where T : notnull
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ref T DangerousGetLookupReferenceAt<T>(this ReadOnlySpan<T> span, int i) where T : notnull
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ReadOnlySpan2D<T?> AsSpan2D<T>(this ReadOnlySpan<T> span, int height, int width)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ReadOnlySpan2D<T?> AsSpan2D<T>(this ReadOnlySpan<T> span, int offset, int height, int width, int pitch)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int IndexOf<T>(this ReadOnlySpan<T> span, ref readonly T value) where T : notnull
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int Count<T>(this ReadOnlySpan<T> span, T value) where T : notnull, IEquatable<T>
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ReadOnlySpan<byte> AsBytes<T>(this ReadOnlySpan<T> span) where T : struct
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ReadOnlySpan<TTo> Cast<TFrom, TTo>(this ReadOnlySpan<TFrom> span) where TFrom : struct where TTo : struct
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ReadOnlySpanEnumerable<T?> Enumerate<T>(this ReadOnlySpan<T> span)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ReadOnlySpanTokenizer<T> Tokenize<T>(this ReadOnlySpan<T> span, T separator) where T : notnull, IEquatable<T>
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int GetDjb2HashCode<T>(this ReadOnlySpan<T> span) where T : notnull
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void CopyTo<T>(this ReadOnlySpan<T> span, RefEnumerable<T> destination)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool TryCopyTo<T>(this ReadOnlySpan<T> span, RefEnumerable<T> destination)
	{
		return false;
	}
}
