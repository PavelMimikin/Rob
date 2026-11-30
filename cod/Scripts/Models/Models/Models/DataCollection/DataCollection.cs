using System.Collections.Generic;
using Framework.Replication.Data;

namespace Models.Models.DataCollection
{
	public class DataCollection : IDataCollection
	{
		private readonly Dictionary<int, IData> _items;

		public IData this[int id]
		{
			get
			{
				return null;
			}
		}

		public void Add(int id, IData data)
		{
		}

		public bool Remove(int id)
		{
			return false;
		}

		public bool Contains(int id)
		{
			return false;
		}

		public bool TryGetData(int id, out IData data)
		{
			data = null;
			return false;
		}
	}
}
