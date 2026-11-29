using System.Collections.Generic;
using Framework.Replication.Clock;
using Framework.Replication.Collection;
using Framework.Replication.Data;
using Framework.Replication.DataObserverBuilder;
using Framework.Replication.Provider.Data;
using Framework.Replication.Provider.DataObserver;
using Framework.Replication.Visitor.DataObserver;

namespace Framework.Replication.DataObserver;

public class ListDataObserver<T> : DataObserver, IListDataObserverProvider, IDataObserverListener where T : notnull, IData
{
	private readonly struct HistoryRecord(int tick, int kept)
	{
		public readonly int Tick = 0;

		public readonly int Kept = 0;
	}

	private readonly IListDataProvider<T> _dataProvider;

	private readonly IDataObserverBuilder _observerBuilder;

	private readonly IndexedQueue<HistoryRecord> _history;

	private readonly List<IDataObserver> _observers;

	int IListDataObserverProvider.Capacity => 0;

	int IListDataObserverProvider.Count => 0;

	IDataObserverNode IListDataObserverProvider.this[int index] => null;

	public ListDataObserver(IListDataProvider<T> dataProvider, IDataObserverBuilder observerBuilder, IReplicationClock clock, IDataObserverListener? listener)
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
		return default;
	}

	public override TOut Visit<TIn, TOut>(IInOutDataObserverVisitor<TIn, TOut> visitor, TIn arg)
	{
		return default;
	}
}
