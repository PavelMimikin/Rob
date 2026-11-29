using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.PrimitiveSerializer;
using Framework.Replication.Provider.Data;
using Framework.Replication.Visitor.Data;

namespace Framework.Replication.Data.Dictionary;

public class DictionaryData<TKey, TValue> : IDictionaryData<TKey, TValue>, IData, IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IDictionaryDataProvider<TKey, TValue> where TKey : notnull where TValue : notnull, IData
{
	[CompilerGenerated]
	private DictionaryDataProviderAddedHandler<TKey, TValue>? m_Added;

	[CompilerGenerated]
	private DictionaryDataProviderRemovedHandler<TKey>? m_Removed;

	[CompilerGenerated]
	private DictionaryDataProviderClearedHandler? m_Cleared;

	private readonly int _capacity;

	private readonly IPrimitiveSerializer<TKey> _keySerializer;

	private readonly Func<TKey, TValue> _build;

	private readonly Dictionary<TKey, TValue> _items;

	int IDictionaryDataProvider<TKey, TValue>.Capacity => 0;

	IPrimitiveSerializer<TKey> IDictionaryDataProvider<TKey, TValue>.KeySerializer => null;

	public int Count => 0;

	public TValue this[TKey key] => default;

	public Dictionary<TKey, TValue>.KeyCollection Keys => null;

	IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys => null;

	public Dictionary<TKey, TValue>.ValueCollection Values => null;

	IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values => null;

	private event DictionaryDataProviderAddedHandler<TKey, TValue>? Added
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	event DictionaryDataProviderAddedHandler<TKey, TValue> IDictionaryDataProvider<TKey, TValue>.Added
	{
		add
		{
		}
		remove
		{
		}
	}

	private event DictionaryDataProviderRemovedHandler<TKey>? Removed
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	event DictionaryDataProviderRemovedHandler<TKey> IDictionaryDataProvider<TKey, TValue>.Removed
	{
		add
		{
		}
		remove
		{
		}
	}

	private event DictionaryDataProviderClearedHandler? Cleared
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	event DictionaryDataProviderClearedHandler IDictionaryDataProvider<TKey, TValue>.Cleared
	{
		add
		{
		}
		remove
		{
		}
	}

	public DictionaryData(int capacity, IPrimitiveSerializer<TKey> keySerializer, Func<TKey, TValue> build)
	{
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

	public TValue Add(TKey key)
	{
		return default;
	}

	public bool Remove(TKey key)
	{
		return false;
	}

	public void Clear()
	{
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

	public Dictionary<TKey, TValue>.Enumerator GetEnumerator()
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
