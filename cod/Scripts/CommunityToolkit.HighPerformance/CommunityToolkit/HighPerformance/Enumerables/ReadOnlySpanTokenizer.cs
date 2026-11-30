using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Enumerables
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct ReadOnlySpanTokenizer<T> where T : IEquatable<T>
	{
		[Nullable(new byte[] { 0, 1 })]
		private readonly ReadOnlySpan<T> span;

		private readonly T separator;

		private int start;

		private int end;

		[Nullable(new byte[] { 0, 1 })]
		public ReadOnlySpan<T> Current
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[IsReadOnly]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlySpan<T>);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ReadOnlySpanTokenizer([Nullable(new byte[] { 0, 1 })] ReadOnlySpan<T> span, T separator)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			this.span = default(ReadOnlySpan<T>);
			this.separator = default(T);
			start = 0;
			end = 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		public ReadOnlySpanTokenizer<T> GetEnumerator()
		{
			return default(ReadOnlySpanTokenizer<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool MoveNext()
		{
			return false;
		}
	}
}
