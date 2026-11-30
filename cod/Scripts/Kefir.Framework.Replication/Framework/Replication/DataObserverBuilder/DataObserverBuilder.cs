using System.Runtime.CompilerServices;
using Framework.Replication.Clock;
using Framework.Replication.Data;
using Framework.Replication.DataObserver;
using Framework.Replication.Provider.Data;
using Framework.Replication.Visitor.Data;

namespace Framework.Replication.DataObserverBuilder
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class DataObserverBuilder : IDataObserverBuilder, IInOutDataVisitor<IDataObserverListener, IDataObserver>
	{
		private readonly IReplicationClock _clock;

		public DataObserverBuilder(IReplicationClock clock)
		{
		}

		public IDataObserver Build(IData data, [System.Runtime.CompilerServices.Nullable(2)] IDataObserverListener listener = null)
		{
			return null;
		}

		IDataObserver IInOutDataVisitor<IDataObserverListener, IDataObserver>.Visit(IPrimitiveDataProvider dataProvider, [System.Runtime.CompilerServices.Nullable(2)] IDataObserverListener listener)
		{
			return null;
		}

		IDataObserver IInOutDataVisitor<IDataObserverListener, IDataObserver>.Visit<T>(ICompositeDataProvider<T> dataProvider, [System.Runtime.CompilerServices.Nullable(2)] IDataObserverListener listener)
		{
			return null;
		}

		IDataObserver IInOutDataVisitor<IDataObserverListener, IDataObserver>.Visit<TKey, TValue>(IDictionaryDataProvider<TKey, TValue> dataProvider, [System.Runtime.CompilerServices.Nullable(2)] IDataObserverListener listener)
		{
			return null;
		}

		IDataObserver IInOutDataVisitor<IDataObserverListener, IDataObserver>.Visit<T>(ISetDataProvider<T> dataProvider, [System.Runtime.CompilerServices.Nullable(2)] IDataObserverListener listener)
		{
			return null;
		}

		IDataObserver IInOutDataVisitor<IDataObserverListener, IDataObserver>.Visit<T>(IListDataProvider<T> dataProvider, [System.Runtime.CompilerServices.Nullable(2)] IDataObserverListener listener)
		{
			return null;
		}
	}
}
