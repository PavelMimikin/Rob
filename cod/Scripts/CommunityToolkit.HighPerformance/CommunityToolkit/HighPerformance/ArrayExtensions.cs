using System;
using System.Runtime.CompilerServices;
using CommunityToolkit.HighPerformance.Enumerables;

namespace CommunityToolkit.HighPerformance
{
	[NullableContext(1)]
	[Nullable(0)]
	public static class ArrayExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T DangerousGetReference<T>(this T[] array)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T DangerousGetReferenceAt<T>(this T[] array, int i)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Count<T>(this T[] array, T value) where T : IEquatable<T>
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static SpanEnumerable<T> Enumerate<T>(this T[] array)
		{
			return default(SpanEnumerable<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static SpanTokenizer<T> Tokenize<T>(this T[] array, T separator) where T : IEquatable<T>
		{
			return default(SpanTokenizer<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int GetDjb2HashCode<T>(this T[] array)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsCovariant<T>(this T[] array)
		{
			return false;
		}

		private static void ThrowOverflowException()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T DangerousGetReference<T>(this T[,] array)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T DangerousGetReferenceAt<T>(this T[,] array, int i, int j)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static RefEnumerable<T> GetRow<T>(this T[,] array, int row)
		{
			return default(RefEnumerable<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static RefEnumerable<T> GetColumn<T>(this T[,] array, int column)
		{
			return default(RefEnumerable<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static Span2D<T> AsSpan2D<T>([Nullable(new byte[] { 2, 1 })] this T[,] array)
		{
			return default(Span2D<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static Span2D<T> AsSpan2D<T>([Nullable(new byte[] { 2, 1 })] this T[,] array, int row, int column, int height, int width)
		{
			return default(Span2D<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static Memory2D<T> AsMemory2D<T>([Nullable(new byte[] { 2, 1 })] this T[,] array)
		{
			return default(Memory2D<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static Memory2D<T> AsMemory2D<T>([Nullable(new byte[] { 2, 1 })] this T[,] array, int row, int column, int height, int width)
		{
			return default(Memory2D<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Span<T> GetRowSpan<T>(this T[,] array, int row)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Memory<T> GetRowMemory<T>(this T[,] array, int row)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Memory<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static Memory<T> AsMemory<T>([Nullable(new byte[] { 2, 1 })] this T[,] array)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Memory<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static Span<T> AsSpan<T>([Nullable(new byte[] { 2, 1 })] this T[,] array)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Count<T>(this T[,] array, T value) where T : IEquatable<T>
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int GetDjb2HashCode<T>(this T[,] array)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsCovariant<T>(this T[,] array)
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
		public static ref T DangerousGetReference<T>(this T[,,] array)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T DangerousGetReferenceAt<T>(this T[,,] array, int i, int j, int k)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static Memory<T> AsMemory<T>([Nullable(new byte[] { 2, 1 })] this T[,,] array)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Memory<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static Span<T> AsSpan<T>([Nullable(new byte[] { 2, 1 })] this T[,,] array)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Span<T> AsSpan<T>(this T[,,] array, int depth)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Memory<T> AsMemory<T>(this T[,,] array, int depth)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Memory<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Span2D<T> AsSpan2D<T>(this T[,,] array, int depth)
		{
			return default(Span2D<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Memory2D<T> AsMemory2D<T>(this T[,,] array, int depth)
		{
			return default(Memory2D<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Count<T>(this T[,,] array, T value) where T : IEquatable<T>
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int GetDjb2HashCode<T>(this T[,,] array)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsCovariant<T>(this T[,,] array)
		{
			return false;
		}

		private static void ThrowArgumentOutOfRangeExceptionForDepth()
		{
		}
	}
}
