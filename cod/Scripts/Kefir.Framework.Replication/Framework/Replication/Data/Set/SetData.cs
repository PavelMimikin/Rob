using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.PrimitiveSerializer;
using Framework.Replication.Provider.Data;
using Framework.Replication.Visitor.Data;

namespace Framework.Replication.Data.Set
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class SetData<T> : ISetData<T>, IData, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, ISetDataProvider<T>
	{
		private readonly int _capacity;

		private readonly IPrimitiveSerializer<T> _serializer;

		private readonly HashSet<T> _items;

		int ISetDataProvider<T>.Capacity
		{
			get
			{
				return 0;
			}
		}

		IPrimitiveSerializer<T> ISetDataProvider<T>.Serializer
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

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private event SetDataProviderAddedHandler<T> Added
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

		event SetDataProviderAddedHandler<T> ISetDataProvider<T>.Added
		{
			add
			{
			}
			remove
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private event SetDataProviderRemovedHandler<T> Removed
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

		event SetDataProviderRemovedHandler<T> ISetDataProvider<T>.Removed
		{
			add
			{
			}
			remove
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		private event SetDataProviderClearingHandler Clearing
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

		event SetDataProviderClearingHandler ISetDataProvider<T>.Clearing
		{
			add
			{
			}
			remove
			{
			}
		}

		public SetData(int capacity, IPrimitiveSerializer<T> serializer)
		{
		}

		public bool Contains(T item)
		{
			return false;
		}

		public bool Add(T item)
		{
			return false;
		}

		public bool Remove(T item)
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

		public HashSet<T>.Enumerator GetEnumerator()
		{
			return default(HashSet<T>.Enumerator);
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
