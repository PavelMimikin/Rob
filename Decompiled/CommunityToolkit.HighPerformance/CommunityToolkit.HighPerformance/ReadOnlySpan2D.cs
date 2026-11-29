using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommunityToolkit.HighPerformance.Enumerables;
using CommunityToolkit.HighPerformance.Memory.Views;

namespace CommunityToolkit.HighPerformance;

[DebuggerTypeProxy(typeof(MemoryDebugView2D<>))]
[DebuggerDisplay("{ToString(),raw}")]
public readonly ref struct ReadOnlySpan2D<T> where T : notnull
{
	public ref struct Enumerator
	{
		private readonly ReadOnlySpan<T> span = default;

		private readonly int width = 0;

		private readonly int stride = 0;

		private int x = 0;

		private int y = 0;

		public readonly ref readonly T Current
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				throw null;
			}
		}

		internal Enumerator(ReadOnlySpan2D<T> span)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool MoveNext()
		{
			return false;
		}
	}

	private readonly ReadOnlySpan<T> span = default;

	private readonly int width = 0;

	private readonly int stride = 0;

	public static ReadOnlySpan2D<T> Empty => default;

	public bool IsEmpty
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return false;
		}
	}

	public nint Length
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return (IntPtr)0;
		}
	}

	public int Height
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return 0;
		}
	}

	public int Width
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return 0;
		}
	}

	public ref readonly T this[int row, int column]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			throw null;
		}
	}

	public ref readonly T this[Index row, Index column]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			throw null;
		}
	}

	public ReadOnlySpan2D<T> this[Range rows, Range columns]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return default;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal ReadOnlySpan2D(in T value, int height, int width, int pitch)
	{
	}

	public unsafe ReadOnlySpan2D(void* pointer, int height, int width, int pitch)
	{
	}

	public ReadOnlySpan2D(T[] array, int height, int width)
	{
	}

	public ReadOnlySpan2D(T[] array, int offset, int height, int width, int pitch)
	{
	}

	public ReadOnlySpan2D(T[,]? array)
	{
	}

	public ReadOnlySpan2D(T[,]? array, int row, int column, int height, int width)
	{
	}

	public ReadOnlySpan2D(T[,,] array, int depth)
	{
	}

	public ReadOnlySpan2D(T[,,] array, int depth, int row, int column, int height, int width)
	{
	}

	internal ReadOnlySpan2D(ReadOnlySpan<T> span, int height, int width)
	{
	}

	internal ReadOnlySpan2D(ReadOnlySpan<T> span, int offset, int height, int width, int pitch)
	{
	}

	public static ReadOnlySpan2D<T> DangerousCreate(in T value, int height, int width, int pitch)
	{
		return default;
	}

	public void CopyTo(Span<T> destination)
	{
	}

	public void CopyTo(Span2D<T> destination)
	{
	}

	public bool TryCopyTo(Span<T> destination)
	{
		return false;
	}

	public bool TryCopyTo(Span2D<T> destination)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public ref T GetPinnableReference()
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ref T DangerousGetReference()
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ref T DangerousGetReferenceAt(int i, int j)
	{
		throw null;
	}

	public ReadOnlySpan2D<T> Slice(int row, int column, int height, int width)
	{
		return default;
	}

	public ReadOnlySpan<T> GetRowSpan(int row)
	{
		return default;
	}

	public bool TryGetSpan(out ReadOnlySpan<T> span)
	{
		span = default;
		return false;
	}

	public T[,] ToArray()
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("Equals() on Span will always throw an exception. Use == instead.")]
	public override bool Equals(object? obj)
	{
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("GetHashCode() on Span will always throw an exception.")]
	public override int GetHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}

	public static bool operator ==(ReadOnlySpan2D<T> left, ReadOnlySpan2D<T> right)
	{
		return false;
	}

	public static bool operator !=(ReadOnlySpan2D<T> left, ReadOnlySpan2D<T> right)
	{
		return false;
	}

	public static implicit operator ReadOnlySpan2D<T>(T[,]? array)
	{
		return default;
	}

	public static implicit operator ReadOnlySpan2D<T>(Span2D<T> span)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ReadOnlyRefEnumerable<T> GetRow(int row)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ReadOnlyRefEnumerable<T> GetColumn(int column)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Enumerator GetEnumerator()
	{
		return default;
	}
}
