using Framework.Replication.Visitor.DataObserver;

namespace Framework.Replication.DataObserver;

public interface IDataObserverNode
{
	int ChangeTick { get; }

	void Visit<TIn>(IInDataObserverVisitor<TIn> visitor, TIn arg) where TIn : notnull;

	TOut Visit<TOut>(IOutDataObserverVisitor<TOut> visitor) where TOut : notnull;

	TOut Visit<TIn, TOut>(IInOutDataObserverVisitor<TIn, TOut> visitor, TIn arg) where TIn : notnull where TOut : notnull;
}
