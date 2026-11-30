using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Framework.Replication.Enumerable;
using Framework.Replication.Provider.Data;
using Framework.Replication.Visitor.Data;

namespace Framework.Replication.Data.ReferenceMap
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class ReferenceMapData<TKey, TValue> : IReferenceMapData<TKey, TValue>, IData, IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, ICompositeDataProvider<TValue> where TKey : IEnumItem where TValue : IData
	{
		private readonly List<string> _keys;

		private readonly List<TValue> _items;

		private readonly IEnum<TKey> _enum;

		public TValue this[TKey key]
		{
			get
			{
				return default(TValue);
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys
		{
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1, 0, 1 })]
		public Enumerable<TKey, EnumEnumerator<TKey>> Keys
		{
			get
			{
				return default(Enumerable<TKey, EnumEnumerator<TKey>>);
			}
		}

		IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values
		{
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1, 0, 1 })]
		public Enumerable<TValue, List<TValue>.Enumerator> Values
		{
			get
			{
				return default(Enumerable<TValue, List<TValue>.Enumerator>);
			}
		}

		TValue ICompositeDataProvider<TValue>.this[int index]
		{
			get
			{
				return default(TValue);
			}
		}

		public ReferenceMapData(IEnum<TKey> @enum, Func<TKey, TValue> build)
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

		private bool ContainsIndex(int index)
		{
			return false;
		}

		string ICompositeDataProvider<TValue>.GetKey(int index)
		{
			return null;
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

		public ReferenceMapDataEnumerator<TKey, TValue> GetEnumerator()
		{
			return default(ReferenceMapDataEnumerator<TKey, TValue>);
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
