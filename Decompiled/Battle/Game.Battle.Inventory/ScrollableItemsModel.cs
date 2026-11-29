using System.Collections.Generic;
using UnityEngine.UI;

namespace Game.Battle.Inventory;

public class ScrollableItemsModel
{
	private readonly Dictionary<IItemMoveContext, (ScrollRect scroll, float scrollSector)> _items;

	public void Add(IItemMoveContext model, ScrollRect scroll, float scrollSector)
	{
	}

	public void Remove(IItemMoveContext model)
	{
	}

	public bool TryGetValue(IItemMoveContext model, out (ScrollRect scroll, float scrollSector) item)
	{
		item = default;
		return false;
	}
}
