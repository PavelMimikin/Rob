using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Enumerables
{
	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct ReadOnlySpanEnumerable<T>
	{
		[NullableContext(1)]
		[Nullable(0)]
		[IsByRefLike]
		[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
		[IsReadOnly]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public struct Item
		{
			[Nullable(new byte[] { 0, 1 })]
			private readonly ReadOnlySpan<T> span;

			public ref readonly T Value
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					throw null;
				}
			}

			public int Index
			{
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				get
				{
					return 0;
				}
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public Item(ref T value, int index)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				//IL_000a: Unknown result type (might be due to invalid IL or missing references)
				span = default(ReadOnlySpan<T>);
			}
		}

		[Nullable(new byte[] { 0, 1 })]
		private readonly ReadOnlySpan<T> span;

		private int index;

		public Item Current
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[IsReadOnly]
			get
			{
				return default(Item);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ReadOnlySpanEnumerable([Nullable(new byte[] { 0, 1 })] ReadOnlySpan<T> span)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			this.span = default(ReadOnlySpan<T>);
			index = 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		public ReadOnlySpanEnumerable<T> GetEnumerator()
		{
			return default(ReadOnlySpanEnumerable<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool MoveNext()
		{
			return false;
		}
	}
}
