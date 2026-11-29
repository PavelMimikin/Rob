using System;
using System.Buffers;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommunityToolkit.HighPerformance.Memory.Views;

namespace CommunityToolkit.HighPerformance;

[DebuggerTypeProxy(typeof(MemoryDebugView2D<>))]
[DebuggerDisplay("{ToString(),raw}")]
public readonly struct ReadOnlyMemory2D<T> : IEquatable<ReadOnlyMemory2D<T>> where T : notnull
{
	private readonly object? instance = null;

	private readonly nint offset = 0;

	private readonly int height = 0;

	private readonly int width = 0;

	private readonly int pitch = 0;

	public static ReadOnlyMemory2D<T> Empty => default;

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

	public ReadOnlySpan2D<T> Span
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return default;
		}
	}

	public ReadOnlyMemory2D<T> this[Range rows, Range columns]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return default;
		}
	}

	public ReadOnlyMemory2D(string text, int height, int width)
	{
	}

	public ReadOnlyMemory2D(string text, int offset, int height, int width, int pitch)
	{
	}

	public ReadOnlyMemory2D(T[] array, int height, int width)
	{
	}

	public ReadOnlyMemory2D(T[] array, int offset, int height, int width, int pitch)
	{
	}

	public ReadOnlyMemory2D(T[,]? array)
	{
	}

	public ReadOnlyMemory2D(T[,]? array, int row, int column, int height, int width)
	{
	}

	public ReadOnlyMemory2D(T[,,] array, int depth)
	{
	}

	public ReadOnlyMemory2D(T[,,] array, int depth, int row, int column, int height, int width)
	{
	}

	public ReadOnlyMemory2D(MemoryManager<T> memoryManager, int height, int width)
	{
	}

	public ReadOnlyMemory2D(MemoryManager<T> memoryManager, int offset, int height, int width, int pitch)
	{
	}

	internal ReadOnlyMemory2D(ReadOnlyMemory<T> memory, int height, int width)
	{
	}

	internal ReadOnlyMemory2D(ReadOnlyMemory<T> memory, int offset, int height, int width, int pitch)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private ReadOnlyMemory2D(object instance, IntPtr offset, int height, int width, int pitch)
	{
	}

	public static ReadOnlyMemory2D<T> DangerousCreate(object instance, ref T value, int height, int width, int pitch)
	{
		return default;
	}

	public ReadOnlyMemory2D<T> Slice(int row, int column, int height, int width)
	{
		return default;
	}

	public void CopyTo(Memory<T> destination)
	{
	}

	public bool TryCopyTo(Memory<T> destination)
	{
		return false;
	}

	public void CopyTo(Memory2D<T> destination)
	{
	}

	public bool TryCopyTo(Memory2D<T> destination)
	{
		return false;
	}

	public MemoryHandle Pin()
	{
		return default;
	}

	public bool TryGetMemory(out ReadOnlyMemory<T> memory)
	{
		memory = default;
		return false;
	}

	public T[,] ToArray()
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(ReadOnlyMemory2D<T> other)
	{
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override int GetHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}

	public static implicit operator ReadOnlyMemory2D<T>(T[,]? array)
	{
		return default;
	}

	public static implicit operator ReadOnlyMemory2D<T>(Memory2D<T> memory)
	{
		return default;
	}
}
