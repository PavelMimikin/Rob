using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Clock;
using Framework.Replication.Collection;
using Framework.Replication.Data;
using Framework.Replication.DataObserverBuilder;
using Framework.Replication.PrimitiveSerializer;
using Framework.Replication.Provider.Data;
using Framework.Replication.Provider.DataObserver.Dictionary;
using Framework.Replication.Visitor.DataObserver;

namespace Framework.Replication.DataObserver
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class DictionaryDataObserver<TKey, TValue> : DataObserver, IDictionaryDataObserverProvider<TKey>, IObservedNodeListener<TKey> where TValue : IData
	{
		private readonly IDictionaryDataProvider<TKey, TValue> _dataProvider;

		private readonly IDataObserverBuilder _observerBuilder;

		private readonly Dictionary<TKey, ObservedNode<TKey>> _observers;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1 })]
		private readonly IndexedQueue<RemovedKey<TKey>> _removed;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private ObservedNode<TKey> _head;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private ObservedNode<TKey> _tail;

		int IDictionaryDataObserverProvider<TKey>.Capacity
		{
			get
			{
				return 0;
			}
		}

		IPrimitiveSerializer<TKey> IDictionaryDataObserverProvider<TKey>.KeySerializer
		{
			get
			{
				return null;
			}
		}

		public DictionaryDataObserver(IDictionaryDataProvider<TKey, TValue> dataProvider, IDataObserverBuilder observerBuilder, IReplicationClock clock, [System.Runtime.CompilerServices.Nullable(2)] IDataObserverListener listener)
			: base(null, null)
		{
		}

		ValueTuple<ChangedItems<TKey>, RemovedKeys<TKey>> IDictionaryDataObserverProvider<TKey>.GetDelta(int sinceTick)
		{
			return default(ValueTuple<ChangedItems<TKey>, RemovedKeys<TKey>>);
		}

		void IObservedNodeListener<TKey>.Notify(ObservedNode<TKey> node)
		{
		}

		protected override void Attach()
		{
		}

		protected override void Detach()
		{
		}

		private void OnAdded(TKey key, TValue data)
		{
		}

		private void OnRemoved(TKey key)
		{
		}

		private void OnCleared()
		{
		}

		private void Prune()
		{
		}

		private void AddItem(TKey key, IData data)
		{
		}

		private void RemoveItem(TKey key)
		{
		}

		private void Reset()
		{
		}

		private void Unlink(ObservedNode<TKey> node)
		{
		}

		private void LinkLast(ObservedNode<TKey> node)
		{
		}

		public override void Visit<TIn>(IInDataObserverVisitor<TIn> visitor, TIn arg)
		{
		}

		public override TOut Visit<TOut>(IOutDataObserverVisitor<TOut> visitor)
		{
			return default(TOut);
		}

		public override TOut Visit<TIn, TOut>(IInOutDataObserverVisitor<TIn, TOut> visitor, TIn arg)
		{
			return default(TOut);
		}
	}
}
