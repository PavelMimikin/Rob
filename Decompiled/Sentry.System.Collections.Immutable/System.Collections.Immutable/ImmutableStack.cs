using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;

namespace System.Collections.Immutable;

internal static class ImmutableStack
{
	public static ImmutableStack<T> Create<T>() where T : notnull
	{
		return null;
	}

	public static ImmutableStack<T> Create<T>(T item) where T : notnull
	{
		return null;
	}

	public static ImmutableStack<T> CreateRange<T>(IEnumerable<T> items) where T : notnull
	{
		return null;
	}

	public static ImmutableStack<T> Create<T>(params T[] items) where T : notnull
	{
		return null;
	}

	public static IImmutableStack<T> Pop<T>(this IImmutableStack<T> stack, out T value) where T : notnull
	{
		value = default;
		return null;
	}
}
[DebuggerDisplay("IsEmpty = {IsEmpty}; Top = {_head}")]
[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy<>))]
internal sealed class ImmutableStack<T> : IImmutableStack<T>, IEnumerable<T>, IEnumerable where T : notnull
{
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public struct Enumerator
	{
		private readonly ImmutableStack<T> _originalStack = null;

		private ImmutableStack<T> _remainingStack = null;

		public T Current => default;

		internal Enumerator(ImmutableStack<T> stack)
		{
		}

		public bool MoveNext()
		{
			return false;
		}
	}

	private class EnumeratorObject : IEnumerator<T>, IEnumerator, IDisposable
	{
		private readonly ImmutableStack<T> _originalStack;

		private ImmutableStack<T> _remainingStack;

		private bool _disposed;

		public T Current => default;

		object IEnumerator.Current => null;

		internal EnumeratorObject(ImmutableStack<T> stack)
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

	private static readonly ImmutableStack<T> s_EmptyField;

	private readonly T _head;

	private readonly ImmutableStack<T> _tail;

	public static ImmutableStack<T> Empty => null;

	public bool IsEmpty => false;

	private ImmutableStack()
	{
	}

	private ImmutableStack(T head, ImmutableStack<T> tail)
	{
	}

	public ImmutableStack<T> Clear()
	{
		return null;
	}

	IImmutableStack<T> IImmutableStack<T>.Clear()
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

	public ImmutableStack<T> Push(T value)
	{
		return null;
	}

	IImmutableStack<T> IImmutableStack<T>.Push(T value)
	{
		return null;
	}

	public ImmutableStack<T> Pop()
	{
		return null;
	}

	public ImmutableStack<T> Pop(out T value)
	{
		value = default;
		return null;
	}

	IImmutableStack<T> IImmutableStack<T>.Pop()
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

	internal ImmutableStack<T> Reverse()
	{
		return null;
	}
}
