using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Framework.Replication.Enumerable;
using Framework.Replication.Provider.Data;
using Framework.Replication.Visitor.Data;

namespace Framework.Replication.Data.ReferenceMap;

public class ReferenceMapData<TKey, TValue> : IReferenceMapData<TKey, TValue>, IData, IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, ICompositeDataProvider<TValue> where TKey : notnull, IEnumItem where TValue : notnull, IData
{
	private readonly List<string> _keys;

	private readonly List<TValue> _items;

	private readonly IEnum<TKey> _enum;

	public TValue this[TKey key] => default;

	public int Count => 0;

	IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys => null;

	public Enumerable<TKey, EnumEnumerator<TKey>> Keys => default;

	IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values => null;

	public Enumerable<TValue, List<TValue>.Enumerator> Values => default;

	TValue ICompositeDataProvider<TValue>.this[int index] => default;

	public ReferenceMapData(IEnum<TKey> @enum, Func<TKey, TValue> build)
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

	private bool ContainsIndex(int index)
	{
		return false;
	}

	string ICompositeDataProvider<TValue>.GetKey(int index)
	{
		return null;
	}

	public TOut Visit<TIn, TOut>(IInOutDataVisitor<TIn, TOut> visitor, TIn arg) where TIn : notnull where TOut : notnull
	{
		return default;
	}

	public void Visit<TIn>(IInDataVisitor<TIn> visitor, TIn arg) where TIn : notnull
	{
	}

	public TOut Visit<TOut>(IOutDataVisitor<TOut> visitor) where TOut : notnull
	{
		return default;
	}

	public ReferenceMapDataEnumerator<TKey, TValue> GetEnumerator()
	{
		return default;
	}

	IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
