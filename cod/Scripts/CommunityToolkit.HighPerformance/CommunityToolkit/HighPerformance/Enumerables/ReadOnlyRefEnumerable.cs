using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CommunityToolkit.HighPerformance.Enumerables
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
	[IsReadOnly]
	public struct ReadOnlyRefEnumerable<T>
	{
		[Nullable(0)]
		[IsByRefLike]
		[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
		public struct Enumerator
		{
			[Nullable(new byte[] { 0, 1 })]
			private readonly ReadOnlySpan<T> span;

			private readonly int step;

			private int position;

			public ref readonly T Current
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				[IsReadOnly]
				get
				{
					throw null;
				}
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal Enumerator([Nullable(new byte[] { 0, 1 })] ReadOnlySpan<T> span, int step)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				//IL_000a: Unknown result type (might be due to invalid IL or missing references)
				this.span = default(ReadOnlySpan<T>);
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
		private readonly ReadOnlySpan<T> span;

		private readonly int step;

		public int Length
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return 0;
			}
		}

		public ref readonly T this[int index]
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				throw null;
			}
		}

		public ref readonly T this[Index index]
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				throw null;
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private ReadOnlyRefEnumerable([Nullable(new byte[] { 0, 1 })] ReadOnlySpan<T> span, int step)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			this.span = default(ReadOnlySpan<T>);
			this.step = 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal ReadOnlyRefEnumerable([In][IsReadOnly] ref T reference, int length, int step)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			span = default(ReadOnlySpan<T>);
			this.step = 0;
		}

		public static ReadOnlyRefEnumerable<T> DangerousCreate([In][IsReadOnly] ref T value, int length, int step)
		{
			return default(ReadOnlyRefEnumerable<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(0)]
		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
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

		public T[] ToArray()
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static implicit operator ReadOnlyRefEnumerable<T>([Nullable(new byte[] { 0, 1 })] RefEnumerable<T> enumerable)
		{
			return default(ReadOnlyRefEnumerable<T>);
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
