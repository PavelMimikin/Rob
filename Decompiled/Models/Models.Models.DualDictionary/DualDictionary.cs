using System.Collections;
using System.Collections.Generic;

namespace Models.Models.DualDictionary;

public class DualDictionary<TKey, TValue> : IDualDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	private readonly Dictionary<TKey, TValue> _keyToValue;

	private readonly Dictionary<TValue, TKey> _valueToKey;

	public IEnumerable<TKey> Keys => null;

	public IEnumerable<TValue> Values => null;

	public bool ContainsKey(TKey key)
	{
		return false;
	}

	public bool ContainsValue(TValue value)
	{
		return false;
	}

	public TKey GetKey(TValue value)
	{
		return default;
	}

	public TValue GetValue(TKey key)
	{
		return default;
	}

	public bool TryGetKey(TValue value, out TKey key)
	{
		key = default;
		return false;
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		value = default;
		return false;
	}

	public void Add(TKey key, TValue value)
	{
	}

	public bool RemoveKey(TKey key)
	{
		return false;
	}

	public bool RemoveValue(TValue value)
	{
		return false;
	}

	public void Clear()
	{
	}

	public void UpdateKey(TKey key, TValue value)
	{
	}

	public void UpdateValue(TValue value, TKey key)
	{
	}

	public void ReplaceKey(TKey oldKey, TKey newKey)
	{
	}

	public void ReplaceValue(TValue oldValue, TValue newValue)
	{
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
