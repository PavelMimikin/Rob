using System.Collections.Generic;
using Models.Utils.Collections;
using UI;

namespace Game.Battle.Inventory;

public class ClickableItemsModel
{
	private readonly Dictionary<IItemMoveContext, PointerButtonView> _items;

	public ReadOnlyDictionaryNonAlloc<IItemMoveContext, PointerButtonView> Items { get; }

	public void Add(IItemMoveContext model, PointerButtonView view)
	{
	}

	public void Remove(IItemMoveContext model)
	{
	}
}
