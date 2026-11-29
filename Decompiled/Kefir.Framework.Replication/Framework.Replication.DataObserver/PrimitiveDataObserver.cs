using Framework.Replication.Clock;
using Framework.Replication.Provider.Data;
using Framework.Replication.Visitor.DataObserver;

namespace Framework.Replication.DataObserver;

public class PrimitiveDataObserver : DataObserver
{
	private readonly IPrimitiveDataProvider _dataProvider;

	public PrimitiveDataObserver(IPrimitiveDataProvider dataProvider, IReplicationClock clock, IDataObserverListener? listener)
		: base(null, null)
	{
	}

	protected override void Attach()
	{
	}

	protected override void Detach()
	{
	}

	private void OnChanged()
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
