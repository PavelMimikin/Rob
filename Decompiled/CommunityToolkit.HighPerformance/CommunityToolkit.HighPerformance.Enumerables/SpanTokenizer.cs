using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Enumerables;

[EditorBrowsable(EditorBrowsableState.Never)]
public ref struct SpanTokenizer<T>(Span<T> span, T separator) where T : notnull, IEquatable<T>
{
	private readonly Span<T> span = default;

	private readonly T separator = default;

	private int start = 0;

	private int end = 0;

	public readonly Span<T> Current
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return default;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly SpanTokenizer<T> GetEnumerator()
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool MoveNext()
	{
		return false;
	}
}
