using System.Collections;
using System.Collections.Generic;

namespace Common.ReactCore
{
	public interface IReactiveDictionary<TKey, TValue> : IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>
	{
		ITrigger<TKey, TValue> Added { get; }

		ITrigger<TKey, TValue> Removed { get; }
	}
}
