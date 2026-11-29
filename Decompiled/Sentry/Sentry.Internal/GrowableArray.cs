using System;
using System.Collections;
using System.Collections.Generic;

namespace Sentry.Internal;

internal struct GrowableArray<T>(int initialSize) : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T> where T : notnull
{
	public struct GrowableArrayEnumerator : IEnumerator<T>, IEnumerator, IDisposable
	{
		private int cur = 0;

		private int end = 0;

		private T[] array = null;

		object IEnumerator.Current => null;

		public T Current => default;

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

		internal GrowableArrayEnumerator(GrowableArray<T> growableArray)
		{
		}
	}

	private T[] array = null;

	private int arrayLength = 0;

	public T this[int index]
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public int Count => 0;

	public bool Empty => false;

	public bool EmptyCapacity => false;

	public T[] UnderlyingArray => null;

	public void Reserve(int size)
	{
	}

	public void Clear()
	{
	}

	public void Add(T item)
	{
	}

	public void AddRange(IEnumerable<T> items)
	{
	}

	public void Insert(int index, T item)
	{
	}

	public void RemoveRange(int index, int count)
	{
	}

	public void Trim(int maxWaste)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public GrowableArray<T1> Foreach<T1>(Func<T, T1> func) where T1 : notnull
	{
		return default;
	}

	public bool Search<Key>(Key key, int startIndex, Func<Key, T, int> compare, ref int index) where Key : notnull
	{
		return false;
	}

	private void Realloc(int minSize)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return null;
	}
}
