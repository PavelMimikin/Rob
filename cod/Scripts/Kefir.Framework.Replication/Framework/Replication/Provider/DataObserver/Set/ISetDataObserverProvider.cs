using System;
using System.Runtime.CompilerServices;
using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Provider.DataObserver.Set
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface ISetDataObserverProvider<T>
	{
		int Capacity { get; }

		IPrimitiveSerializer<T> Serializer { get; }

		ValueTuple<Items<T>, Items<T>> GetDelta(int sinceTick);
	}
}
