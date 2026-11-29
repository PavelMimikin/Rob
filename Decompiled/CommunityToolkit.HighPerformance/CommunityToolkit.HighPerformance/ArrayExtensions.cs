using System;
using System.Runtime.CompilerServices;
using CommunityToolkit.HighPerformance.Enumerables;

namespace CommunityToolkit.HighPerformance;

public static class ArrayExtensions
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ref T DangerousGetReference<T>(this T[] array) where T : notnull
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ref T DangerousGetReferenceAt<T>(this T[] array, int i) where T : notnull
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int Count<T>(this T[] array, T value) where T : notnull, IEquatable<T>
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static SpanEnumerable<T> Enumerate<T>(this T[] array) where T : notnull
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static SpanTokenizer<T> Tokenize<T>(this T[] array, T separator) where T : notnull, IEquatable<T>
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int GetDjb2HashCode<T>(this T[] array) where T : notnull
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsCovariant<T>(this T[] array) where T : notnull
	{
		return false;
	}

	private static void ThrowOverflowException()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ref T DangerousGetReference<T>(this T[,] array) where T : notnull
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ref T DangerousGetReferenceAt<T>(this T[,] array, int i, int j) where T : notnull
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static RefEnumerable<T> GetRow<T>(this T[,] array, int row) where T : notnull
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static RefEnumerable<T> GetColumn<T>(this T[,] array, int column) where T : notnull
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Span2D<T?> AsSpan2D<T>(this T[,]? array)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Span2D<T?> AsSpan2D<T>(this T[,]? array, int row, int column, int height, int width)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Memory2D<T?> AsMemory2D<T>(this T[,]? array)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Memory2D<T?> AsMemory2D<T>(this T[,]? array, int row, int column, int height, int width)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Span<T> GetRowSpan<T>(this T[,] array, int row) where T : notnull
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Memory<T> GetRowMemory<T>(this T[,] array, int row) where T : notnull
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Memory<T?> AsMemory<T>(this T[,]? array)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Span<T?> AsSpan<T>(this T[,]? array)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int Count<T>(this T[,] array, T value) where T : notnull, IEquatable<T>
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int GetDjb2HashCode<T>(this T[,] array) where T : notnull
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsCovariant<T>(this T[,] array) where T : notnull
	{
		return false;
	}

	private static void ThrowArrayTypeMismatchException()
	{
	}

	private static void ThrowArgumentOutOfRangeExceptionForRow()
	{
	}

	private static void ThrowArgumentOutOfRangeExceptionForColumn()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ref T DangerousGetReference<T>(this T[,,] array) where T : notnull
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ref T DangerousGetReferenceAt<T>(this T[,,] array, int i, int j, int k) where T : notnull
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Memory<T?> AsMemory<T>(this T[,,]? array)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Span<T?> AsSpan<T>(this T[,,]? array)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Span<T> AsSpan<T>(this T[,,] array, int depth) where T : notnull
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Memory<T> AsMemory<T>(this T[,,] array, int depth) where T : notnull
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Span2D<T> AsSpan2D<T>(this T[,,] array, int depth) where T : notnull
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Memory2D<T> AsMemory2D<T>(this T[,,] array, int depth) where T : notnull
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int Count<T>(this T[,,] array, T value) where T : notnull, IEquatable<T>
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int GetDjb2HashCode<T>(this T[,,] array) where T : notnull
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsCovariant<T>(this T[,,] array) where T : notnull
	{
		return false;
	}

	private static void ThrowArgumentOutOfRangeExceptionForDepth()
	{
	}
}
