using Framework.Replication.Provider.Data;
using Framework.Replication.Provider.DataObserver;
using Framework.Replication.Provider.DataObserver.Dictionary;
using Framework.Replication.Provider.DataObserver.Set;

namespace Framework.Replication.Visitor.DataObserver;

public interface IInDataObserverVisitor<in TIn> where TIn : notnull
{
	void Visit(IPrimitiveDataProvider dataProvider, TIn arg);

	void Visit(ICompositeDataObserverProvider dataProvider, TIn arg);

	void Visit<T>(IDictionaryDataObserverProvider<T> dataProvider, TIn arg) where T : notnull;

	void Visit<T>(ISetDataObserverProvider<T> dataProvider, TIn arg) where T : notnull;

	void Visit(IListDataObserverProvider dataProvider, TIn arg);
}
