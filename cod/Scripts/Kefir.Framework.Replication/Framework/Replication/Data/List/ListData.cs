using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Provider.Data;
using Framework.Replication.Visitor.Data;

namespace Framework.Replication.Data.List
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class ListData<T> : IListData<T>, IData, IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, IListDataProvider<T> where T : IData
	{
		private readonly int _capacity;

		private readonly Func<T> _build;

		private readonly List<T> _collection;

		int IListDataProvider<T>.Capacity
		{
			get
			{
				return 0;
			}
		}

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

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private event ListDataProviderAddedHandler<T> Added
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

		event ListDataProviderAddedHandler<T> IListDataProvider<T>.Added
		{
			add
			{
			}
			remove
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		private event ListDataProviderRemovedHandler Removed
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

		event ListDataProviderRemovedHandler IListDataProvider<T>.Removed
		{
			add
			{
			}
			remove
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		private event ListDataProviderClearedHandler Cleared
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

		event ListDataProviderClearedHandler IListDataProvider<T>.Cleared
		{
			add
			{
			}
			remove
			{
			}
		}

		public ListData(int capacity, Func<T> build)
		{
		}

		public bool Contains(T item)
		{
			return false;
		}

		public int IndexOf(T item)
		{
			return 0;
		}

		public T Add()
		{
			return default(T);
		}

		public void RemoveLast()
		{
		}

		void IListDataProvider<T>.RemoveLast(int count)
		{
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

		public List<T>.Enumerator GetEnumerator()
		{
			return default(List<T>.Enumerator);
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
