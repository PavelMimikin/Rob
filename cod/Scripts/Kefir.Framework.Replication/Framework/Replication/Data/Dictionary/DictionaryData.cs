using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.PrimitiveSerializer;
using Framework.Replication.Provider.Data;
using Framework.Replication.Visitor.Data;

namespace Framework.Replication.Data.Dictionary
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class DictionaryData<TKey, TValue> : IDictionaryData<TKey, TValue>, IData, IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IDictionaryDataProvider<TKey, TValue> where TValue : IData
	{
		private readonly int _capacity;

		private readonly IPrimitiveSerializer<TKey> _keySerializer;

		private readonly Func<TKey, TValue> _build;

		private readonly Dictionary<TKey, TValue> _items;

		int IDictionaryDataProvider<TKey, TValue>.Capacity
		{
			get
			{
				return 0;
			}
		}

		IPrimitiveSerializer<TKey> IDictionaryDataProvider<TKey, TValue>.KeySerializer
		{
			get
			{
				return null;
			}
		}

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

		IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys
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

		IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values
		{
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1, 1 })]
		private event DictionaryDataProviderAddedHandler<TKey, TValue> Added
		{
			[CompilerGenerated]
			[param: System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1, 1 })]
			add
			{
			}
			[CompilerGenerated]
			[param: System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1, 1 })]
			remove
			{
			}
		}

		event DictionaryDataProviderAddedHandler<TKey, TValue> IDictionaryDataProvider<TKey, TValue>.Added
		{
			add
			{
			}
			remove
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private event DictionaryDataProviderRemovedHandler<TKey> Removed
		{
			[CompilerGenerated]
			[param: System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
			add
			{
			}
			[CompilerGenerated]
			[param: System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
			remove
			{
			}
		}

		event DictionaryDataProviderRemovedHandler<TKey> IDictionaryDataProvider<TKey, TValue>.Removed
		{
			add
			{
			}
			remove
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		private event DictionaryDataProviderClearedHandler Cleared
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			add
			{
			}
			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			remove
			{
			}
		}

		event DictionaryDataProviderClearedHandler IDictionaryDataProvider<TKey, TValue>.Cleared
		{
			add
			{
			}
			remove
			{
			}
		}

		public DictionaryData(int capacity, IPrimitiveSerializer<TKey> keySerializer, Func<TKey, TValue> build)
		{
		}

		public bool TryGetValue(TKey key, out TValue value)
		{
			value = default(TValue);
			return false;
		}

		public bool ContainsKey(TKey key)
		{
			return false;
		}

		public TValue Add(TKey key)
		{
			return default(TValue);
		}

		public bool Remove(TKey key)
		{
			return false;
		}

		public void Clear()
		{
		}

		public TOut Visit<TIn, TOut>(IInOutDataVisitor<TIn, TOut> visitor, TIn arg)
		{
			return default(TOut);
		}

		public void Visit<TIn>(IInDataVisitor<TIn> visitor, TIn arg)
		{
		}

		public TOut Visit<TOut>(IOutDataVisitor<TOut> visitor)
		{
			return default(TOut);
		}

		public Dictionary<TKey, TValue>.Enumerator GetEnumerator()
		{
			return default(Dictionary<TKey, TValue>.Enumerator);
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
}
