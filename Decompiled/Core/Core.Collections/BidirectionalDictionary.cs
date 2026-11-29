using System.Collections.Generic;

namespace Core.Collections;

public class BidirectionalDictionary<TKey, TValue>
{
	private readonly Dictionary<TKey, TValue> _forward;

	private readonly Dictionary<TValue, TKey> _reversed;

	public int Count => 0;

	public IEnumerable<TKey> Keys => null;

	public IEnumerable<TValue> Values => null;

	public void Add(TKey key, TValue value)
	{
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		value = default;
		return false;
	}

	public bool TryGetValue(TValue value, out TKey key)
	{
		key = default;
		return false;
	}

	public bool Remove(TKey key)
	{
		return false;
	}

	public bool Remove(TValue value)
	{
		return false;
	}

	public void Clear()
	{
	}
}
