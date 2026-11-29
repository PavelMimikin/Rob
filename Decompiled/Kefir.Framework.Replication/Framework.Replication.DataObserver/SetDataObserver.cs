using System.Collections.Generic;
using Framework.Replication.Clock;
using Framework.Replication.Collection;
using Framework.Replication.PrimitiveSerializer;
using Framework.Replication.Provider.Data;
using Framework.Replication.Provider.DataObserver.Set;
using Framework.Replication.Visitor.DataObserver;

namespace Framework.Replication.DataObserver;

public class SetDataObserver<T> : DataObserver, ISetDataObserverProvider<T> where T : notnull
{
	private const int _noIndex = -1;

	private readonly ISetDataProvider<T> _dataProvider;

	private readonly Dictionary<T, int> _items;

	private readonly RefList<ObservedNode<T>> _nodes;

	private int _free;

	private int _addedHead;

	private int _addedTail;

	private int _removedHead;

	private int _removedTail;

	int ISetDataObserverProvider<T>.Capacity => 0;

	IPrimitiveSerializer<T> ISetDataObserverProvider<T>.Serializer => null;

	public SetDataObserver(ISetDataProvider<T> dataProvider, IReplicationClock clock, IDataObserverListener? listener)
		: base(null, null)
	{
	}

	(Items<T>, Items<T>) ISetDataObserverProvider<T>.GetDelta(int sinceTick)
	{
		return default;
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

	private void OnRemoved(T item)
	{
	}

	private void OnClearing()
	{
	}

	private void TouchAdded(T item, int tick)
	{
	}

	private void TouchRemoved(T item, int tick)
	{
	}

	private int Touch(T item, int tick, ref int previousHead, ref int previousTail)
	{
		return 0;
	}

	private int Rent()
	{
		return 0;
	}

	private void Return(int index)
	{
	}

	private void Prune()
	{
	}

	private void Prune(int oldest, ref int head, ref int tail)
	{
	}

	private void Unlink(ref ObservedNode<T> node, ref int head, ref int tail)
	{
	}

	private void LinkLast(int index, ref int head, ref int tail)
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
