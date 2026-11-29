using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;

namespace System.Collections.Immutable;

internal static class ImmutableQueue
{
	public static ImmutableQueue<T> Create<T>() where T : notnull
	{
		return null;
	}

	public static ImmutableQueue<T> Create<T>(T item) where T : notnull
	{
		return null;
	}

	public static ImmutableQueue<T> CreateRange<T>(IEnumerable<T> items) where T : notnull
	{
		return null;
	}

	public static ImmutableQueue<T> Create<T>(params T[] items) where T : notnull
	{
		return null;
	}

	public static IImmutableQueue<T> Dequeue<T>(this IImmutableQueue<T> queue, out T value) where T : notnull
	{
		value = default;
		return null;
	}
}
[DebuggerDisplay("IsEmpty = {IsEmpty}")]
[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy<>))]
internal sealed class ImmutableQueue<T> : IImmutableQueue<T>, IEnumerable<T>, IEnumerable where T : notnull
{
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public struct Enumerator
	{
		private readonly ImmutableQueue<T> _originalQueue = null;

		private ImmutableStack<T> _remainingForwardsStack = null;

		private ImmutableStack<T> _remainingBackwardsStack = null;

		public T Current => default;

		internal Enumerator(ImmutableQueue<T> queue)
		{
		}

		public bool MoveNext()
		{
			return false;
		}
	}

	private class EnumeratorObject : IEnumerator<T>, IEnumerator, IDisposable
	{
		private readonly ImmutableQueue<T> _originalQueue;

		private ImmutableStack<T> _remainingForwardsStack;

		private ImmutableStack<T> _remainingBackwardsStack;

		private bool _disposed;

		public T Current => default;

		object IEnumerator.Current => null;

		internal EnumeratorObject(ImmutableQueue<T> queue)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}

		public void Dispose()
		{
		}

		private void ThrowIfDisposed()
		{
		}
	}

	private static readonly ImmutableQueue<T> s_EmptyField;

	private readonly ImmutableStack<T> _backwards;

	private readonly ImmutableStack<T> _forwards;

	private ImmutableStack<T> _backwardsReversed;

	public bool IsEmpty => false;

	public static ImmutableQueue<T> Empty => null;

	private ImmutableStack<T> BackwardsReversed => null;

	internal ImmutableQueue(ImmutableStack<T> forwards, ImmutableStack<T> backwards)
	{
	}

	public ImmutableQueue<T> Clear()
	{
		return null;
	}

	IImmutableQueue<T> IImmutableQueue<T>.Clear()
	{
		return null;
	}

	public T Peek()
	{
		return default;
	}

	public ref T PeekRef()
	{
		throw null;
	}

	public ImmutableQueue<T> Enqueue(T value)
	{
		return null;
	}

	IImmutableQueue<T> IImmutableQueue<T>.Enqueue(T value)
	{
		return null;
	}

	public ImmutableQueue<T> Dequeue()
	{
		return null;
	}

	public ImmutableQueue<T> Dequeue(out T value)
	{
		value = default;
		return null;
	}

	IImmutableQueue<T> IImmutableQueue<T>.Dequeue()
	{
		return null;
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
