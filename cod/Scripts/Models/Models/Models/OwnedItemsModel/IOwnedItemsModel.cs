using System.Collections;
using System.Collections.Generic;

namespace Models.Models.OwnedItemsModel
{
	public interface IOwnedItemsModel<T> : IEnumerable<T>, IEnumerable
	{
		void Add(T item);

		bool Contains(T item);

		bool Remove(T item);

		void Clear();
	}
}
