using System.Runtime.CompilerServices;
using Framework.Replication.Provider.Data;
using Framework.Replication.Provider.DataObserver;
using Framework.Replication.Provider.DataObserver.Dictionary;
using Framework.Replication.Provider.DataObserver.Set;

namespace Framework.Replication.Visitor.DataObserver
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IInDataObserverVisitor<in TIn>
	{
		void Visit(IPrimitiveDataProvider dataProvider, TIn arg);

		void Visit(ICompositeDataObserverProvider dataProvider, TIn arg);

		void Visit<T>(IDictionaryDataObserverProvider<T> dataProvider, TIn arg);

		void Visit<T>(ISetDataObserverProvider<T> dataProvider, TIn arg);

		void Visit(IListDataObserverProvider dataProvider, TIn arg);
	}
}
