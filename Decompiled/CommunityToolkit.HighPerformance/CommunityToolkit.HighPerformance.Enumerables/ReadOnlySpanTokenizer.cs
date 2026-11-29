using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Enumerables;

[EditorBrowsable(EditorBrowsableState.Never)]
public ref struct ReadOnlySpanTokenizer<T>(ReadOnlySpan<T> span, T separator) where T : notnull, IEquatable<T>
{
	private readonly ReadOnlySpan<T> span = default;

	private readonly T separator = default;

	private int start = 0;

	private int end = 0;

	public readonly ReadOnlySpan<T> Current
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return default;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly ReadOnlySpanTokenizer<T> GetEnumerator()
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool MoveNext()
	{
		return false;
	}
}
