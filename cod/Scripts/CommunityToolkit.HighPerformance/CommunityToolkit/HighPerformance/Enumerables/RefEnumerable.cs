using System;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Enumerables
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
	[IsReadOnly]
	public struct RefEnumerable<T>
	{
		[Nullable(0)]
		[IsByRefLike]
		[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
		public struct Enumerator
		{
			[Nullable(new byte[] { 0, 1 })]
			private readonly Span<T> span;

			private readonly int step;

			private int position;

			public ref T Current
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				[IsReadOnly]
				get
				{
					throw null;
				}
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal Enumerator([Nullable(new byte[] { 0, 1 })] Span<T> span, int step)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				//IL_000a: Unknown result type (might be due to invalid IL or missing references)
				this.span = default(Span<T>);
				this.step = 0;
				position = 0;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool MoveNext()
			{
				return false;
			}
		}

		[Nullable(new byte[] { 0, 1 })]
		internal readonly Span<T> Span;

		internal readonly int Step;

		public int Length
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return 0;
			}
		}

		public ref T this[int index]
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				throw null;
			}
		}

		public ref T this[Index index]
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				throw null;
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal RefEnumerable(ref T reference, int length, int step)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			Span = default(Span<T>);
			Step = 0;
		}

		public static RefEnumerable<T> DangerousCreate(ref T value, int length, int step)
		{
			return default(RefEnumerable<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(0)]
		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
		}

		public void Clear()
		{
		}

		public void CopyTo([Nullable(new byte[] { 0, 1 })] RefEnumerable<T> destination)
		{
		}

		public bool TryCopyTo([Nullable(new byte[] { 0, 1 })] RefEnumerable<T> destination)
		{
			return false;
		}

		public void CopyTo([Nullable(new byte[] { 0, 1 })] Span<T> destination)
		{
		}

		public bool TryCopyTo([Nullable(new byte[] { 0, 1 })] Span<T> destination)
		{
			return false;
		}

		internal void CopyFrom([Nullable(new byte[] { 0, 1 })] ReadOnlySpan<T> source)
		{
		}

		public bool TryCopyFrom([Nullable(new byte[] { 0, 1 })] ReadOnlySpan<T> source)
		{
			return false;
		}

		public void Fill(T value)
		{
		}

		public T[] ToArray()
		{
			return null;
		}

		private static void ThrowArgumentOutOfRangeExceptionForLength()
		{
		}

		private static void ThrowArgumentOutOfRangeExceptionForStep()
		{
		}

		private static void ThrowArgumentExceptionForDestinationTooShort()
		{
		}
	}
}
