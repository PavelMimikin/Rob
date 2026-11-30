using System.Collections;
using System.Collections.Generic;

namespace Framework.Replication.Data.ReferenceMap
{
	public interface IReferenceMapData<TKey, TValue> : IData, IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, TValue>> where TValue : IData
	{
	}
}
