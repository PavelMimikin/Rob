using System;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Enumerables;

public readonly ref struct ReadOnlyRefEnumerable<T> where T : notnull
{
	public ref struct Enumerator
	{
		private readonly ReadOnlySpan<T> span = default;

		private readonly int step = 0;

		private int position = 0;

		public readonly ref readonly T Current
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				throw null;
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal Enumerator(ReadOnlySpan<T> span, int step)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool MoveNext()
		{
			return false;
		}
	}

	private readonly ReadOnlySpan<T> span = default;

	private readonly int step = 0;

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
	private ReadOnlyRefEnumerable(ReadOnlySpan<T> span, int step)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal ReadOnlyRefEnumerable(in T reference, int length, int step)
	{
	}

	public static ReadOnlyRefEnumerable<T> DangerousCreate(in T value, int length, int step)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Enumerator GetEnumerator()
	{
		return default;
	}

	public void CopyTo(RefEnumerable<T> destination)
	{
	}

	public bool TryCopyTo(RefEnumerable<T> destination)
	{
		return false;
	}

	public void CopyTo(Span<T> destination)
	{
	}

	public bool TryCopyTo(Span<T> destination)
	{
		return false;
	}

	public T[] ToArray()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator ReadOnlyRefEnumerable<T>(RefEnumerable<T> enumerable)
	{
		return default;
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
