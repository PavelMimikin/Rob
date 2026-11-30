using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

[CompilerGenerated]
internal sealed class _003C_003Ez__ReadOnlySingleElementList<T> : IEnumerable, ICollection, IList, IEnumerable<T>, IReadOnlyCollection<T>, IReadOnlyList<T>, ICollection<T>, IList<T>
{
	[CompilerGenerated]
	private readonly T _item;

	int ICollection.Count
	{
		get
		{
			return 0;
		}
	}

	bool ICollection.IsSynchronized
	{
		get
		{
			return false;
		}
	}

	object ICollection.SyncRoot
	{
		get
		{
			return null;
		}
	}

	object IList.this[int index]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	bool IList.IsFixedSize
	{
		get
		{
			return false;
		}
	}

	bool IList.IsReadOnly
	{
		get
		{
			return false;
		}
	}

	int IReadOnlyCollection<T>.Count
	{
		get
		{
			return 0;
		}
	}

	T IReadOnlyList<T>.this[int index]
	{
		get
		{
			return default(T);
		}
	}

	int ICollection<T>.Count
	{
		get
		{
			return 0;
		}
	}

	bool ICollection<T>.IsReadOnly
	{
		get
		{
			return false;
		}
	}

	T IList<T>.this[int index]
	{
		get
		{
			return default(T);
		}
		set
		{
		}
	}

	public _003C_003Ez__ReadOnlySingleElementList(T item)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	void ICollection.CopyTo(Array array, int index)
	{
	}

	int IList.Add(object value)
	{
		return 0;
	}

	void IList.Clear()
	{
	}

	bool IList.Contains(object value)
	{
		return false;
	}

	int IList.IndexOf(object value)
	{
		return 0;
	}

	void IList.Insert(int index, object value)
	{
	}

	void IList.Remove(object value)
	{
	}

	void IList.RemoveAt(int index)
	{
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return null;
	}

	void ICollection<T>.Add(T item)
	{
	}

	void ICollection<T>.Clear()
	{
	}

	bool ICollection<T>.Contains(T item)
	{
		return false;
	}

	void ICollection<T>.CopyTo(T[] array, int arrayIndex)
	{
	}

	bool ICollection<T>.Remove(T item)
	{
		return false;
	}

	int IList<T>.IndexOf(T item)
	{
		return 0;
	}

	void IList<T>.Insert(int index, T item)
	{
	}

	void IList<T>.RemoveAt(int index)
	{
	}
}
