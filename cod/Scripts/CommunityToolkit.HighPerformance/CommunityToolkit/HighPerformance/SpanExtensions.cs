using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommunityToolkit.HighPerformance.Enumerables;

namespace CommunityToolkit.HighPerformance
{
	[NullableContext(1)]
	[Nullable(0)]
	public static class SpanExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T DangerousGetReference<T>([Nullable(new byte[] { 0, 1 })] this Span<T> span)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T DangerousGetReferenceAt<T>([Nullable(new byte[] { 0, 1 })] this Span<T> span, int i)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T DangerousGetReferenceAt<T>([Nullable(new byte[] { 0, 1 })] this Span<T> span, [System.Runtime.CompilerServices.NativeInteger] IntPtr i)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static Span2D<T> AsSpan2D<T>([Nullable(new byte[] { 0, 1 })] this Span<T> span, int height, int width)
		{
			return default(Span2D<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static Span2D<T> AsSpan2D<T>([Nullable(new byte[] { 0, 1 })] this Span<T> span, int offset, int height, int width, int pitch)
		{
			return default(Span2D<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(0)]
		public static Span<byte> AsBytes<T>(this Span<T> span) where T : struct
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<byte>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(0)]
		public static Span<TTo> Cast<TFrom, TTo>(this Span<TFrom> span) where TFrom : struct where TTo : struct
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<TTo>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int IndexOf<T>([Nullable(new byte[] { 0, 1 })] this Span<T> span, [In][RequiresLocation] ref T value)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Count<T>([Nullable(new byte[] { 0, 1 })] this Span<T> span, T value) where T : IEquatable<T>
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static SpanEnumerable<T> Enumerate<T>([Nullable(new byte[] { 0, 1 })] this Span<T> span)
		{
			return default(SpanEnumerable<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static SpanTokenizer<T> Tokenize<T>([Nullable(new byte[] { 0, 1 })] this Span<T> span, T separator) where T : IEquatable<T>
		{
			return default(SpanTokenizer<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int GetDjb2HashCode<T>([Nullable(new byte[] { 0, 1 })] this Span<T> span)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static void CopyTo<T>([Nullable(new byte[] { 0, 1 })] this Span<T> span, [Nullable(new byte[] { 0, 1 })] RefEnumerable<T> destination)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static bool TryCopyTo<T>([Nullable(new byte[] { 0, 1 })] this Span<T> span, [Nullable(new byte[] { 0, 1 })] RefEnumerable<T> destination)
		{
			return false;
		}
	}
}
