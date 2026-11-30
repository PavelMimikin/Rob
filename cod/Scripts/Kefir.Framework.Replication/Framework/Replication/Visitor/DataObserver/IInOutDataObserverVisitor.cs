using System.Runtime.CompilerServices;
using Framework.Replication.Provider.Data;
using Framework.Replication.Provider.DataObserver;
using Framework.Replication.Provider.DataObserver.Dictionary;
using Framework.Replication.Provider.DataObserver.Set;

namespace Framework.Replication.Visitor.DataObserver
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IInOutDataObserverVisitor<in TIn, out TOut>
	{
		TOut Visit(IPrimitiveDataProvider dataProvider, TIn arg);

		TOut Visit(ICompositeDataObserverProvider dataProvider, TIn arg);

		TOut Visit<T>(IDictionaryDataObserverProvider<T> dataProvider, TIn arg);

		TOut Visit<T>(ISetDataObserverProvider<T> dataProvider, TIn arg);

		TOut Visit(IListDataObserverProvider dataProvider, TIn arg);
	}
}
