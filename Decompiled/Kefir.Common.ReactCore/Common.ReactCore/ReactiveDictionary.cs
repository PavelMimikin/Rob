using System.Collections;
using System.Collections.Generic;

namespace Common.ReactCore;

public class ReactiveDictionary<TKey, TValue> : IReactiveDictionary<TKey, TValue>, IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>
{
	private readonly Trigger<TKey, TValue> _added;

	private readonly Trigger<TKey, TValue> _removed;

	private readonly Dictionary<TKey, TValue> _dictionary;

	public ITrigger<TKey, TValue> Added => null;

	public ITrigger<TKey, TValue> Removed => null;

	public Dictionary<TKey, TValue>.KeyCollection Keys => null;

	public Dictionary<TKey, TValue>.ValueCollection Values => null;

	public bool IsReadOnly => false;

	public int Count => 0;

	public TValue this[TKey key]
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	ICollection<TValue> IDictionary<TKey, TValue>.Values => null;

	IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys => null;

	ICollection<TKey> IDictionary<TKey, TValue>.Keys => null;

	IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values => null;

	public void Add(KeyValuePair<TKey, TValue> item)
	{
	}

	public void Add(TKey key, TValue value)
	{
	}

	public bool TryAdd(TKey key, TValue value)
	{
		return false;
	}

	public bool Remove(KeyValuePair<TKey, TValue> item)
	{
		return false;
	}

	public bool Remove(TKey key)
	{
		return false;
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		value = default;
		return false;
	}

	public bool ContainsKey(TKey key)
	{
		return false;
	}

	public void Clear()
	{
	}

	void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> item)
	{
		return false;
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
