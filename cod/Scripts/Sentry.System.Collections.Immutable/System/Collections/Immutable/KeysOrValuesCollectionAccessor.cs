using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class KeysOrValuesCollectionAccessor<TKey, TValue, T> : ICollection<T>, IEnumerable<T>, IEnumerable, ICollection
	{
		private readonly IImmutableDictionary<TKey, TValue> _dictionary;

		private readonly IEnumerable<T> _keysOrValues;

		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		protected IImmutableDictionary<TKey, TValue> Dictionary
		{
			get
			{
				return null;
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		object ICollection.SyncRoot
		{
			get
			{
				return null;
			}
		}

		protected KeysOrValuesCollectionAccessor(IImmutableDictionary<TKey, TValue> dictionary, IEnumerable<T> keysOrValues)
		{
		}

		public void Add(T item)
		{
		}

		public void Clear()
		{
		}

		public abstract bool Contains(T item);

		public void CopyTo(T[] array, int arrayIndex)
		{
		}

		public bool Remove(T item)
		{
			return false;
		}

		public IEnumerator<T> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		void ICollection.CopyTo(Array array, int arrayIndex)
		{
		}
	}
}
