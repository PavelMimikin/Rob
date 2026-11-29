using Framework.Replication.Data;

namespace Framework.Replication.Provider.Data;

public interface IListDataProvider<out T> where T : notnull, IData
{
	int Capacity { get; }

	int Count { get; }

	T this[int index] { get; }

	event ListDataProviderAddedHandler<T> Added;

	event ListDataProviderRemovedHandler Removed;

	event ListDataProviderClearedHandler Cleared;

	T Add();

	void RemoveLast(int count);

	void Clear();
}
