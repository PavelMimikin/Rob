using System.Runtime.CompilerServices;
using Framework.Replication.Visitor.DataObserver;

namespace Framework.Replication.DataObserver
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IDataObserverNode
	{
		int ChangeTick { get; }

		void Visit<TIn>(IInDataObserverVisitor<TIn> visitor, TIn arg);

		TOut Visit<TOut>(IOutDataObserverVisitor<TOut> visitor);

		TOut Visit<TIn, TOut>(IInOutDataObserverVisitor<TIn, TOut> visitor, TIn arg);
	}
}
