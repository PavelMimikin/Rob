using Framework.Replication.Clock;
using Framework.Replication.Data;
using Framework.Replication.DataObserver;
using Framework.Replication.Provider.Data;
using Framework.Replication.Visitor.Data;

namespace Framework.Replication.DataObserverBuilder;

public class DataObserverBuilder : IDataObserverBuilder, IInOutDataVisitor<IDataObserverListener, IDataObserver>
{
	private readonly IReplicationClock _clock;

	public DataObserverBuilder(IReplicationClock clock)
	{
	}

	public IDataObserver Build(IData data, IDataObserverListener? listener = null)
	{
		return null;
	}

	IDataObserver IInOutDataVisitor<IDataObserverListener, IDataObserver>.Visit(IPrimitiveDataProvider dataProvider, IDataObserverListener? listener)
	{
		return null;
	}

	IDataObserver IInOutDataVisitor<IDataObserverListener, IDataObserver>.Visit<T>(ICompositeDataProvider<T> dataProvider, IDataObserverListener? listener)
	{
		return null;
	}

	IDataObserver IInOutDataVisitor<IDataObserverListener, IDataObserver>.Visit<TKey, TValue>(IDictionaryDataProvider<TKey, TValue> dataProvider, IDataObserverListener? listener)
	{
		return null;
	}

	IDataObserver IInOutDataVisitor<IDataObserverListener, IDataObserver>.Visit<T>(ISetDataProvider<T> dataProvider, IDataObserverListener? listener)
	{
		return null;
	}

	IDataObserver IInOutDataVisitor<IDataObserverListener, IDataObserver>.Visit<T>(IListDataProvider<T> dataProvider, IDataObserverListener? listener)
	{
		return null;
	}
}
