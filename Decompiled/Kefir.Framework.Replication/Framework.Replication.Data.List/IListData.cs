using System.Collections;
using System.Collections.Generic;

namespace Framework.Replication.Data.List;

public interface IListData<T> : IData, IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T> where T : notnull, IData
{
	bool Contains(T item);

	int IndexOf(T item);

	T Add();

	void RemoveLast();

	void Clear();
}
