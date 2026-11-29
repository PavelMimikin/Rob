using System;
using System.Collections;
using System.Collections.Generic;

namespace Common.ReactCore;

public class ReactiveList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReactiveList<T>
{
	private readonly Trigger _cleared;

	private readonly Trigger<T> _removed;

	private readonly Trigger<T> _added;

	private readonly List<T> _data;

	public ITrigger Cleared => null;

	public ITrigger<T> Removed => null;

	public ITrigger<T> Added => null;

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

	public ReactiveList()
	{
	}

	public ReactiveList(int count)
	{
	}

	public void Add(T value)
	{
	}

	public bool Remove(T value)
	{
		return false;
	}

	public void RemoveAt(int index)
	{
	}

	public void Clear()
	{
	}

	public void Sort()
	{
	}

	public void Sort(IComparer<T> comparer)
	{
	}

	public void Sort(int index, int count, IComparer<T> comparer)
	{
	}

	public void Sort(Comparison<T> comparison)
	{
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
	}

	public int IndexOf(T item)
	{
		return 0;
	}

	public void Insert(int index, T item)
	{
	}

	public bool Contains(T item)
	{
		return false;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
