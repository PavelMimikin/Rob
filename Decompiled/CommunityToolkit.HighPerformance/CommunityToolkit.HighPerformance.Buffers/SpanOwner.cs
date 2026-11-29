using System;
using System.Buffers;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommunityToolkit.HighPerformance.Buffers.Views;

namespace CommunityToolkit.HighPerformance.Buffers;

[DebuggerTypeProxy(typeof(MemoryDebugView<>))]
[DebuggerDisplay("{ToString(),raw}")]
public readonly ref struct SpanOwner<T> where T : notnull
{
	private readonly int length = 0;

	private readonly ArrayPool<T> pool = null;

	private readonly T[] array = null;

	public static SpanOwner<T> Empty
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return default;
		}
	}

	public int Length
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return 0;
		}
	}

	public Span<T> Span
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return default;
		}
	}

	private SpanOwner(int length, ArrayPool<T> pool, AllocationMode mode)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static SpanOwner<T> Allocate(int size)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static SpanOwner<T> Allocate(int size, ArrayPool<T> pool)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static SpanOwner<T> Allocate(int size, AllocationMode mode)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static SpanOwner<T> Allocate(int size, ArrayPool<T> pool, AllocationMode mode)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ref T DangerousGetReference()
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ArraySegment<T> DangerousGetArray()
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Dispose()
	{
	}

	public override string ToString()
	{
		return null;
	}
}
