using System;
using System.Runtime.CompilerServices;
using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Provider.DataObserver.Dictionary
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IDictionaryDataObserverProvider<T>
	{
		int Capacity { get; }

		IPrimitiveSerializer<T> KeySerializer { get; }

		ValueTuple<ChangedItems<T>, RemovedKeys<T>> GetDelta(int sinceTick);
	}
}
