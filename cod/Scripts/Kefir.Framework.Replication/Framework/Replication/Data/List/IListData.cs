using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Framework.Replication.Data.List
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IListData<T> : IData, IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T> where T : IData
	{
		bool Contains(T item);

		int IndexOf(T item);

		T Add();

		void RemoveLast();

		void Clear();
	}
}
