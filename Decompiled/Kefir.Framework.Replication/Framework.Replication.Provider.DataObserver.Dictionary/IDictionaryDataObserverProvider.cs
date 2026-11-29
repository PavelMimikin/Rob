using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Provider.DataObserver.Dictionary;

public interface IDictionaryDataObserverProvider<T> where T : notnull
{
	int Capacity { get; }

	IPrimitiveSerializer<T> KeySerializer { get; }

	(ChangedItems<T>, RemovedKeys<T>) GetDelta(int sinceTick);
}
