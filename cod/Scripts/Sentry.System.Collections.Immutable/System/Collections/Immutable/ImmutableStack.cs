using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class ImmutableStack
	{
		public static ImmutableStack<T> Create<T>()
		{
			return null;
		}

		public static ImmutableStack<T> Create<T>(T item)
		{
			return null;
		}

		public static ImmutableStack<T> CreateRange<T>(IEnumerable<T> items)
		{
			return null;
		}

		public static ImmutableStack<T> Create<T>(params T[] items)
		{
			return null;
		}

		public static IImmutableStack<T> Pop<T>(this IImmutableStack<T> stack, out T value)
		{
			value = default(T);
			return null;
		}
	}
	[NullableContext(1)]
	[Nullable(0)]
	[DebuggerDisplay("IsEmpty = {IsEmpty}; Top = {_head}")]
	[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy<>))]
	internal sealed class ImmutableStack<T> : IImmutableStack<T>, IEnumerable<T>, IEnumerable
	{
		[Nullable(0)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public struct Enumerator
		{
			private readonly ImmutableStack<T> _originalStack;

			private ImmutableStack<T> _remainingStack;

			public T Current
			{
				get
				{
					return default(T);
				}
			}

			internal Enumerator(ImmutableStack<T> stack)
			{
				_originalStack = null;
				_remainingStack = null;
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

			public T Current
			{
				get
				{
					return default(T);
				}
			}

			object IEnumerator.Current
			{
				get
				{
					return null;
				}
			}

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

		public static ImmutableStack<T> Empty
		{
			get
			{
				return null;
			}
		}

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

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
			return default(T);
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
			value = default(T);
			return null;
		}

		IImmutableStack<T> IImmutableStack<T>.Pop()
		{
			return null;
		}

		[NullableContext(0)]
		public Enumerator GetEnumerator()
		{
			return default(Enumerator);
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
}
