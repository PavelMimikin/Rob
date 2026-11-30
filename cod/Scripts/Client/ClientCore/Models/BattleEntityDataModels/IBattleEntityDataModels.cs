using System.Collections.Generic;
using ClientCore.DataModel;

namespace ClientCore.Models.BattleEntityDataModels
{
	public interface IBattleEntityDataModels
	{
		Dictionary<int, IDataModel>.KeyCollection Keys { get; }

		Dictionary<int, IDataModel>.ValueCollection Values { get; }

		IDataModel this[int id] { get; }

		void Add(int id, IDataModel dataModel);

		void Remove(int id);

		bool Contains(int id);

		bool TryGet(int id, out IDataModel dataModel);
	}
}
