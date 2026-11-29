using System;
using Framework.Replication.Clock;
using Framework.Replication.Data;
using Framework.Replication.DataObserverBuilder;
using Framework.Replication.Provider.Data;
using Framework.Replication.Provider.DataObserver;
using Framework.Replication.Visitor.DataObserver;

namespace Framework.Replication.DataObserver;

public class CompositeDataObserver<T> : DataObserver, ICompositeDataObserverProvider, IDataObserverListener where T : notnull, IData
{
	private readonly IDataObserver[] _observers;

	ReadOnlySpan<IDataObserverNode> ICompositeDataObserverProvider.Items
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public CompositeDataObserver(ICompositeDataProvider<T> dataProvider, IDataObserverBuilder observerBuilder, IReplicationClock clock, IDataObserverListener? listener)
		: base(null, null)
	{
	}

	void IDataObserverListener.Notify(IDataObserver observer)
	{
	}

	protected override void Attach()
	{
	}

	protected override void Detach()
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
