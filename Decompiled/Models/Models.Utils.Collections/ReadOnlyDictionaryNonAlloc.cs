using System.Collections.Generic;

namespace Models.Utils.Collections;

public class ReadOnlyDictionaryNonAlloc<TKey, TValue>
{
	private readonly Dictionary<TKey, TValue> _dictionary;

	public int Count => 0;

	public TValue this[TKey key] => default;

	public Dictionary<TKey, TValue>.KeyCollection Keys => null;

	public Dictionary<TKey, TValue>.ValueCollection Values => null;

	public ReadOnlyDictionaryNonAlloc(Dictionary<TKey, TValue> dictionary)
	{
	}

	public bool ContainsKey(TKey key)
	{
		return false;
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		value = default;
		return false;
	}

	public Dictionary<TKey, TValue>.Enumerator GetEnumerator()
	{
		return default;
	}
}
