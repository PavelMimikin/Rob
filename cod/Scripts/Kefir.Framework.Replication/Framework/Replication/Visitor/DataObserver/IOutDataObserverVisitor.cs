using System.Runtime.CompilerServices;
using Framework.Replication.Provider.Data;
using Framework.Replication.Provider.DataObserver;
using Framework.Replication.Provider.DataObserver.Dictionary;
using Framework.Replication.Provider.DataObserver.Set;

namespace Framework.Replication.Visitor.DataObserver
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IOutDataObserverVisitor<out TOut>
	{
		TOut Visit(IPrimitiveDataProvider dataProvider);

		TOut Visit(ICompositeDataObserverProvider dataProvider);

		TOut Visit<T>(IDictionaryDataObserverProvider<T> dataProvider);

		TOut Visit<T>(ISetDataObserverProvider<T> dataProvider);

		TOut Visit(IListDataObserverProvider dataProvider);
	}
}
