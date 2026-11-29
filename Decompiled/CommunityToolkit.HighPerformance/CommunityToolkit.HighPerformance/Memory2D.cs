using System;
using System.Buffers;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommunityToolkit.HighPerformance.Memory.Views;

namespace CommunityToolkit.HighPerformance;

[DebuggerTypeProxy(typeof(MemoryDebugView2D<>))]
[DebuggerDisplay("{ToString(),raw}")]
public readonly struct Memory2D<T> : IEquatable<Memory2D<T>> where T : notnull
{
	private readonly object? instance = null;

	private readonly nint offset = 0;

	private readonly int height = 0;

	private readonly int width = 0;

	private readonly int pitch = 0;

	public static Memory2D<T> Empty => default;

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

	public Span2D<T> Span
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return default;
		}
	}

	public Memory2D<T> this[Range rows, Range columns]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return default;
		}
	}

	public Memory2D(T[] array, int height, int width)
	{
	}

	public Memory2D(T[] array, int offset, int height, int width, int pitch)
	{
	}

	public Memory2D(T[,]? array)
	{
	}

	public Memory2D(T[,]? array, int row, int column, int height, int width)
	{
	}

	public Memory2D(T[,,] array, int depth)
	{
	}

	public Memory2D(T[,,] array, int depth, int row, int column, int height, int width)
	{
	}

	public Memory2D(MemoryManager<T> memoryManager, int height, int width)
	{
	}

	public Memory2D(MemoryManager<T> memoryManager, int offset, int height, int width, int pitch)
	{
	}

	internal Memory2D(Memory<T> memory, int height, int width)
	{
	}

	internal Memory2D(Memory<T> memory, int offset, int height, int width, int pitch)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private Memory2D(object instance, IntPtr offset, int height, int width, int pitch)
	{
	}

	public static Memory2D<T> DangerousCreate(object instance, ref T value, int height, int width, int pitch)
	{
		return default;
	}

	public Memory2D<T> Slice(int row, int column, int height, int width)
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

	public bool TryGetMemory(out Memory<T> memory)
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

	public bool Equals(Memory2D<T> other)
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

	public static implicit operator Memory2D<T>(T[,]? array)
	{
		return default;
	}
}
