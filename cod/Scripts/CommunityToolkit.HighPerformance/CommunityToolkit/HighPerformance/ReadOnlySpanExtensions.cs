using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommunityToolkit.HighPerformance.Enumerables;

namespace CommunityToolkit.HighPerformance
{
	[NullableContext(1)]
	[Nullable(0)]
	public static class ReadOnlySpanExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T DangerousGetReference<T>([Nullable(new byte[] { 0, 1 })] this ReadOnlySpan<T> span)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T DangerousGetReferenceAt<T>([Nullable(new byte[] { 0, 1 })] this ReadOnlySpan<T> span, int i)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T DangerousGetReferenceAt<T>([Nullable(new byte[] { 0, 1 })] this ReadOnlySpan<T> span, [System.Runtime.CompilerServices.NativeInteger] IntPtr i)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T DangerousGetLookupReferenceAt<T>([Nullable(new byte[] { 0, 1 })] this ReadOnlySpan<T> span, int i)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static ReadOnlySpan2D<T> AsSpan2D<T>([Nullable(new byte[] { 0, 1 })] this ReadOnlySpan<T> span, int height, int width)
		{
			return default(ReadOnlySpan2D<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static ReadOnlySpan2D<T> AsSpan2D<T>([Nullable(new byte[] { 0, 1 })] this ReadOnlySpan<T> span, int offset, int height, int width, int pitch)
		{
			return default(ReadOnlySpan2D<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int IndexOf<T>([Nullable(new byte[] { 0, 1 })] this ReadOnlySpan<T> span, [In][RequiresLocation] ref T value)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Count<T>([Nullable(new byte[] { 0, 1 })] this ReadOnlySpan<T> span, T value) where T : IEquatable<T>
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(0)]
		public static ReadOnlySpan<byte> AsBytes<T>(this ReadOnlySpan<T> span) where T : struct
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<byte>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(0)]
		public static ReadOnlySpan<TTo> Cast<TFrom, TTo>(this ReadOnlySpan<TFrom> span) where TFrom : struct where TTo : struct
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<TTo>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static ReadOnlySpanEnumerable<T> Enumerate<T>([Nullable(new byte[] { 0, 1 })] this ReadOnlySpan<T> span)
		{
			return default(ReadOnlySpanEnumerable<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ReadOnlySpanTokenizer<T> Tokenize<T>([Nullable(new byte[] { 0, 1 })] this ReadOnlySpan<T> span, T separator) where T : IEquatable<T>
		{
			return default(ReadOnlySpanTokenizer<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int GetDjb2HashCode<T>([Nullable(new byte[] { 0, 1 })] this ReadOnlySpan<T> span)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static void CopyTo<T>([Nullable(new byte[] { 0, 1 })] this ReadOnlySpan<T> span, [Nullable(new byte[] { 0, 1 })] RefEnumerable<T> destination)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static bool TryCopyTo<T>([Nullable(new byte[] { 0, 1 })] this ReadOnlySpan<T> span, [Nullable(new byte[] { 0, 1 })] RefEnumerable<T> destination)
		{
			return false;
		}
	}
}
