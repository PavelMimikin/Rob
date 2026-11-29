using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Collections.Generic;

[DebuggerTypeProxy(typeof(IDictionaryDebugView<, >))]
[DebuggerDisplay("Count = {Count}")]
internal sealed class OrderedDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IDictionary, ICollection, IList<KeyValuePair<TKey, TValue>>, IReadOnlyList<KeyValuePair<TKey, TValue>>, IList
{
	private struct Entry
	{
		public int Next;

		public uint HashCode;

		public TKey Key;

		public TValue Value;
	}

	[StructLayout(LayoutKind.Auto)]
	public struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable, IDictionaryEnumerator
	{
		private readonly OrderedDictionary<TKey, TValue> _dictionary = null;

		private readonly int _version = 0;

		private readonly bool _useDictionaryEntry = false;

		private int _index = 0;

		public KeyValuePair<TKey, TValue> Current { get; private set; } = default;

		readonly object IEnumerator.Current => null;

		readonly DictionaryEntry IDictionaryEnumerator.Entry => default;

		readonly object IDictionaryEnumerator.Key => null;

		readonly object IDictionaryEnumerator.Value => null;

		internal Enumerator(OrderedDictionary<TKey, TValue> dictionary, bool useDictionaryEntry)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		void IEnumerator.Reset()
		{
		}

		readonly void IDisposable.Dispose()
		{
		}
	}

	[DebuggerTypeProxy(typeof(ICollectionDebugView<>))]
	[DebuggerDisplay("Count = {Count}")]
	public sealed class KeyCollection : IList<TKey>, ICollection<TKey>, IEnumerable<TKey>, IEnumerable, IReadOnlyList<TKey>, IReadOnlyCollection<TKey>, IList, ICollection
	{
		public struct Enumerator : IEnumerator<TKey>, IEnumerator, IDisposable
		{
			private OrderedDictionary<TKey, TValue>.Enumerator _enumerator = default;

			public TKey Current => default;

			object IEnumerator.Current => null;

			internal Enumerator(OrderedDictionary<TKey, TValue> dictionary)
			{
			}

			public bool MoveNext()
			{
				return false;
			}

			void IEnumerator.Reset()
			{
			}

			readonly void IDisposable.Dispose()
			{
			}
		}

		private readonly OrderedDictionary<TKey, TValue> _dictionary;

		public int Count => 0;

		bool ICollection<TKey>.IsReadOnly => false;

		bool IList.IsReadOnly => false;

		bool IList.IsFixedSize => false;

		bool ICollection.IsSynchronized => false;

		object ICollection.SyncRoot => null;

		TKey IList<TKey>.this[int index]
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		object IList.this[int index]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		TKey IReadOnlyList<TKey>.this[int index] => default;

		internal KeyCollection(OrderedDictionary<TKey, TValue> dictionary)
		{
		}

		public bool Contains(TKey key)
		{
			return false;
		}

		bool IList.Contains(object value)
		{
			return false;
		}

		public void CopyTo(TKey[] array, int arrayIndex)
		{
		}

		void ICollection.CopyTo(Array array, int index)
		{
		}

		public Enumerator GetEnumerator()
		{
			return default;
		}

		IEnumerator<TKey> IEnumerable<TKey>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		int IList<TKey>.IndexOf(TKey item)
		{
			return 0;
		}

		void ICollection<TKey>.Add(TKey item)
		{
		}

		void ICollection<TKey>.Clear()
		{
		}

		void IList<TKey>.Insert(int index, TKey item)
		{
		}

		bool ICollection<TKey>.Remove(TKey item)
		{
			return false;
		}

		void IList<TKey>.RemoveAt(int index)
		{
		}

		int IList.Add(object value)
		{
			return 0;
		}

		void IList.Clear()
		{
		}

		int IList.IndexOf(object value)
		{
			return 0;
		}

		void IList.Insert(int index, object value)
		{
		}

		void IList.Remove(object value)
		{
		}

		void IList.RemoveAt(int index)
		{
		}
	}

	[DebuggerTypeProxy(typeof(ICollectionDebugView<>))]
	[DebuggerDisplay("Count = {Count}")]
	public sealed class ValueCollection : IList<TValue>, ICollection<TValue>, IEnumerable<TValue>, IEnumerable, IReadOnlyList<TValue>, IReadOnlyCollection<TValue>, IList, ICollection
	{
		public struct Enumerator : IEnumerator<TValue>, IEnumerator, IDisposable
		{
			private OrderedDictionary<TKey, TValue>.Enumerator _enumerator = default;

			public TValue Current => default;

			object IEnumerator.Current => null;

			internal Enumerator(OrderedDictionary<TKey, TValue> dictionary)
			{
			}

			public bool MoveNext()
			{
				return false;
			}

			void IEnumerator.Reset()
			{
			}

			readonly void IDisposable.Dispose()
			{
			}
		}

		private readonly OrderedDictionary<TKey, TValue> _dictionary;

		public int Count => 0;

		bool ICollection<TValue>.IsReadOnly => false;

		bool IList.IsReadOnly => false;

		bool IList.IsFixedSize => false;

		bool ICollection.IsSynchronized => false;

		object ICollection.SyncRoot => null;

		TValue IList<TValue>.this[int index]
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		TValue IReadOnlyList<TValue>.this[int index] => default;

		object IList.this[int index]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal ValueCollection(OrderedDictionary<TKey, TValue> dictionary)
		{
		}

		public void CopyTo(TValue[] array, int arrayIndex)
		{
		}

		public Enumerator GetEnumerator()
		{
			return default;
		}

		bool ICollection<TValue>.Contains(TValue item)
		{
			return false;
		}

		IEnumerator<TValue> IEnumerable<TValue>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		int IList<TValue>.IndexOf(TValue item)
		{
			return 0;
		}

		void ICollection<TValue>.Add(TValue item)
		{
		}

		void ICollection<TValue>.Clear()
		{
		}

		void IList<TValue>.Insert(int index, TValue item)
		{
		}

		bool ICollection<TValue>.Remove(TValue item)
		{
			return false;
		}

		void IList<TValue>.RemoveAt(int index)
		{
		}

		int IList.Add(object value)
		{
			return 0;
		}

		void IList.Clear()
		{
		}

		bool IList.Contains(object value)
		{
			return false;
		}

		int IList.IndexOf(object value)
		{
			return 0;
		}

		void IList.Insert(int index, object value)
		{
		}

		void IList.Remove(object value)
		{
		}

		void IList.RemoveAt(int index)
		{
		}

		void ICollection.CopyTo(Array array, int index)
		{
		}
	}

	private IEqualityComparer<TKey> _comparer;

	private int[] _buckets;

	private Entry[] _entries;

	private int _count;

	private int _version;

	private ulong _fastModMultiplier;

	private KeyCollection Keys__BackingField;

	private ValueCollection Values__BackingField;

	public int Count => 0;

	bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly => false;

	bool IDictionary.IsReadOnly => false;

	bool IList.IsReadOnly => false;

	bool IDictionary.IsFixedSize => false;

	bool IList.IsFixedSize => false;

	public KeyCollection Keys => this._003CKeys_003Ek__BackingField;

	IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys => null;

	ICollection<TKey> IDictionary<TKey, TValue>.Keys => null;

	ICollection IDictionary.Keys => null;

	public ValueCollection Values => this._003CValues_003Ek__BackingField;

	IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values => null;

	ICollection<TValue> IDictionary<TKey, TValue>.Values => null;

	ICollection IDictionary.Values => null;

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => null;

	object IList.this[int index]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	object IDictionary.this[object key]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	KeyValuePair<TKey, TValue> IList<KeyValuePair<TKey, TValue>>.this[int index]
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	KeyValuePair<TKey, TValue> IReadOnlyList<KeyValuePair<TKey, TValue>>.this[int index] => default;

	public TValue this[TKey key]
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public OrderedDictionary(int capacity, IEqualityComparer<TKey> comparer)
	{
	}

	[MemberNotNull("_buckets")]
	[MemberNotNull("_entries")]
	private void EnsureBucketsAndEntriesInitialized(int capacity)
	{
	}

	private bool TryInsert(int index, TKey key, TValue value, InsertionBehavior behavior, out int keyIndex)
	{
		keyIndex = default;
		return false;
	}

	public void Add(TKey key, TValue value)
	{
	}

	public bool TryAdd(TKey key, TValue value, out int index)
	{
		index = default;
		return false;
	}

	public void Clear()
	{
	}

	public bool ContainsKey(TKey key)
	{
		return false;
	}

	public bool ContainsValue(TValue value)
	{
		return false;
	}

	public KeyValuePair<TKey, TValue> GetAt(int index)
	{
		return default;
	}

	public int IndexOf(TKey key)
	{
		return 0;
	}

	private int IndexOf(TKey key, ref uint outHashCode, ref uint outCollisionCount)
	{
		return 0;
	}

	public void Insert(int index, TKey key, TValue value)
	{
	}

	public bool Remove(TKey key)
	{
		return false;
	}

	public bool Remove(TKey key, [MaybeNullWhen(false)] out TValue value)
	{
		value = default;
		return false;
	}

	public void RemoveAt(int index)
	{
	}

	public void SetAt(int index, TValue value)
	{
	}

	public void SetAt(int index, TKey key, TValue value)
	{
	}

	public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
	{
		value = default;
		return false;
	}

	public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value, out int index)
	{
		value = default;
		index = default;
		return false;
	}

	private void PushEntryIntoBucket(ref Entry entry, int entryIndex)
	{
	}

	private void RemoveEntryFromBucket(int entryIndex)
	{
	}

	private void UpdateBucketIndex(int entryIndex, int shiftAmount)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void RehashIfNecessary(uint collisionCount, Entry[] entries)
	{
	}

	[MemberNotNull("_buckets")]
	[MemberNotNull("_entries")]
	private void Resize(int newSize, bool forceNewHashCodes = false)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private ref int GetBucket(uint hashCode)
	{
		throw null;
	}

	public Enumerator GetEnumerator()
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

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return null;
	}

	int IList<KeyValuePair<TKey, TValue>>.IndexOf(KeyValuePair<TKey, TValue> item)
	{
		return 0;
	}

	void IList<KeyValuePair<TKey, TValue>>.Insert(int index, KeyValuePair<TKey, TValue> item)
	{
	}

	void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item)
	{
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> item)
	{
		return false;
	}

	void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item)
	{
		return false;
	}

	void IDictionary.Add(object key, object value)
	{
	}

	bool IDictionary.Contains(object key)
	{
		return false;
	}

	void IDictionary.Remove(object key)
	{
	}

	void ICollection.CopyTo(Array array, int index)
	{
	}

	int IList.Add(object value)
	{
		return 0;
	}

	bool IList.Contains(object value)
	{
		return false;
	}

	int IList.IndexOf(object value)
	{
		return 0;
	}

	void IList.Insert(int index, object value)
	{
	}

	void IList.Remove(object value)
	{
	}
}
