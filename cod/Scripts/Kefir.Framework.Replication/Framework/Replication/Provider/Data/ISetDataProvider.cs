using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Provider.Data
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface ISetDataProvider<T>
	{
		int Capacity { get; }

		int Count { get; }

		IPrimitiveSerializer<T> Serializer { get; }

		event SetDataProviderAddedHandler<T> Added;

		event SetDataProviderRemovedHandler<T> Removed;

		event SetDataProviderClearingHandler Clearing;

		bool Add(T item);

		bool Remove(T item);

		void Clear();

		HashSet<T>.Enumerator GetEnumerator();
	}
}
