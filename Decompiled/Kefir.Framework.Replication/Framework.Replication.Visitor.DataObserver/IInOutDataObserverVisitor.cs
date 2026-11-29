using Framework.Replication.Provider.Data;
using Framework.Replication.Provider.DataObserver;
using Framework.Replication.Provider.DataObserver.Dictionary;
using Framework.Replication.Provider.DataObserver.Set;

namespace Framework.Replication.Visitor.DataObserver;

public interface IInOutDataObserverVisitor<in TIn, out TOut> where TIn : notnull where TOut : notnull
{
	TOut Visit(IPrimitiveDataProvider dataProvider, TIn arg);

	TOut Visit(ICompositeDataObserverProvider dataProvider, TIn arg);

	TOut Visit<T>(IDictionaryDataObserverProvider<T> dataProvider, TIn arg) where T : notnull;

	TOut Visit<T>(ISetDataObserverProvider<T> dataProvider, TIn arg) where T : notnull;

	TOut Visit(IListDataObserverProvider dataProvider, TIn arg);
}
