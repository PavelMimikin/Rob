using System.Collections;
using System.Collections.Generic;
using ClientCore.DataUpdates;

namespace ClientCore.DataUpdatesModel
{
	public class DataUpdatesModel : IDataUpdatesModel, IEnumerable<IDataUpdates>, IEnumerable
	{
		private readonly Dictionary<int, IDataUpdates> _items;

		public IDataUpdates Get(int id)
		{
			return null;
		}

		public void Remove(int id)
		{
		}

		public bool TryGet(int id, out IDataUpdates dataUpdates)
		{
			dataUpdates = null;
			return false;
		}

		public IEnumerator<IDataUpdates> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
