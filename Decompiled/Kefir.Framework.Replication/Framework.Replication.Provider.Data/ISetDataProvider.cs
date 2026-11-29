using System.Collections.Generic;
using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Provider.Data;

public interface ISetDataProvider<T> where T : notnull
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
