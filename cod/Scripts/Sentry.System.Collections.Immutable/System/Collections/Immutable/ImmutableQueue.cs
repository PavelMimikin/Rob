using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class ImmutableQueue
	{
		public static ImmutableQueue<T> Create<T>()
		{
			return null;
		}

		public static ImmutableQueue<T> Create<T>(T item)
		{
			return null;
		}

		public static ImmutableQueue<T> CreateRange<T>(IEnumerable<T> items)
		{
			return null;
		}

		public static ImmutableQueue<T> Create<T>(params T[] items)
		{
			return null;
		}

		public static IImmutableQueue<T> Dequeue<T>(this IImmutableQueue<T> queue, out T value)
		{
			value = default(T);
			return null;
		}
	}
	[NullableContext(1)]
	[Nullable(0)]
	[DebuggerDisplay("IsEmpty = {IsEmpty}")]
	[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy<>))]
	internal sealed class ImmutableQueue<T> : IImmutableQueue<T>, IEnumerable<T>, IEnumerable
	{
		[Nullable(0)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public struct Enumerator
		{
			private readonly ImmutableQueue<T> _originalQueue;

			private ImmutableStack<T> _remainingForwardsStack;

			private ImmutableStack<T> _remainingBackwardsStack;

			public T Current
			{
				get
				{
					return default(T);
				}
			}

			internal Enumerator(ImmutableQueue<T> queue)
			{
				_originalQueue = null;
				_remainingForwardsStack = null;
				_remainingBackwardsStack = null;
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

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public static ImmutableQueue<T> Empty
		{
			get
			{
				return null;
			}
		}

		private ImmutableStack<T> BackwardsReversed
		{
			get
			{
				return null;
			}
		}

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
			return default(T);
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
			value = default(T);
			return null;
		}

		IImmutableQueue<T> IImmutableQueue<T>.Dequeue()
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
	}
}
