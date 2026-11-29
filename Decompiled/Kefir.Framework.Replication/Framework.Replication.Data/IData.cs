using Framework.Replication.Visitor.Data;

namespace Framework.Replication.Data;

public interface IData
{
	TOut Visit<TIn, TOut>(IInOutDataVisitor<TIn, TOut> visitor, TIn arg) where TIn : notnull where TOut : notnull;

	void Visit<TIn>(IInDataVisitor<TIn> visitor, TIn arg) where TIn : notnull;

	TOut Visit<TOut>(IOutDataVisitor<TOut> visitor) where TOut : notnull;
}
