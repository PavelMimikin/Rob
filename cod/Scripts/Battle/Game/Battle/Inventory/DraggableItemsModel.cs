using System.Collections.Generic;
using UI;

namespace Game.Battle.Inventory
{
	public class DraggableItemsModel
	{
		private readonly Dictionary<IItemMoveContext, DraggableItemView> _items;

		public Dictionary<IItemMoveContext, DraggableItemView> Items
		{
			get
			{
				return null;
			}
		}

		public void Add(IItemMoveContext model, DraggableItemView view)
		{
		}

		public void Remove(IItemMoveContext model)
		{
		}

		public bool TryGetValue(IItemMoveContext model, out DraggableItemView item)
		{
			item = null;
			return false;
		}
	}
}
