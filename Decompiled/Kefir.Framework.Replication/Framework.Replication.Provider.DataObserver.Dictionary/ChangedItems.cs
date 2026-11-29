using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Replication.DataObserver;

namespace Framework.Replication.Provider.DataObserver.Dictionary;

public readonly struct ChangedItems<T>(ObservedNode<T>? last, int sinceTick) : IEnumerable<KeyValuePair<T, IDataObserverNode>>, IEnumerable
{
	public struct Enumerator(ObservedNode<T>? node, int count) : IEnumerator<KeyValuePair<T, IDataObserverNode>>, IEnumerator, IDisposable
	{
		private ObservedNode<T>? _node = null;

		private int _remaining = 0;

		public KeyValuePair<T, IDataObserverNode> Current { get; private set; } = default;

		object IEnumerator.Current => null;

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

	private readonly ObservedNode<T>? _first = null;

	public readonly int Count = 0;

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<KeyValuePair<T, IDataObserverNode>> IEnumerable<KeyValuePair<T, IDataObserverNode>>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
