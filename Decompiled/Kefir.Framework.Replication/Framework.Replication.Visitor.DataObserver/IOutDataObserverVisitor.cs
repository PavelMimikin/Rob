using Framework.Replication.Provider.Data;
using Framework.Replication.Provider.DataObserver;
using Framework.Replication.Provider.DataObserver.Dictionary;
using Framework.Replication.Provider.DataObserver.Set;

namespace Framework.Replication.Visitor.DataObserver;

public interface IOutDataObserverVisitor<out TOut> where TOut : notnull
{
	TOut Visit(IPrimitiveDataProvider dataProvider);

	TOut Visit(ICompositeDataObserverProvider dataProvider);

	TOut Visit<T>(IDictionaryDataObserverProvider<T> dataProvider) where T : notnull;

	TOut Visit<T>(ISetDataObserverProvider<T> dataProvider) where T : notnull;

	TOut Visit(IListDataObserverProvider dataProvider);
}
