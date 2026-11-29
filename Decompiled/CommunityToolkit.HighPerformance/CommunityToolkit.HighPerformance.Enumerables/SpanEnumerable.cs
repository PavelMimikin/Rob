using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Enumerables;

[EditorBrowsable(EditorBrowsableState.Never)]
public ref struct SpanEnumerable<T>(Span<T> span)
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public readonly ref struct Item(ref T value, int index)
	{
		private readonly Span<T> span = default;

		public ref T Value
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
	}

	private readonly Span<T> span = default;

	private int index = 0;

	public readonly Item Current
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return default;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly SpanEnumerable<T> GetEnumerator()
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool MoveNext()
	{
		return false;
	}
}
