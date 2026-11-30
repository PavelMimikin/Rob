using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Utilities
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class CollectionWrapper<T> : ICollection<T>, IEnumerable<T>, IEnumerable, IWrappedCollection, IList, ICollection
	{
		[Nullable(2)]
		private readonly IList _list;

		[Nullable(new byte[] { 2, 1 })]
		private readonly ICollection<T> _genericCollection;

		[Nullable(2)]
		private object _syncRoot;

		public virtual int Count
		{
			get
			{
				return 0;
			}
		}

		public virtual bool IsReadOnly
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

		[Nullable(2)]
		object IList.this[int index]
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
			[NullableContext(2)]
			set
			{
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

		public object UnderlyingCollection
		{
			get
			{
				return null;
			}
		}

		public CollectionWrapper(IList list)
		{
		}

		public CollectionWrapper(ICollection<T> list)
		{
		}

		public virtual void Add(T item)
		{
		}

		public virtual void Clear()
		{
		}

		public virtual bool Contains(T item)
		{
			return false;
		}

		public virtual void CopyTo(T[] array, int arrayIndex)
		{
		}

		public virtual bool Remove(T item)
		{
			return false;
		}

		public virtual IEnumerator<T> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		[NullableContext(2)]
		int IList.Add(object value)
		{
			return 0;
		}

		[NullableContext(2)]
		bool IList.Contains(object value)
		{
			return false;
		}

		[NullableContext(2)]
		int IList.IndexOf(object value)
		{
			return 0;
		}

		void IList.RemoveAt(int index)
		{
		}

		[NullableContext(2)]
		void IList.Insert(int index, object value)
		{
		}

		[NullableContext(2)]
		void IList.Remove(object value)
		{
		}

		void ICollection.CopyTo(Array array, int arrayIndex)
		{
		}

		[NullableContext(2)]
		private static void VerifyValueType(object value)
		{
		}

		[NullableContext(2)]
		private static bool IsCompatibleObject(object value)
		{
			return false;
		}
	}
}
