using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Data.Set;

namespace Models.Models.OwnedItemsModel
{
	public class OwnedItemsModel<T> : IOwnedItemsModel<T>, IEnumerable<T>, IEnumerable where T : class
	{
		private readonly SetData<T> _data;

		public OwnedItemsModel(SetData<T> data)
		{
		}

		public void Add(T item)
		{
		}

		public bool Contains(T item)
		{
			return false;
		}

		public bool Remove(T item)
		{
			return false;
		}

		public void Clear()
		{
		}

		public IEnumerator<T> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
