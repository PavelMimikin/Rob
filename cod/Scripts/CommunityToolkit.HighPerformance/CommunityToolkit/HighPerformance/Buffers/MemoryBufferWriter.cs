using System;
using System.Buffers;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommunityToolkit.HighPerformance.Buffers.Views;

namespace CommunityToolkit.HighPerformance.Buffers
{
	[DebuggerTypeProxy(typeof(MemoryDebugView<>))]
	[DebuggerDisplay("{ToString(),raw}")]
	public sealed class MemoryBufferWriter<T> : IBuffer<T>, IBufferWriter<T>
	{
		[Nullable(new byte[] { 0, 1 })]
		private readonly Memory<T> memory;

		private int index;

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

		public MemoryBufferWriter([Nullable(new byte[] { 0, 1 })] Memory<T> memory)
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
		private void ValidateSizeHint(int sizeHint)
		{
		}

		[NullableContext(1)]
		public override string ToString()
		{
			return null;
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

		private static void ThrowArgumentExceptionForCapacityExceeded()
		{
		}
	}
}
