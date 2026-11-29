using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Collection;

namespace Framework.Replication.Provider.DataObserver.Dictionary;

public readonly struct RemovedKeys<T>(IndexedQueue<RemovedKey<T>> removed, int sinceTick) : IEnumerable<T>, IEnumerable
{
	public struct Enumerator(IndexedQueue<RemovedKey<T>> removed, int index, int end) : IEnumerator<T>, IEnumerator, IDisposable
	{
		private readonly IndexedQueue<RemovedKey<T>> _removed = null;

		private readonly int _end = 0;

		private int _index = 0;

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

	private readonly IndexedQueue<RemovedKey<T>> _removed = null;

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
