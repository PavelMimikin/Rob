using System.Collections;
using System.Collections.Generic;

namespace Framework.Replication.Data.Dictionary;

public interface IDictionaryData<TKey, TValue> : IData, IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, TValue>> where TValue : IData
{
	TValue Add(TKey key);

	bool Remove(TKey key);

	void Clear();
}
