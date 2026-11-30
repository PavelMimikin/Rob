using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class ThreadsafeCounterDictionary<TKey> : IReadOnlyDictionary<TKey, int>, IEnumerable<KeyValuePair<TKey, int>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, int>>
	{
		[NullableContext(0)]
		private class CounterItem
		{
			private int _value;

			public int Value
			{
				get
				{
					return 0;
				}
			}

			public void Add(int quantity)
			{
			}

			public void Increment()
			{
			}

			public int ReadAndReset()
			{
				return 0;
			}
		}

		[Nullable(new byte[] { 1, 1, 1, 0 })]
		private readonly ConcurrentDictionary<TKey, CounterItem> _items;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public int this[TKey key]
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

		public IEnumerable<int> Values
		{
			get
			{
				return null;
			}
		}

		public void Add(TKey key, int quantity)
		{
		}

		public void Increment(TKey key)
		{
		}

		public int ReadAndReset(TKey key)
		{
			return 0;
		}

		public IReadOnlyDictionary<TKey, int> ReadAllAndReset()
		{
			return null;
		}

		public IEnumerator<KeyValuePair<TKey, int>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public bool ContainsKey(TKey key)
		{
			return false;
		}

		public bool TryGetValue(TKey key, out int value)
		{
			value = default(int);
			return false;
		}
	}
}
