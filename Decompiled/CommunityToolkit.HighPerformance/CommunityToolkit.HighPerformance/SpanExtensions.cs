using System;
using System.Runtime.CompilerServices;
using CommunityToolkit.HighPerformance.Enumerables;

namespace CommunityToolkit.HighPerformance;

public static class SpanExtensions
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ref T DangerousGetReference<T>(this Span<T> span) where T : notnull
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ref T DangerousGetReferenceAt<T>(this Span<T> span, int i) where T : notnull
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ref T DangerousGetReferenceAt<T>(this Span<T> span, nint i) where T : notnull
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Span2D<T?> AsSpan2D<T>(this Span<T> span, int height, int width)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Span2D<T?> AsSpan2D<T>(this Span<T> span, int offset, int height, int width, int pitch)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Span<byte> AsBytes<T>(this Span<T> span) where T : struct
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Span<TTo> Cast<TFrom, TTo>(this Span<TFrom> span) where TFrom : struct where TTo : struct
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int IndexOf<T>(this Span<T> span, ref readonly T value) where T : notnull
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int Count<T>(this Span<T> span, T value) where T : notnull, IEquatable<T>
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static SpanEnumerable<T?> Enumerate<T>(this Span<T> span)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static SpanTokenizer<T> Tokenize<T>(this Span<T> span, T separator) where T : notnull, IEquatable<T>
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int GetDjb2HashCode<T>(this Span<T> span) where T : notnull
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void CopyTo<T>(this Span<T> span, RefEnumerable<T> destination)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool TryCopyTo<T>(this Span<T> span, RefEnumerable<T> destination)
	{
		return false;
	}
}
