using System.Collections.Generic;
using System.Diagnostics;

namespace System.Collections.Immutable;

internal abstract class KeysOrValuesCollectionAccessor<TKey, TValue, T> : ICollection<T>, IEnumerable<T>, IEnumerable, ICollection where TKey : notnull where TValue : notnull where T : notnull
{
	private readonly IImmutableDictionary<TKey, TValue> _dictionary;

	private readonly IEnumerable<T> _keysOrValues;

	public bool IsReadOnly => false;

	public int Count => 0;

	protected IImmutableDictionary<TKey, TValue> Dictionary => null;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	bool ICollection.IsSynchronized => false;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	object ICollection.SyncRoot => null;

	protected KeysOrValuesCollectionAccessor(IImmutableDictionary<TKey, TValue> dictionary, IEnumerable<T> keysOrValues)
	{
	}

	public void Add(T item)
	{
	}

	public void Clear()
	{
	}

	public abstract bool Contains(T item);

	public void CopyTo(T[] array, int arrayIndex)
	{
	}

	public bool Remove(T item)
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

	void ICollection.CopyTo(Array array, int arrayIndex)
	{
	}
}
