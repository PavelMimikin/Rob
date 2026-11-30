using System.Collections.Generic;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public class NewAvailableItemsModel
	{
		public readonly HashSet<InventoryItemDescription> Items;

		public readonly HashSet<InventoryItemDescription> ItemsToRemove;

		public void Add(InventoryItemDescription itemDescription)
		{
		}

		public bool Contains(InventoryItemDescription itemDescription)
		{
			return false;
		}

		public void Remove(InventoryItemDescription itemDescription)
		{
		}
	}
}
