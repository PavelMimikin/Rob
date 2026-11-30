using System.Collections;
using System.Collections.Generic;
using ClientCore.DataUpdates;

namespace ClientCore.DataUpdatesModel
{
	public interface IDataUpdatesModel : IEnumerable<IDataUpdates>, IEnumerable
	{
		IDataUpdates Get(int id);

		void Remove(int id);

		bool TryGet(int id, out IDataUpdates dataUpdates);
	}
}
