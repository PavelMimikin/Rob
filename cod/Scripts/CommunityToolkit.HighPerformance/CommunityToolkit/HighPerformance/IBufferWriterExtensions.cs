using System;
using System.Buffers;
using System.IO;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance
{
	public static class IBufferWriterExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(1)]
		public static Stream AsStream(this IBufferWriter<byte> writer)
		{
			return null;
		}

		public static void Write<T>([Nullable(1)] this IBufferWriter<byte> writer, T value) where T : struct
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(1)]
		public static void Write<T>(this IBufferWriter<T> writer, T value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Write<T>([Nullable(1)] this IBufferWriter<byte> writer, ReadOnlySpan<T> span) where T : struct
		{
		}

		private static void ThrowArgumentExceptionForEndOfBuffer()
		{
		}
	}
}
