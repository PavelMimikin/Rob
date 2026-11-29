using Framework.Replication.Clock;
using Framework.Replication.Visitor.DataObserver;

namespace Framework.Replication.DataObserver;

public abstract class DataObserver : IDataObserver, IDataObserverNode
{
	protected readonly IReplicationClock _clock;

	private readonly IDataObserverListener? _listener;

	private int _changeTick;

	public int ChangeTick => 0;

	protected DataObserver(IReplicationClock clock, IDataObserverListener? listener)
	{
	}

	public void Activate()
	{
	}

	public void Deactivate()
	{
	}

	protected abstract void Attach();

	protected abstract void Detach();

	public abstract void Visit<TIn>(IInDataObserverVisitor<TIn> visitor, TIn arg) where TIn : notnull;

	public abstract TOut Visit<TOut>(IOutDataObserverVisitor<TOut> visitor) where TOut : notnull;

	public abstract TOut Visit<TIn, TOut>(IInOutDataObserverVisitor<TIn, TOut> visitor, TIn arg) where TIn : notnull where TOut : notnull;

	protected void MarkChanged()
	{
	}
}
