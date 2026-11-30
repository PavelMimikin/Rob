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
	public struct SpanTokenizer<T> where T : IEquatable<T>
	{
		[Nullable(new byte[] { 0, 1 })]
		private readonly Span<T> span;

		private readonly T separator;

		private int start;

		private int end;

		[Nullable(new byte[] { 0, 1 })]
		public Span<T> Current
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[IsReadOnly]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Span<T>);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public SpanTokenizer([Nullable(new byte[] { 0, 1 })] Span<T> span, T separator)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			this.span = default(Span<T>);
			this.separator = default(T);
			start = 0;
			end = 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		public SpanTokenizer<T> GetEnumerator()
		{
			return default(SpanTokenizer<T>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool MoveNext()
		{
			return false;
		}
	}
}
