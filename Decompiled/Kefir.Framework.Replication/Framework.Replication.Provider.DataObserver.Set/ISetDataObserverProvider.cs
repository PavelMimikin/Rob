using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Provider.DataObserver.Set;

public interface ISetDataObserverProvider<T> where T : notnull
{
	int Capacity { get; }

	IPrimitiveSerializer<T> Serializer { get; }

	(Items<T>, Items<T>) GetDelta(int sinceTick);
}
