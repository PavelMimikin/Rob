using System;
using System.Buffers;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommunityToolkit.HighPerformance.Buffers.Views;

namespace CommunityToolkit.HighPerformance.Buffers
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
	[IsReadOnly]
	[DebuggerTypeProxy(typeof(MemoryDebugView<>))]
	[DebuggerDisplay("{ToString(),raw}")]
	public struct SpanOwner<T>
	{
		private readonly int length;

		private readonly ArrayPool<T> pool;

		private readonly T[] array;

		[Nullable(new byte[] { 0, 1 })]
		public static SpanOwner<T> Empty
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return default(SpanOwner<T>);
			}
		}

		public int Length
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return 0;
			}
		}

		[Nullable(new byte[] { 0, 1 })]
		public Span<T> Span
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Span<T>);
			}
		}

		private SpanOwner(int length, ArrayPool<T> pool, AllocationMode mode)
		{
			this.length = 0;
			this.pool = null;
			array = null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static SpanOwner<T> Allocate(int size)
		{
			return default(SpanOwner<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static SpanOwner<T> Allocate(int size, ArrayPool<T> pool)
		{
			return default(SpanOwner<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static SpanOwner<T> Allocate(int size, AllocationMode mode)
		{
			return default(SpanOwner<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static SpanOwner<T> Allocate(int size, ArrayPool<T> pool, AllocationMode mode)
		{
			return default(SpanOwner<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ref T DangerousGetReference()
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ArraySegment<T> DangerousGetArray()
		{
			return default(ArraySegment<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Dispose()
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
