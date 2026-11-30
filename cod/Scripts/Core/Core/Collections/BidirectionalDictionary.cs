using System.Collections.Generic;

namespace Core.Collections
{
	public class BidirectionalDictionary<TKey, TValue>
	{
		private readonly Dictionary<TKey, TValue> _forward;

		private readonly Dictionary<TValue, TKey> _reversed;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public IEnumerable<TKey> Keys
		{
			get
			{
				return null;
			}
		}

		public IEnumerable<TValue> Values
		{
			get
			{
				return null;
			}
		}

		public void Add(TKey key, TValue value)
		{
		}

		public bool TryGetValue(TKey key, out TValue value)
		{
			value = default(TValue);
			return false;
		}

		public bool TryGetValue(TValue value, out TKey key)
		{
			key = default(TKey);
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
}
