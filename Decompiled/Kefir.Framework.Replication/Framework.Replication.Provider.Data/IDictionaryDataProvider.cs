using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Framework.Replication.Data;
using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Provider.Data;

public interface IDictionaryDataProvider<TKey, TValue> where TKey : notnull where TValue : notnull, IData
{
	int Capacity { get; }

	int Count { get; }

	Dictionary<TKey, TValue>.KeyCollection Keys { get; }

	IPrimitiveSerializer<TKey> KeySerializer { get; }

	event DictionaryDataProviderAddedHandler<TKey, TValue> Added;

	event DictionaryDataProviderRemovedHandler<TKey> Removed;

	event DictionaryDataProviderClearedHandler Cleared;

	bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value);

	TValue Add(TKey key);

	bool Remove(TKey key);

	Dictionary<TKey, TValue>.Enumerator GetEnumerator();
}
