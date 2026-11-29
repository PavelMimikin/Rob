using System;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Enumerables;

public readonly ref struct RefEnumerable<T> where T : notnull
{
	public ref struct Enumerator
	{
		private readonly Span<T> span = default;

		private readonly int step = 0;

		private int position = 0;

		public readonly ref T Current
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				throw null;
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal Enumerator(Span<T> span, int step)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool MoveNext()
		{
			return false;
		}
	}

	internal readonly Span<T> Span = default;

	internal readonly int Step = 0;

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
	}

	public static RefEnumerable<T> DangerousCreate(ref T value, int length, int step)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Enumerator GetEnumerator()
	{
		return default;
	}

	public void Clear()
	{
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

	internal void CopyFrom(ReadOnlySpan<T> source)
	{
	}

	public bool TryCopyFrom(ReadOnlySpan<T> source)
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
