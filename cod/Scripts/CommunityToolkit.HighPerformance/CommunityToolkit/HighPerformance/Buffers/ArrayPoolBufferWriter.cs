using System;
using System.Buffers;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommunityToolkit.HighPerformance.Buffers.Views;

namespace CommunityToolkit.HighPerformance.Buffers
{
	[NullableContext(1)]
	[Nullable(0)]
	[DebuggerTypeProxy(typeof(MemoryDebugView<>))]
	[DebuggerDisplay("{ToString(),raw}")]
	public sealed class ArrayPoolBufferWriter<T> : IBuffer<T>, IBufferWriter<T>, IMemoryOwner<T>, IDisposable
	{
		private const int DefaultInitialBufferSize = 256;

		private readonly ArrayPool<T> pool;

		[Nullable(new byte[] { 2, 1 })]
		private T[] array;

		private int index;

		[Nullable(new byte[] { 0, 1 })]
		Memory<T> IMemoryOwner<T>.Memory
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Memory<T>);
			}
		}

		[Nullable(new byte[] { 0, 1 })]
		public ReadOnlyMemory<T> WrittenMemory
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlyMemory<T>);
			}
		}

		[Nullable(new byte[] { 0, 1 })]
		public ReadOnlySpan<T> WrittenSpan
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlySpan<T>);
			}
		}

		public int WrittenCount
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return 0;
			}
		}

		public int Capacity
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return 0;
			}
		}

		public int FreeCapacity
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return 0;
			}
		}

		public ArrayPoolBufferWriter()
		{
		}

		public ArrayPoolBufferWriter(ArrayPool<T> pool)
		{
		}

		public ArrayPoolBufferWriter(int initialCapacity)
		{
		}

		public ArrayPoolBufferWriter(ArrayPool<T> pool, int initialCapacity)
		{
		}

		public void Clear()
		{
		}

		public void Advance(int count)
		{
		}

		public Memory<T> GetMemory(int sizeHint = 0)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Memory<T>);
		}

		public Span<T> GetSpan(int sizeHint = 0)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ArraySegment<T> DangerousGetArray()
		{
			return default(ArraySegment<T>);
		}

		public void Dispose()
		{
		}

		public override string ToString()
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void CheckBufferAndEnsureCapacity(int sizeHint)
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void ResizeBuffer(int sizeHint)
		{
		}

		private static void ThrowArgumentOutOfRangeExceptionForNegativeCount()
		{
		}

		private static void ThrowArgumentOutOfRangeExceptionForNegativeSizeHint()
		{
		}

		private static void ThrowArgumentExceptionForAdvancedTooFar()
		{
		}

		private static void ThrowObjectDisposedException()
		{
		}
	}
}
