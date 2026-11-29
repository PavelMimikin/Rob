using System.Collections.Generic;
using ClientCore.DataModel;

namespace ClientCore.Models.BattleEntityDataModels;

public class BattleEntityDataModels : IBattleEntityDataModels
{
	private readonly Dictionary<int, IDataModel> _dataModels;

	public Dictionary<int, IDataModel>.KeyCollection Keys => null;

	public Dictionary<int, IDataModel>.ValueCollection Values => null;

	public IDataModel this[int id] => null;

	public void Add(int id, IDataModel dataModel)
	{
	}

	public void Remove(int id)
	{
	}

	public bool Contains(int id)
	{
		return false;
	}

	public bool TryGet(int id, out IDataModel dataModel)
	{
		dataModel = null;
		return false;
	}
}
