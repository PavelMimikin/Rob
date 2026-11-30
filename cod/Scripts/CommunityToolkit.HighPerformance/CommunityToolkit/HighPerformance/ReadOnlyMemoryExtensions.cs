using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance
{
	public static class ReadOnlyMemoryExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static ReadOnlyMemory2D<T> AsMemory2D<T>([Nullable(new byte[] { 0, 1 })] this ReadOnlyMemory<T> memory, int height, int width)
		{
			return default(ReadOnlyMemory2D<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static ReadOnlyMemory2D<T> AsMemory2D<T>([Nullable(new byte[] { 0, 1 })] this ReadOnlyMemory<T> memory, int offset, int height, int width, int pitch)
		{
			return default(ReadOnlyMemory2D<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ReadOnlyMemory<byte> AsBytes<T>(this ReadOnlyMemory<T> memory) where T : struct
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlyMemory<byte>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ReadOnlyMemory<TTo> Cast<TFrom, TTo>(this ReadOnlyMemory<TFrom> memory) where TFrom : struct where TTo : struct
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlyMemory<TTo>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Stream AsStream(this ReadOnlyMemory<byte> memory)
		{
			return null;
		}
	}
}
