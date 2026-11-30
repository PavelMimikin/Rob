using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Framework.Core.Collections
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class ReadOnly
	{
		[System.Runtime.CompilerServices.Nullable(0)]
		public class Dictionary<TKey, TValue> : IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, TValue>>
		{
			private readonly System.Collections.Generic.Dictionary<TKey, TValue> _dictionary;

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

			IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys
			{
				get
				{
					return null;
				}
			}

			public System.Collections.Generic.Dictionary<TKey, TValue>.KeyCollection Keys
			{
				get
				{
					return null;
				}
			}

			IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values
			{
				get
				{
					return null;
				}
			}

			public System.Collections.Generic.Dictionary<TKey, TValue>.ValueCollection Values
			{
				get
				{
					return null;
				}
			}

			public Dictionary(System.Collections.Generic.Dictionary<TKey, TValue> dictionary)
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

			public System.Collections.Generic.Dictionary<TKey, TValue>.Enumerator GetEnumerator()
			{
				return default(System.Collections.Generic.Dictionary<TKey, TValue>.Enumerator);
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

		[System.Runtime.CompilerServices.Nullable(0)]
		public class HashSet<T> : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
		{
			private readonly System.Collections.Generic.HashSet<T> _hashSet;

			public int Count
			{
				get
				{
					return 0;
				}
			}

			public HashSet(System.Collections.Generic.HashSet<T> hashSet)
			{
			}

			public bool Contains(T item)
			{
				return false;
			}

			public System.Collections.Generic.HashSet<T>.Enumerator GetEnumerator()
			{
				return default(System.Collections.Generic.HashSet<T>.Enumerator);
			}

			IEnumerator<T> IEnumerable<T>.GetEnumerator()
			{
				return null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class List<T> : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>
		{
			private readonly System.Collections.Generic.List<T> _list;

			public int Count
			{
				get
				{
					return 0;
				}
			}

			public T this[int index]
			{
				get
				{
					return default(T);
				}
			}

			public List(System.Collections.Generic.List<T> list)
			{
			}

			public System.Collections.Generic.List<T>.Enumerator GetEnumerator()
			{
				return default(System.Collections.Generic.List<T>.Enumerator);
			}

			IEnumerator<T> IEnumerable<T>.GetEnumerator()
			{
				return null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}
	}
}
