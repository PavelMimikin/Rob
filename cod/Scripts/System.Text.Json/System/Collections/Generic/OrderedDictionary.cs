using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Collections.Generic
{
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
			private readonly OrderedDictionary<TKey, TValue> _dictionary;

			private readonly int _version;

			private readonly bool _useDictionaryEntry;

			private int _index;

			public KeyValuePair<TKey, TValue> Current
			{
				[IsReadOnly]
				get;
				private set; }

			object IEnumerator.Current
			{
				[IsReadOnly]
				get
				{
					return null;
				}
			}

			DictionaryEntry IDictionaryEnumerator.Entry
			{
				[IsReadOnly]
				get
				{
					return default(DictionaryEntry);
				}
			}

			object IDictionaryEnumerator.Key
			{
				[IsReadOnly]
				get
				{
					return null;
				}
			}

			object IDictionaryEnumerator.Value
			{
				[IsReadOnly]
				get
				{
					return null;
				}
			}

			internal Enumerator(OrderedDictionary<TKey, TValue> dictionary, bool useDictionaryEntry)
			{
				_dictionary = null;
				_version = 0;
				_useDictionaryEntry = false;
				_index = 0;
				Current = default(KeyValuePair<TKey, TValue>);
			}

			public bool MoveNext()
			{
				return false;
			}

			void IEnumerator.Reset()
			{
			}

			[IsReadOnly]
			void IDisposable.Dispose()
			{
			}
		}

		[DebuggerTypeProxy(typeof(ICollectionDebugView<>))]
		[DebuggerDisplay("Count = {Count}")]
		public sealed class KeyCollection : IList<TKey>, ICollection<TKey>, IEnumerable<TKey>, IEnumerable, IReadOnlyList<TKey>, IReadOnlyCollection<TKey>, IList, ICollection
		{
			public struct Enumerator : IEnumerator<TKey>, IEnumerator, IDisposable
			{
				private OrderedDictionary<TKey, TValue>.Enumerator _enumerator;

				public TKey Current
				{
					get
					{
						return default(TKey);
					}
				}

				object IEnumerator.Current
				{
					get
					{
						return null;
					}
				}

				internal Enumerator(OrderedDictionary<TKey, TValue> dictionary)
				{
					_enumerator = default(OrderedDictionary<TKey, TValue>.Enumerator);
				}

				public bool MoveNext()
				{
					return false;
				}

				void IEnumerator.Reset()
				{
				}

				[IsReadOnly]
				void IDisposable.Dispose()
				{
				}
			}

			private readonly OrderedDictionary<TKey, TValue> _dictionary;

			public int Count
			{
				get
				{
					return 0;
				}
			}

			bool ICollection<TKey>.IsReadOnly
			{
				get
				{
					return false;
				}
			}

			bool IList.IsReadOnly
			{
				get
				{
					return false;
				}
			}

			bool IList.IsFixedSize
			{
				get
				{
					return false;
				}
			}

			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			object ICollection.SyncRoot
			{
				get
				{
					return null;
				}
			}

			TKey IList<TKey>.this[int index]
			{
				get
				{
					return default(TKey);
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

			TKey IReadOnlyList<TKey>.this[int index]
			{
				get
				{
					return default(TKey);
				}
			}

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
				return default(Enumerator);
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
				private OrderedDictionary<TKey, TValue>.Enumerator _enumerator;

				public TValue Current
				{
					get
					{
						return default(TValue);
					}
				}

				object IEnumerator.Current
				{
					get
					{
						return null;
					}
				}

				internal Enumerator(OrderedDictionary<TKey, TValue> dictionary)
				{
					_enumerator = default(OrderedDictionary<TKey, TValue>.Enumerator);
				}

				public bool MoveNext()
				{
					return false;
				}

				void IEnumerator.Reset()
				{
				}

				[IsReadOnly]
				void IDisposable.Dispose()
				{
				}
			}

			private readonly OrderedDictionary<TKey, TValue> _dictionary;

			public int Count
			{
				get
				{
					return 0;
				}
			}

			bool ICollection<TValue>.IsReadOnly
			{
				get
				{
					return false;
				}
			}

			bool IList.IsReadOnly
			{
				get
				{
					return false;
				}
			}

			bool IList.IsFixedSize
			{
				get
				{
					return false;
				}
			}

			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			object ICollection.SyncRoot
			{
				get
				{
					return null;
				}
			}

			TValue IList<TValue>.this[int index]
			{
				get
				{
					return default(TValue);
				}
				set
				{
				}
			}

			TValue IReadOnlyList<TValue>.this[int index]
			{
				get
				{
					return default(TValue);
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

			internal ValueCollection(OrderedDictionary<TKey, TValue> dictionary)
			{
			}

			public void CopyTo(TValue[] array, int arrayIndex)
			{
			}

			public Enumerator GetEnumerator()
			{
				return default(Enumerator);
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

		public int Count
		{
			get
			{
				return 0;
			}
		}

		bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		bool IDictionary.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		bool IDictionary.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		public KeyCollection Keys
		{
			get
			{
				return this._003CKeys_003Ek__BackingField;
			}
		}

		IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys
		{
			get
			{
				return null;
			}
		}

		ICollection<TKey> IDictionary<TKey, TValue>.Keys
		{
			get
			{
				return null;
			}
		}

		ICollection IDictionary.Keys
		{
			get
			{
				return null;
			}
		}

		public ValueCollection Values
		{
			get
			{
				return this._003CValues_003Ek__BackingField;
			}
		}

		IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values
		{
			get
			{
				return null;
			}
		}

		ICollection<TValue> IDictionary<TKey, TValue>.Values
		{
			get
			{
				return null;
			}
		}

		ICollection IDictionary.Values
		{
			get
			{
				return null;
			}
		}

		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		object ICollection.SyncRoot
		{
			get
			{
				return null;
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
				return default(KeyValuePair<TKey, TValue>);
			}
			set
			{
			}
		}

		KeyValuePair<TKey, TValue> IReadOnlyList<KeyValuePair<TKey, TValue>>.this[int index]
		{
			get
			{
				return default(KeyValuePair<TKey, TValue>);
			}
		}

		public TValue this[TKey key]
		{
			get
			{
				return default(TValue);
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
			keyIndex = default(int);
			return false;
		}

		public void Add(TKey key, TValue value)
		{
		}

		public bool TryAdd(TKey key, TValue value, out int index)
		{
			index = default(int);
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
			return default(KeyValuePair<TKey, TValue>);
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
			value = default(TValue);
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
			value = default(TValue);
			return false;
		}

		public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value, out int index)
		{
			value = default(TValue);
			index = default(int);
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
			return default(Enumerator);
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
}
