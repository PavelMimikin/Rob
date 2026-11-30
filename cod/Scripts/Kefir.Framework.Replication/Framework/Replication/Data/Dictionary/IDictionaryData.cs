using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Framework.Replication.Data.Dictionary
{
	public interface IDictionaryData<TKey, TValue> : IData, IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, TValue>> where TValue : IData
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		TValue Add(TKey key);

		[System.Runtime.CompilerServices.NullableContext(1)]
		bool Remove(TKey key);

		void Clear();
	}
}
