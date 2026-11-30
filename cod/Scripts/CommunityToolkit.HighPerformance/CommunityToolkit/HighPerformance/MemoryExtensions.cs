using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance
{
	public static class MemoryExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static Memory2D<T> AsMemory2D<T>([Nullable(new byte[] { 0, 1 })] this Memory<T> memory, int height, int width)
		{
			return default(Memory2D<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(2)]
		public static Memory2D<T> AsMemory2D<T>([Nullable(new byte[] { 0, 1 })] this Memory<T> memory, int offset, int height, int width, int pitch)
		{
			return default(Memory2D<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Memory<byte> AsBytes<T>(this Memory<T> memory) where T : struct
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Memory<byte>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Memory<TTo> Cast<TFrom, TTo>(this Memory<TFrom> memory) where TFrom : struct where TTo : struct
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Memory<TTo>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Stream AsStream(this Memory<byte> memory)
		{
			return null;
		}
	}
}
