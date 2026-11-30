using System.Collections;
using System.Collections.Generic;

namespace Models.Models.DualDictionary
{
	public interface IDualDictionary<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
	{
		IEnumerable<TKey> Keys { get; }

		IEnumerable<TValue> Values { get; }

		bool ContainsKey(TKey key);

		bool ContainsValue(TValue value);

		TKey GetKey(TValue value);

		TValue GetValue(TKey key);

		bool TryGetKey(TValue value, out TKey key);

		bool TryGetValue(TKey key, out TValue value);

		void Add(TKey key, TValue value);

		bool RemoveKey(TKey key);

		bool RemoveValue(TValue value);

		void Clear();

		void UpdateKey(TKey key, TValue value);

		void UpdateValue(TValue value, TKey key);

		void ReplaceKey(TKey oldKey, TKey newKey);

		void ReplaceValue(TValue oldValue, TValue newValue);
	}
}
