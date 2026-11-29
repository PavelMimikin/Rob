using System.Collections.Generic;

namespace Game.Battle.Inventory;

public class InventoryDialogTabsModel
{
	private readonly Dictionary<int, int> _data;

	public int this[int entityId] => 0;

	public void Add(int entityId, int tabIndex)
	{
	}

	public void Remove(int entityId)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(int tabIndex)
	{
		return false;
	}

	public bool TryGet(int entityId, out int tabIndex)
	{
		tabIndex = default;
		return false;
	}
}
