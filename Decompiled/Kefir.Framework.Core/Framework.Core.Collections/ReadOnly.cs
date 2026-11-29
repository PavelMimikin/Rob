using System.Collections;
using System.Collections.Generic;

namespace Framework.Core.Collections;

public abstract class ReadOnly
{
	public class Dictionary<TKey, TValue> : IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, TValue>> where TKey : notnull where TValue : notnull
	{
		private readonly System.Collections.Generic.Dictionary<TKey, TValue> _dictionary;

		public int Count => 0;

		public TValue this[TKey key] => default;

		IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys => null;

		public System.Collections.Generic.Dictionary<TKey, TValue>.KeyCollection Keys => null;

		IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values => null;

		public System.Collections.Generic.Dictionary<TKey, TValue>.ValueCollection Values => null;

		public Dictionary(System.Collections.Generic.Dictionary<TKey, TValue> dictionary)
		{
		}

		public bool ContainsKey(TKey key)
		{
			return false;
		}

		public bool TryGetValue(TKey key, out TValue value)
		{
			value = default;
			return false;
		}

		public System.Collections.Generic.Dictionary<TKey, TValue>.Enumerator GetEnumerator()
		{
			return default;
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

	public class HashSet<T> : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable where T : notnull
	{
		private readonly System.Collections.Generic.HashSet<T> _hashSet;

		public int Count => 0;

		public HashSet(System.Collections.Generic.HashSet<T> hashSet)
		{
		}

		public bool Contains(T item)
		{
			return false;
		}

		public System.Collections.Generic.HashSet<T>.Enumerator GetEnumerator()
		{
			return default;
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

	public class List<T> : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T> where T : notnull
	{
		private readonly System.Collections.Generic.List<T> _list;

		public int Count => 0;

		public T this[int index] => default;

		public List(System.Collections.Generic.List<T> list)
		{
		}

		public System.Collections.Generic.List<T>.Enumerator GetEnumerator()
		{
			return default;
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
