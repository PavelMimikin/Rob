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
	public sealed class MemoryOwner<T> : IMemoryOwner<T>, IDisposable
	{
		private readonly int start;

		private readonly int length;

		private readonly ArrayPool<T> pool;

		[Nullable(new byte[] { 2, 1 })]
		private T[] array;

		public static MemoryOwner<T> Empty
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return null;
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
		public Memory<T> Memory
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Memory<T>);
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

		private MemoryOwner(int length, ArrayPool<T> pool, AllocationMode mode)
		{
		}

		private MemoryOwner(int start, int length, ArrayPool<T> pool, T[] array)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MemoryOwner<T> Allocate(int size)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MemoryOwner<T> Allocate(int size, ArrayPool<T> pool)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MemoryOwner<T> Allocate(int size, AllocationMode mode)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MemoryOwner<T> Allocate(int size, ArrayPool<T> pool, AllocationMode mode)
		{
			return null;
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

		public MemoryOwner<T> Slice(int start, int length)
		{
			return null;
		}

		public void Dispose()
		{
		}

		public override string ToString()
		{
			return null;
		}

		private static void ThrowObjectDisposedException()
		{
		}

		private static void ThrowInvalidOffsetException()
		{
		}

		private static void ThrowInvalidLengthException()
		{
		}
	}
}
