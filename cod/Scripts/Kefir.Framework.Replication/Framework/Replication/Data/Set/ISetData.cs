using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Framework.Replication.Data.Set
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface ISetData<T> : IData, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
	{
		bool Contains(T item);

		bool Add(T item);

		bool Remove(T item);

		void Clear();
	}
}
