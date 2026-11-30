using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Clock;
using Framework.Replication.Collection;
using Framework.Replication.Data;
using Framework.Replication.DataObserverBuilder;
using Framework.Replication.Provider.Data;
using Framework.Replication.Provider.DataObserver;
using Framework.Replication.Visitor.DataObserver;

namespace Framework.Replication.DataObserver
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class ListDataObserver<T> : DataObserver, IListDataObserverProvider, IDataObserverListener where T : IData
	{
		[System.Runtime.CompilerServices.NullableContext(0)]
		[IsReadOnly]
		private struct HistoryRecord
		{
			public readonly int Tick;

			public readonly int Kept;

			public HistoryRecord(int tick, int kept)
			{
				Tick = 0;
				Kept = 0;
			}
		}

		private readonly IListDataProvider<T> _dataProvider;

		private readonly IDataObserverBuilder _observerBuilder;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 0 })]
		private readonly IndexedQueue<HistoryRecord> _history;

		private readonly List<IDataObserver> _observers;

		int IListDataObserverProvider.Capacity
		{
			get
			{
				return 0;
			}
		}

		int IListDataObserverProvider.Count
		{
			get
			{
				return 0;
			}
		}

		IDataObserverNode IListDataObserverProvider.this[int index]
		{
			get
			{
				return null;
			}
		}

		public ListDataObserver(IListDataProvider<T> dataProvider, IDataObserverBuilder observerBuilder, IReplicationClock clock, [System.Runtime.CompilerServices.Nullable(2)] IDataObserverListener listener)
			: base(null, null)
		{
		}

		int IListDataObserverProvider.KeptCount(int sinceTick)
		{
			return 0;
		}

		protected override void Attach()
		{
		}

		protected override void Detach()
		{
		}

		private void OnAdded(T item)
		{
		}

		private void OnRemoved()
		{
		}

		private void OnCleared()
		{
		}

		private void WriteHistory(int kept)
		{
		}

		private void Prune()
		{
		}

		private void AddItem(T data)
		{
		}

		void IDataObserverListener.Notify(IDataObserver observer)
		{
		}

		private void Clear()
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
