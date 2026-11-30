using System.Runtime.CompilerServices;
using Framework.Replication.Visitor.Data;

namespace Framework.Replication.Data
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IData
	{
		TOut Visit<TIn, TOut>(IInOutDataVisitor<TIn, TOut> visitor, TIn arg);

		void Visit<TIn>(IInDataVisitor<TIn> visitor, TIn arg);

		TOut Visit<TOut>(IOutDataVisitor<TOut> visitor);
	}
}
