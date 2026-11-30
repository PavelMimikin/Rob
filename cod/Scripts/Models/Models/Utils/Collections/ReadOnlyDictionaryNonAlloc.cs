using System.Collections.Generic;

namespace Models.Utils.Collections
{
	public class ReadOnlyDictionaryNonAlloc<TKey, TValue>
	{
		private readonly Dictionary<TKey, TValue> _dictionary;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public TValue this[TKey key]
		{
			get
			{
				return default(TValue);
			}
		}

		public Dictionary<TKey, TValue>.KeyCollection Keys
		{
			get
			{
				return null;
			}
		}

		public Dictionary<TKey, TValue>.ValueCollection Values
		{
			get
			{
				return null;
			}
		}

		public ReadOnlyDictionaryNonAlloc(Dictionary<TKey, TValue> dictionary)
		{
		}

		public bool ContainsKey(TKey key)
		{
			return false;
		}

		public bool TryGetValue(TKey key, out TValue value)
		{
			value = default(TValue);
			return false;
		}

		public Dictionary<TKey, TValue>.Enumerator GetEnumerator()
		{
			return default(Dictionary<TKey, TValue>.Enumerator);
		}
	}
}
