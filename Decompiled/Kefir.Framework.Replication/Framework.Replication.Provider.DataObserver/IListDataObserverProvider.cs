using Framework.Replication.DataObserver;

namespace Framework.Replication.Provider.DataObserver;

public interface IListDataObserverProvider
{
	int Capacity { get; }

	int Count { get; }

	IDataObserverNode this[int index] { get; }

	int KeptCount(int sinceTick);
}
