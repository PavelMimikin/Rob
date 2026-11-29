using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Collection;

namespace Framework.Replication.Provider.DataObserver.Set;

public readonly struct Items<T>(RefList<ObservedNode<T>> items, int last, int sinceTick) : IEnumerable<T>, IEnumerable
{
	public struct Enumerator(RefList<ObservedNode<T>> items, int first, int count) : IEnumerator<T>, IEnumerator, IDisposable
	{
		private readonly RefList<ObservedNode<T>> _items = null;

		private int _index = 0;

		private int _remaining = 0;

		public T Current { get; private set; } = default;

		object? IEnumerator.Current => null;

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
	}

	private readonly RefList<ObservedNode<T>> _items = null;

	private readonly int _first = 0;

	public readonly int Count = 0;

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
