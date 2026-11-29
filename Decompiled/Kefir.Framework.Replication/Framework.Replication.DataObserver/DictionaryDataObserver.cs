using System.Collections.Generic;
using Framework.Replication.Clock;
using Framework.Replication.Collection;
using Framework.Replication.Data;
using Framework.Replication.DataObserverBuilder;
using Framework.Replication.PrimitiveSerializer;
using Framework.Replication.Provider.Data;
using Framework.Replication.Provider.DataObserver.Dictionary;
using Framework.Replication.Visitor.DataObserver;

namespace Framework.Replication.DataObserver;

public class DictionaryDataObserver<TKey, TValue> : DataObserver, IDictionaryDataObserverProvider<TKey>, IObservedNodeListener<TKey> where TKey : notnull where TValue : notnull, IData
{
	private readonly IDictionaryDataProvider<TKey, TValue> _dataProvider;

	private readonly IDataObserverBuilder _observerBuilder;

	private readonly Dictionary<TKey, ObservedNode<TKey>> _observers;

	private readonly IndexedQueue<RemovedKey<TKey>> _removed;

	private ObservedNode<TKey>? _head;

	private ObservedNode<TKey>? _tail;

	int IDictionaryDataObserverProvider<TKey>.Capacity => 0;

	IPrimitiveSerializer<TKey> IDictionaryDataObserverProvider<TKey>.KeySerializer => null;

	public DictionaryDataObserver(IDictionaryDataProvider<TKey, TValue> dataProvider, IDataObserverBuilder observerBuilder, IReplicationClock clock, IDataObserverListener? listener)
		: base(null, null)
	{
	}

	(ChangedItems<TKey>, RemovedKeys<TKey>) IDictionaryDataObserverProvider<TKey>.GetDelta(int sinceTick)
	{
		return default;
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
		return default;
	}

	public override TOut Visit<TIn, TOut>(IInOutDataObserverVisitor<TIn, TOut> visitor, TIn arg)
	{
		return default;
	}
}
