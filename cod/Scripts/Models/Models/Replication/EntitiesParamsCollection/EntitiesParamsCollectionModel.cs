using System.Collections.Generic;

namespace Models.Replication.EntitiesParamsCollection
{
	public class EntitiesParamsCollectionModel<T> : IEntitiesParamsCollectionModel<T>
	{
		private readonly Dictionary<int, T> _items;

		public T this[int id]
		{
			get
			{
				return default(T);
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public void Add(int id, T value)
		{
		}

		public void Remove(int id)
		{
		}

		public void Clear()
		{
		}

		public bool TryGet(int id, out T value)
		{
			value = default(T);
			return false;
		}

		public bool ContainsKey(int id)
		{
			return false;
		}
	}
}
