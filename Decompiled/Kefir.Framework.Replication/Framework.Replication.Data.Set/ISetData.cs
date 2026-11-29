using System.Collections;
using System.Collections.Generic;

namespace Framework.Replication.Data.Set;

public interface ISetData<T> : IData, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable where T : notnull
{
	bool Contains(T item);

	bool Add(T item);

	bool Remove(T item);

	void Clear();
}
