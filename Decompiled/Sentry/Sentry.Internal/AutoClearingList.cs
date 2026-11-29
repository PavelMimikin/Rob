using System.Collections;
using System.Collections.Generic;

namespace Sentry.Internal;

internal class AutoClearingList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable where T : notnull
{
	private readonly IList<T> _list;

	private bool _clearOnNextAdd;

	public int Count => 0;

	public bool IsReadOnly => false;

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

	public AutoClearingList(IEnumerable<T> initialItems, bool clearOnNextAdd)
	{
	}

	public void Add(T item)
	{
	}

	public IEnumerator<T> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public void Clear()
	{
	}

	public bool Contains(T item)
	{
		return false;
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
	}

	public bool Remove(T item)
	{
		return false;
	}

	public int IndexOf(T item)
	{
		return 0;
	}

	public void Insert(int index, T item)
	{
	}

	public void RemoveAt(int index)
	{
	}
}
